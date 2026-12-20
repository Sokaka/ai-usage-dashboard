using System.Diagnostics;
using System.IO;
using System.Text.Json;

using AiUsageDashboard.App;
using AiUsageDashboard.App.Providers;
using AiUsageDashboard.Core.Models;

namespace AiUsageDashboard.Tests;

public sealed class ClaudeAuthenticationDiagnosticsTests
{
	private sealed class FixedTimeProvider : TimeProvider
	{
		public override DateTimeOffset GetUtcNow() =>
			new(2026, 12, 17, 15, 0, 0, TimeSpan.Zero);
	}

	private sealed class PollFixture : IDisposable
	{
		private readonly TemporaryDirectory _directory = new();
		internal string ConfigDirectory { get; }
		internal string CredentialsPath => Path.Combine(ConfigDirectory, ".credentials.json");
		internal string ExecutablePath { get; }
		internal List<string> Entries { get; } = new();
		internal ClaudeAuthenticationDiagnostics Diagnostics { get; }

		internal PollFixture()
		{
			ConfigDirectory = Path.Combine(_directory.Path, "config");
			Directory.CreateDirectory(ConfigDirectory);
			ExecutablePath = Path.Combine(_directory.Path, "claude.exe");
			File.WriteAllText(ExecutablePath, string.Empty);
			File.WriteAllText(CredentialsPath, CredentialsJson);
			Diagnostics = new ClaudeAuthenticationDiagnostics((operation, summary) =>
			{
				Assert.Equal("claude-authentication", operation);
				Entries.Add(summary);
				return new AppDiagnosticWriteResult(null, WasWritten: true);
			}, new FixedTimeProvider());
		}

		public void Dispose() => _directory.Dispose();

		internal ClaudeCliUsagePoller CreatePoller(
			Func<ProcessStartInfo, ClaudeCliUsagePoller.ProcessResult> runCommand)
		{
			return new ClaudeCliUsagePoller(
				_ => ConfigDirectory,
				() => ExecutablePath,
				(startInfo, _) => Task.FromResult(runCommand(startInfo)),
				new FixedTimeProvider(),
				new ClaudeAccountOperationGate(),
				TimeSpan.FromSeconds(5),
				authenticationDiagnostics: Diagnostics);
		}
	}

	private const string CredentialsJson = """
		{"claudeAiOauth":{"accessToken":"synthetic-access-secret","refreshToken":"synthetic-refresh-secret","expiresAt":2000000000000},"email":"person@example.com"}
		""";
	private const string AuthStatusJson = """
		{"loggedIn":true,"authMethod":"claude.ai","apiProvider":"firstParty","email":"person@example.com","orgId":"org-test","subscriptionType":"max"}
		""";
	private const string LoggedOutJson = """{"loggedIn":false}""";

	[Theory]
	[InlineData("before-auth", "AuthStatus", false)]
	[InlineData("after-auth", "AuthStatus", true)]
	[InlineData("after-usage", "Usage", true)]
	public async Task PollAsync_WhenCredentialsDisappear_IdentifiesTheCommandBoundary(
		string clearingPoint,
		string expectedStep,
		bool expectedAccessBefore)
	{
		using PollFixture fixture = new();
		if (clearingPoint == "before-auth")
		{
			File.WriteAllText(fixture.CredentialsPath, "{}");
		}
		int commandCount = 0;
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
		{
			commandCount++;
			bool isAuth = startInfo.ArgumentList[0] == "auth";
			bool isUsage = startInfo.ArgumentList[0] == "-p";
			if (((clearingPoint == "after-auth") && isAuth) ||
				((clearingPoint == "after-usage") && isUsage))
			{
				File.WriteAllText(fixture.CredentialsPath, "{}");
			}
			return isAuth && (clearingPoint != "after-usage")
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, "private-stderr-marker")
				: CreateSuccessfulResult(startInfo);
		});
		Guid accountId = new("01234567-89ab-cdef-0123-456789abcdef");

		if (clearingPoint == "after-usage")
		{
			await poller.PollAsync(accountId);
		}
		else
		{
			ClaudeUsageNotConfiguredException exception =
				await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
			Assert.Equal(UsageRecoveryAction.ConnectAccount, exception.RecoveryAction);
			Assert.Equal("Claude Code 帳號尚未登入。", exception.Message);
		}

		string entry = Assert.Single(fixture.Entries);
		Assert.Contains($"card={accountId:N};", entry);
		Assert.Contains("operation=", entry);
		Assert.Contains($"step={expectedStep}; cli=2.1.220;", entry);
		Assert.Contains("elapsed_ms=", entry);
		string before = entry.Split("before=", 2)[1].Split("; after=", 2)[0];
		string after = entry.Split("; after=", 2)[1];
		using JsonDocument beforeDocument = JsonDocument.Parse(before);
		using JsonDocument afterDocument = JsonDocument.Parse(after);
		Assert.Equal(expectedAccessBefore, beforeDocument.RootElement.GetProperty("HasAccessToken").GetBoolean());
		Assert.False(afterDocument.RootElement.GetProperty("HasAccessToken").GetBoolean());
		Assert.Equal("oauth-absent", afterDocument.RootElement.GetProperty("State").GetString());
		Assert.Equal(clearingPoint == "after-usage" ? 3 : 2, commandCount);
		AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory);
	}

	[Fact]
	public async Task PollAsync_WithSuccessfulAuthentication_DoesNotWriteDiagnostics()
	{
		using PollFixture fixture = new();
		ClaudeCliUsagePoller poller = fixture.CreatePoller(CreateSuccessfulResult);

		await poller.PollAsync(Guid.NewGuid());

		Assert.Empty(fixture.Entries);
	}

	[Fact]
	public async Task PollAsync_WithRepeatedLogout_LogsOnceUntilAuthenticationRecovers()
	{
		using PollFixture fixture = new();
		bool loggedIn = false;
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			(startInfo.ArgumentList[0] == "auth") && !loggedIn
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, string.Empty)
				: CreateSuccessfulResult(startInfo));
		Guid accountId = Guid.NewGuid();

		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		Assert.Single(fixture.Entries);
		loggedIn = true;
		await poller.PollAsync(accountId);
		Assert.Single(fixture.Entries);
		loggedIn = false;
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		Assert.Equal(2, fixture.Entries.Count);
	}

	[Fact]
	public async Task PurgeAccountSafetyStateAsync_ClearsDiagnosticDeduplication()
	{
		using PollFixture fixture = new();
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			startInfo.ArgumentList[0] == "auth"
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, string.Empty)
				: CreateSuccessfulResult(startInfo));
		Guid accountId = Guid.NewGuid();
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));

		await poller.PurgeAccountSafetyStateAsync(accountId, ClaudeUsageSafetyStateClearPurpose.AccountRemoval);
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));

		Assert.Equal(2, fixture.Entries.Count);
	}

	[Fact]
	public async Task ProbeAsync_WhenAuthStatusClearsCredentials_RecordsTheSameDiagnosticBoundary()
	{
		using PollFixture fixture = new();
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
		{
			if (startInfo.ArgumentList[0] != "auth")
			{
				return CreateSuccessfulResult(startInfo);
			}
			File.WriteAllText(fixture.CredentialsPath, "{}");
			return new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, string.Empty);
		});

		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.ProbeAsync(Guid.NewGuid()));

		string entry = Assert.Single(fixture.Entries);
		Assert.Contains("step=AuthStatus;", entry);
		Assert.Contains("logged_in=False;", entry);
		Assert.Contains("\"HasAccessToken\":true", entry);
		Assert.Contains("\"State\":\"oauth-absent\"", entry);
	}

	[Theory]
	[InlineData("{private-json-marker")]
	[InlineData("oversized")]
	public async Task PollAsync_WhenCredentialMetadataCannotBeRead_PreservesOriginalAuthenticationFailure(string credentials)
	{
		using PollFixture fixture = new();
		File.WriteAllText(fixture.CredentialsPath,
			credentials == "oversized" ? new string('x', 1024 * 1024 + 1) : credentials);
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			startInfo.ArgumentList[0] == "auth"
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, "private-stderr-marker")
				: CreateSuccessfulResult(startInfo));

		ClaudeUsageNotConfiguredException exception =
			await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(Guid.NewGuid()));

		Assert.Equal(UsageRecoveryAction.ConnectAccount, exception.RecoveryAction);
		string entry = Assert.Single(fixture.Entries);
		Assert.Contains("\"State\":\"unreadable\"", entry);
		Assert.DoesNotContain("private-json-marker", entry);
		AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task RunAsync_WhenDiagnosticWriterFails_PreservesTheCommandException(bool throwFromWriter)
	{
		using PollFixture fixture = new();
		ClaudeAuthenticationDiagnostics diagnostics = new((_, _) =>
			throwFromWriter ? throw new IOException("private-writer-path") :
				new AppDiagnosticWriteResult(null, WasWritten: false));
		IOException original = new("private-command-detail");

		IOException observed = await Assert.ThrowsAsync<IOException>(() => diagnostics.RunAsync(
			Guid.NewGuid(), Guid.NewGuid(), ClaudeAuthenticationCommand.AuthStatus,
			fixture.ConfigDirectory, new Version(2, 1, 220),
			() => Task.FromException<ClaudeCliUsagePoller.ProcessResult>(original)));

		Assert.Same(original, observed);
	}

	[Fact]
	public async Task PollAsync_WhenCredentialsHaveAnExistingWriter_ObservesWithoutBlockingTheWriter()
	{
		using PollFixture fixture = new();
		using FileStream writer = new(fixture.CredentialsPath, FileMode.Open, FileAccess.ReadWrite,
			FileShare.ReadWrite | FileShare.Delete);
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			startInfo.ArgumentList[0] == "auth"
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, string.Empty)
				: CreateSuccessfulResult(startInfo));

		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(Guid.NewGuid()));

		string entry = Assert.Single(fixture.Entries);
		Assert.DoesNotContain("unreadable", entry);
		Assert.Equal(2, entry.Split("\"State\":\"oauth-present\"", StringSplitOptions.None).Length - 1);
		writer.Position = 0;
		writer.WriteByte((byte)'{');
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task PollAsync_WhenSuccessfulUsageLosesCredentials_RecordsReportedSignalsWithoutChangingTheResult(
		bool usesContainedSignals)
	{
		using PollFixture fixture = new();
		int commandCount = 0;
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
		{
			commandCount++;
			ClaudeCliUsagePoller.ProcessResult result = CreateSuccessfulResult(startInfo);
			if (startInfo.ArgumentList[0] != "-p")
			{
				return result;
			}
			File.WriteAllText(fixture.CredentialsPath, "{}");
			return result with
			{
				StandardError = usesContainedSignals
					? "Claude CLI wrote to standard error."
					: "invalid_grant synthetic-access-secret synthetic-refresh-secret person@example.com C:/private-profile",
				AuthenticationErrorSignals = usesContainedSignals
					? ClaudeAuthenticationErrorSignals.InvalidGrantReported : null
			};
		});

		ClaudeUsagePollResult result = await poller.PollAsync(Guid.NewGuid());

		Assert.Contains("Current session: 25% used", result.Output);
		Assert.Equal(3, commandCount);
		string entry = Assert.Single(fixture.Entries);
		Assert.Contains("step=Usage;", entry);
		Assert.Contains("exit=0;", entry);
		Assert.Contains("stderr_present=True; auth_signals=InvalidGrantReported;", entry);
		Assert.DoesNotContain("C:/private-profile", entry);
		Assert.DoesNotContain("Claude CLI wrote to standard error.", entry);
		AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory);
	}

	[Fact]
	public async Task PollAsync_WhenCliReportsIncompleteRefresh_LogsItWithoutInventingCredentialLoss()
	{
		using PollFixture fixture = new();
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			startInfo.ArgumentList[0] == "-p"
				? CreateSuccessfulResult(startInfo) with
				{
					StandardError = "OAuth refresh still in flight after 2000ms; exiting without waiting further"
				}
				: CreateSuccessfulResult(startInfo));

		ClaudeUsagePollResult result = await poller.PollAsync(Guid.NewGuid());

		Assert.Contains("Current session: 25% used", result.Output);
		string entry = Assert.Single(fixture.Entries);
		Assert.Contains("auth_signals=RefreshIncompleteReported;", entry);
		Assert.Equal(2, entry.Split("\"HasAccessToken\":true", StringSplitOptions.None).Length - 1);
		Assert.DoesNotContain("exiting without waiting further", entry);
		AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory);
	}

	[Fact]
	public async Task PollAsync_WhenReportedErrorChanges_RecordsNewSignalAndDeduplicatesRepeats()
	{
		using PollFixture fixture = new();
		string error = "unclassified private-stderr-marker";
		ClaudeCliUsagePoller poller = fixture.CreatePoller(startInfo =>
			startInfo.ArgumentList[0] == "auth"
				? new ClaudeCliUsagePoller.ProcessResult(1, LoggedOutJson, error)
				: CreateSuccessfulResult(startInfo));
		Guid accountId = Guid.NewGuid();

		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		Assert.Contains("auth_signals=unknown;", Assert.Single(fixture.Entries));
		error = "invalid_grant private-stderr-marker";
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));
		await Assert.ThrowsAsync<ClaudeUsageNotConfiguredException>(() => poller.PollAsync(accountId));

		Assert.Equal(2, fixture.Entries.Count);
		Assert.Contains("auth_signals=InvalidGrantReported;", fixture.Entries[1]);
		Assert.All(fixture.Entries, entry => AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(8)]
	public async Task RunAsync_WithUnrecognizedOrAbsentCapturedSignals_RecordsUnknown(int capturedSignals)
	{
		using PollFixture fixture = new();
		ClaudeCliUsagePoller.ProcessResult result = new(1, LoggedOutJson,
			"invalid_grant private-stderr-marker", (ClaudeAuthenticationErrorSignals)capturedSignals);

		ClaudeCliUsagePoller.ProcessResult observed = await fixture.Diagnostics.RunAsync(
			Guid.NewGuid(), Guid.NewGuid(), ClaudeAuthenticationCommand.AuthStatus,
			fixture.ConfigDirectory, new Version(2, 1, 353), () => Task.FromResult(result));

		Assert.Same(result, observed);
		string entry = Assert.Single(fixture.Entries);
		Assert.Contains("auth_signals=unknown;", entry);
		Assert.DoesNotContain("InvalidGrantReported", entry);
		AssertPrivateValuesAreAbsent(entry, fixture.ConfigDirectory);
	}

	private static ClaudeCliUsagePoller.ProcessResult CreateSuccessfulResult(ProcessStartInfo startInfo)
	{
		string output = startInfo.ArgumentList[0] switch
		{
			"--version" => "2.1.220 (Claude Code)",
			"auth" => AuthStatusJson,
			_ => JsonSerializer.Serialize(new
			{
				type = "result", subtype = "success", is_error = false, num_turns = 0, total_cost_usd = 0,
				usage = new { input_tokens = 0, output_tokens = 0, cache_read_input_tokens = 0, cache_creation_input_tokens = 0 },
				result = "Current session: 25% used"
			})
		};
		return new ClaudeCliUsagePoller.ProcessResult(0, output, "private-stderr-marker");
	}

	private static void AssertPrivateValuesAreAbsent(string entry, string configDirectory)
	{
		Assert.DoesNotContain("synthetic-access-secret", entry);
		Assert.DoesNotContain("synthetic-refresh-secret", entry);
		Assert.DoesNotContain("person@example.com", entry);
		Assert.DoesNotContain("private-stderr-marker", entry);
		Assert.DoesNotContain("Current session:", entry);
		Assert.DoesNotContain(configDirectory, entry);
	}
}
