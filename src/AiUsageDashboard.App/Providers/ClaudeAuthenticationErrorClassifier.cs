using System.Text;

namespace AiUsageDashboard.App.Providers;

[Flags]
internal enum ClaudeAuthenticationErrorSignals
{
	None = 0,
	InvalidGrantReported = 1,
	RefreshFailedReported = 2,
	RefreshIncompleteReported = 4
}

internal sealed class ClaudeAuthenticationErrorClassifier
{
	private sealed record SignalPattern(
		byte[] Bytes,
		int[] PrefixLengths,
		ClaudeAuthenticationErrorSignals Signal);

	private const int MaximumObservedBytes = 64 * 1024;
	private static readonly SignalPattern[] Patterns =
	[
		CreatePattern("invalid_grant"u8, ClaudeAuthenticationErrorSignals.InvalidGrantReported),
		CreatePattern("oauth token refresh failed"u8, ClaudeAuthenticationErrorSignals.RefreshFailedReported),
		CreatePattern("oauth session expired and could not be refreshed"u8, ClaudeAuthenticationErrorSignals.RefreshFailedReported),
		CreatePattern("oauth refresh still in flight"u8, ClaudeAuthenticationErrorSignals.RefreshIncompleteReported)
	];
	private readonly int[] _matchOffsets = new int[Patterns.Length];
	private int _observedByteCount;

	internal ClaudeAuthenticationErrorSignals Signals { get; private set; }

	internal static ClaudeAuthenticationErrorSignals Classify(string standardError)
	{
		ArgumentNullException.ThrowIfNull(standardError);
		ClaudeAuthenticationErrorClassifier classifier = new();
		foreach (Rune character in standardError.EnumerateRunes())
		{
			int byteCount = character.Utf8SequenceLength;
			if (byteCount > MaximumObservedBytes - classifier._observedByteCount)
			{
				break;
			}
			classifier.ObserveByte(character.IsAscii ? (byte)character.Value : byte.MaxValue);
			classifier._observedByteCount += byteCount;
		}
		return classifier.Signals;
	}

	internal void Observe(ReadOnlyMemory<byte> bytes)
	{
		int observedLength = Math.Min(bytes.Length, MaximumObservedBytes - _observedByteCount);
		foreach (byte value in bytes.Span[..observedLength])
		{
			ObserveByte(value);
		}
		_observedByteCount += observedLength;
	}

	private static SignalPattern CreatePattern(
		ReadOnlySpan<byte> bytes,
		ClaudeAuthenticationErrorSignals signal)
	{
		int[] prefixLengths = new int[bytes.Length];
		int matchedLength = 0;
		for (int index = 1; index < bytes.Length; index++)
		{
			while ((matchedLength > 0) && (bytes[index] != bytes[matchedLength]))
			{
				matchedLength = prefixLengths[matchedLength - 1];
			}
			if (bytes[index] == bytes[matchedLength])
			{
				matchedLength++;
			}
			prefixLengths[index] = matchedLength;
		}
		return new SignalPattern(bytes.ToArray(), prefixLengths, signal);
	}

	private void ObserveByte(byte value)
	{
		byte normalized = value is >= (byte)'A' and <= (byte)'Z'
			? (byte)(value + ('a' - 'A'))
			: value;
		// 跨區塊只保留固定 pattern 的比對進度，不保留任何 stderr 原文。
		for (int index = 0; index < Patterns.Length; index++)
		{
			SignalPattern pattern = Patterns[index];
			int matchedLength = _matchOffsets[index];
			while ((matchedLength > 0) && (normalized != pattern.Bytes[matchedLength]))
			{
				matchedLength = pattern.PrefixLengths[matchedLength - 1];
			}
			if (normalized == pattern.Bytes[matchedLength])
			{
				matchedLength++;
			}
			if (matchedLength == pattern.Bytes.Length)
			{
				Signals |= pattern.Signal;
				matchedLength = pattern.PrefixLengths[matchedLength - 1];
			}
			_matchOffsets[index] = matchedLength;
		}
	}
}
