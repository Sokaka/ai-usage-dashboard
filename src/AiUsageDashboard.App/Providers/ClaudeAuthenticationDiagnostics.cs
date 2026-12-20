using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Text.Json;

using AiUsageDashboard.App.Persistence;

namespace AiUsageDashboard.App.Providers;

internal enum ClaudeAuthenticationCommand
{
	AuthStatus,
	Usage
}

internal sealed class ClaudeAuthenticationDiagnostics
{
	private sealed record CredentialObservation(
		string State,
		bool HasAccessToken = false,
		bool HasRefreshToken = false,
		string Expiry = MissingExpiry,
		long? SizeBytes = null,
		DateTimeOffset? ModifiedAtUtc = null,
		string? ErrorType = null);

	private const int MaximumCredentialsFileBytes = 1024 * 1024;
	private const int MaximumJsonDepth = 16;
	private const int AccessTokenField = 1;
	private const int RefreshTokenField = 2;
	private const int ExpiryField = 4;
	private const ClaudeAuthenticationErrorSignals KnownAuthenticationErrorSignals =
		ClaudeAuthenticationErrorSignals.InvalidGrantReported |
		ClaudeAuthenticationErrorSignals.RefreshFailedReported |
		ClaudeAuthenticationErrorSignals.RefreshIncompleteReported;
	private const string OAuthPresentState = "oauth-present";
	private const string OAuthAbsentState = "oauth-absent";
	private const string MissingState = "missing";
	private const string UnreadableState = "unreadable";
	private const string MissingExpiry = "missing";
	private const string ActiveExpiry = "active";
	private const string ExpiredExpiry = "expired";
	private const string InvalidExpiry = "invalid";
	private readonly ConcurrentDictionary<Guid, string> _lastFailures = new();
	private readonly Func<string, string, AppDiagnosticWriteResult> _writeDiagnostic;
	private readonly TimeProvider _timeProvider;

	internal ClaudeAuthenticationDiagnostics(
		Func<string, string, AppDiagnosticWriteResult>? writeDiagnostic = null,
		TimeProvider? timeProvider = null)
	{
		_writeDiagnostic = writeDiagnostic ??
			((operation, summary) => AppDiagnostics.TryWrite(operation, summary));
		_timeProvider = timeProvider ?? TimeProvider.System;
	}

	internal async Task<ClaudeCliUsagePoller.ProcessResult> RunAsync(
		Guid accountId,
		Guid operationId,
		ClaudeAuthenticationCommand command,
		string configDirectory,
		Version cliVersion,
		Func<Task<ClaudeCliUsagePoller.ProcessResult>> runCommand)
	{
		CredentialObservation before = ReadCredentials(configDirectory);
		long startedAt = Stopwatch.GetTimestamp();
		ClaudeCliUsagePoller.ProcessResult? result = null;
		Exception? commandFailure = null;
		try
		{
			result = await runCommand().ConfigureAwait(false);
			return result;
		}
		catch (Exception exception)
		{
			commandFailure = exception;
			throw;
		}
		finally
		{
			TryRecord(accountId, operationId, command, configDirectory, cliVersion,
				before, result, commandFailure, Stopwatch.GetElapsedTime(startedAt));
		}
	}

	internal void Purge(Guid accountId)
	{
		_lastFailures.TryRemove(accountId, out _);
	}

	private void TryRecord(
		Guid accountId,
		Guid operationId,
		ClaudeAuthenticationCommand command,
		string configDirectory,
		Version cliVersion,
		CredentialObservation before,
		ClaudeCliUsagePoller.ProcessResult? result,
		Exception? commandFailure,
		TimeSpan elapsed)
	{
		try
		{
			CredentialObservation after = ReadCredentials(configDirectory);
			bool? loggedIn = command == ClaudeAuthenticationCommand.AuthStatus && result is not null
				? ReadLoggedIn(result.StandardOutput)
				: null;
			bool? hasStandardError = result is null ? null : !string.IsNullOrEmpty(result.StandardError);
			ClaudeAuthenticationErrorSignals signals = result?.AuthenticationErrorSignals ??
				ClaudeAuthenticationErrorClassifier.Classify(result?.StandardError ?? string.Empty);
			if ((signals & ~KnownAuthenticationErrorSignals) != 0)
			{
				signals = ClaudeAuthenticationErrorSignals.None;
			}
			bool lostCredentials =
				((before.State == OAuthPresentState) && (after.State != OAuthPresentState)) ||
				(before.HasAccessToken && !after.HasAccessToken) ||
				(before.HasRefreshToken && !after.HasRefreshToken);
			bool failed = (loggedIn == false) || (commandFailure is not null) ||
				(result?.ExitCode != 0) || lostCredentials ||
				(before.ErrorType is not null) || (after.ErrorType is not null) ||
				(signals != ClaudeAuthenticationErrorSignals.None);
			if (!failed)
			{
				if (loggedIn == true)
				{
					_lastFailures.TryRemove(accountId, out _);
				}
				return;
			}

			string authenticationSignals = signals == ClaudeAuthenticationErrorSignals.None
				? "unknown" : signals.ToString();
			string failureKey = $"{command};{after.State};{after.HasAccessToken};" +
				$"{after.HasRefreshToken};{after.Expiry};{after.ErrorType};" +
				$"{loggedIn};{result?.ExitCode};{commandFailure?.GetType().Name};{hasStandardError};{authenticationSignals}";
			if (_lastFailures.TryGetValue(accountId, out string? previous) &&
				string.Equals(previous, failureKey, StringComparison.Ordinal))
			{
				return;
			}
			string summary = $"card={accountId:N}; operation={operationId:N}; step={command}; " +
				$"cli={cliVersion}; exit={result?.ExitCode.ToString() ?? "unavailable"}; " +
				$"exception={commandFailure?.GetType().Name ?? "none"}; " +
				$"elapsed_ms={(long)elapsed.TotalMilliseconds}; logged_in={loggedIn?.ToString() ?? "unknown"}; " +
				$"stderr_present={hasStandardError?.ToString() ?? "unknown"}; auth_signals={authenticationSignals}; " +
				$"before={JsonSerializer.Serialize(before)}; after={JsonSerializer.Serialize(after)}";
			if (_writeDiagnostic("claude-authentication", summary).WasWritten)
			{
				_lastFailures[accountId] = failureKey;
			}
			else
			{
				Trace.TraceWarning("Claude authentication diagnostic could not be written.");
			}
		}
		catch (Exception exception)
		{
			// 診斷失敗不得取代 CLI 原本的結果或例外，也不記錄可能含私人資料的訊息。
			Trace.TraceWarning("Claude authentication diagnostic failed ({0}).", exception.GetType().Name);
		}
	}

	private CredentialObservation ReadCredentials(string configDirectory)
	{
		byte[]? buffer = null;
		try
		{
			string path = Path.Combine(configDirectory, ".credentials.json");
			ManagedFilePathGuard.EnsureExistingFilePathIsSafe(path, "Claude credential diagnostic");
			using FileStream stream = new(path, FileMode.Open, FileAccess.Read,
				FileShare.ReadWrite | FileShare.Delete);
			if (stream.Length > MaximumCredentialsFileBytes)
			{
				throw new InvalidDataException("Claude credential diagnostic exceeds its size limit.");
			}
			long sizeBytes = stream.Length;
			DateTimeOffset modifiedAtUtc = File.GetLastWriteTimeUtc(path);
			buffer = new byte[(int)sizeBytes + 1];
			int bytesRead = 0;
			while (bytesRead < buffer.Length)
			{
				int readCount = stream.Read(buffer.AsSpan(bytesRead));
				if (readCount == 0)
				{
					break;
				}
				bytesRead += readCount;
			}
			if (bytesRead == buffer.Length)
			{
				throw new InvalidDataException("Claude credentials changed size during diagnostic reading.");
			}
			return ReadCredentialFields(buffer.AsSpan(0, bytesRead)) with
			{
				SizeBytes = bytesRead,
				ModifiedAtUtc = modifiedAtUtc
			};
		}
		catch (FileNotFoundException)
		{
			return new CredentialObservation(MissingState);
		}
		catch (DirectoryNotFoundException)
		{
			return new CredentialObservation(MissingState);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or
			JsonException or InvalidDataException or ArgumentException or NotSupportedException or SecurityException)
		{
			return new CredentialObservation(UnreadableState, ErrorType: exception.GetType().Name);
		}
		finally
		{
			if (buffer is not null)
			{
				CryptographicOperations.ZeroMemory(buffer);
			}
		}
	}

	private CredentialObservation ReadCredentialFields(ReadOnlySpan<byte> json)
	{
		Utf8JsonReader reader = new(json, new JsonReaderOptions { MaxDepth = MaximumJsonDepth });
		if (!reader.Read() || (reader.TokenType != JsonTokenType.StartObject))
		{
			throw new InvalidDataException("Claude credential diagnostic requires a JSON object.");
		}
		CredentialObservation observation = new(OAuthAbsentState);
		bool sawOauth = false;
		while (reader.Read() && (reader.TokenType != JsonTokenType.EndObject))
		{
			bool isOauth = reader.ValueTextEquals("claudeAiOauth"u8);
			reader.Read();
			if (isOauth)
			{
				if (sawOauth || (reader.TokenType != JsonTokenType.StartObject))
				{
					throw new InvalidDataException("Claude OAuth diagnostic metadata is ambiguous.");
				}
				sawOauth = true;
				observation = ReadOauthFields(ref reader);
			}
			else
			{
				reader.Skip();
			}
		}
		if ((reader.TokenType != JsonTokenType.EndObject) || reader.Read())
		{
			throw new InvalidDataException("Claude credential diagnostic has incomplete JSON.");
		}
		return observation;
	}

	private CredentialObservation ReadOauthFields(ref Utf8JsonReader reader)
	{
		bool hasAccessToken = false;
		bool hasRefreshToken = false;
		string expiry = MissingExpiry;
		int knownFields = 0;
		while (reader.Read() && (reader.TokenType != JsonTokenType.EndObject))
		{
			int field = reader.ValueTextEquals("accessToken"u8) ? AccessTokenField :
				reader.ValueTextEquals("refreshToken"u8) ? RefreshTokenField :
				reader.ValueTextEquals("expiresAt"u8) ? ExpiryField : 0;
			reader.Read();
			if ((field != 0) && ((knownFields & field) != 0))
			{
				throw new InvalidDataException("Claude OAuth diagnostic fields are duplicated.");
			}
			knownFields |= field;
			if (field == AccessTokenField)
			{
				hasAccessToken = (reader.TokenType == JsonTokenType.String) && !reader.ValueSpan.IsEmpty;
			}
			else if (field == RefreshTokenField)
			{
				hasRefreshToken = (reader.TokenType == JsonTokenType.String) && !reader.ValueSpan.IsEmpty;
			}
			else if (field == ExpiryField)
			{
				expiry = (reader.TokenType == JsonTokenType.Number) && reader.TryGetInt64(out long expiresAt)
					? expiresAt > _timeProvider.GetUtcNow().ToUnixTimeMilliseconds() ? ActiveExpiry : ExpiredExpiry
					: InvalidExpiry;
			}
			reader.Skip();
		}
		return new CredentialObservation(OAuthPresentState, hasAccessToken, hasRefreshToken, expiry);
	}

	private static bool? ReadLoggedIn(string standardOutput)
	{
		try
		{
			using JsonDocument document = JsonDocument.Parse(standardOutput,
				new JsonDocumentOptions { MaxDepth = MaximumJsonDepth });
			if ((document.RootElement.ValueKind == JsonValueKind.Object) &&
				document.RootElement.TryGetProperty("loggedIn", out JsonElement loggedIn))
			{
				return loggedIn.ValueKind switch
				{
					JsonValueKind.True => true,
					JsonValueKind.False => false,
					_ => null
				};
			}
		}
		catch (JsonException)
		{
			// 原 auth parser 仍會回報格式錯誤；此處只讀取診斷分類。
		}
		return null;
	}
}
