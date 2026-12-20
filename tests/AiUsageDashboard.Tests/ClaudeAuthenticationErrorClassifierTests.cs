using System.Text;

using AiUsageDashboard.App.Providers;

namespace AiUsageDashboard.Tests;

public sealed class ClaudeAuthenticationErrorClassifierTests
{
	[Theory]
	[InlineData("invalid_grant", (int)ClaudeAuthenticationErrorSignals.InvalidGrantReported)]
	[InlineData("OAuth token refresh failed", (int)ClaudeAuthenticationErrorSignals.RefreshFailedReported)]
	[InlineData("OAuth session expired and could not be refreshed", (int)ClaudeAuthenticationErrorSignals.RefreshFailedReported)]
	[InlineData("OAuth refresh still in flight", (int)ClaudeAuthenticationErrorSignals.RefreshIncompleteReported)]
	[InlineData("INVALID_GRANT", (int)ClaudeAuthenticationErrorSignals.InvalidGrantReported)]
	[InlineData("OaUtH ToKeN ReFrEsH FaIlEd", (int)ClaudeAuthenticationErrorSignals.RefreshFailedReported)]
	public void Classify_WithExplicitReportedMarker_ReturnsItsFixedSignal(
		string standardError,
		int expected)
	{
		Assert.Equal((ClaudeAuthenticationErrorSignals)expected,
			ClaudeAuthenticationErrorClassifier.Classify(standardError));
	}

	[Theory]
	[InlineData("invalid_grant", (int)ClaudeAuthenticationErrorSignals.InvalidGrantReported)]
	[InlineData("OAuth token refresh failed", (int)ClaudeAuthenticationErrorSignals.RefreshFailedReported)]
	[InlineData("OAuth session expired and could not be refreshed", (int)ClaudeAuthenticationErrorSignals.RefreshFailedReported)]
	[InlineData("OAuth refresh still in flight", (int)ClaudeAuthenticationErrorSignals.RefreshIncompleteReported)]
	public void Observe_WhenMarkerIsSplitAtEveryBoundary_PreservesItsSignal(
		string marker,
		int expected)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(marker);
		for (int boundary = 0; boundary <= bytes.Length; boundary++)
		{
			ClaudeAuthenticationErrorClassifier classifier = new();
			classifier.Observe(bytes.AsMemory(0, boundary));
			classifier.Observe(ReadOnlyMemory<byte>.Empty);
			classifier.Observe(bytes.AsMemory(boundary));
			Assert.Equal((ClaudeAuthenticationErrorSignals)expected, classifier.Signals);
		}
	}

	[Fact]
	public void Observe_WithOverlappingPartialPrefixesAndSingleByteChunks_FindsTheMarker()
	{
		ClaudeAuthenticationErrorClassifier classifier = new();
		byte[] bytes = "ininvalid_invalid_grant"u8.ToArray();
		for (int index = 0; index < bytes.Length; index++)
		{
			classifier.Observe(bytes.AsMemory(index, 1));
		}
		Assert.Equal(ClaudeAuthenticationErrorSignals.InvalidGrantReported, classifier.Signals);
	}

	[Fact]
	public void Observe_WhenCallerOverwritesBorrowedChunks_KeepsOnlyMatchingProgress()
	{
		ClaudeAuthenticationErrorClassifier classifier = new();
		byte[] prefix = "invalid_"u8.ToArray();
		classifier.Observe(prefix);
		prefix.AsSpan().Fill((byte)'x');
		classifier.Observe("grant"u8.ToArray());

		Assert.Equal(ClaudeAuthenticationErrorSignals.InvalidGrantReported, classifier.Signals);
	}

	[Fact]
	public void Classify_WithMultipleReports_CombinesOnlyFixedSignals()
	{
		const string standardError = "OAuth refresh still in flight after 2000ms; INVALID_GRANT; OAuth token refresh failed";

		Assert.Equal(
			ClaudeAuthenticationErrorSignals.InvalidGrantReported |
			ClaudeAuthenticationErrorSignals.RefreshFailedReported |
			ClaudeAuthenticationErrorSignals.RefreshIncompleteReported,
			ClaudeAuthenticationErrorClassifier.Classify(standardError));
	}

	[Theory]
	[InlineData("")]
	[InlineData("A warning without an authentication reason.")]
	[InlineData("invalid grant; OAuth request temporarily delayed")]
	[InlineData("OAuth refresh still in flіght")]
	[InlineData("invalid_失敗grant")]
	public void Classify_WithoutAnExactAsciiMarker_DoesNotInventAReason(string standardError)
	{
		Assert.Equal(ClaudeAuthenticationErrorSignals.None,
			ClaudeAuthenticationErrorClassifier.Classify(standardError));
	}

	[Fact]
	public void Classify_WithPrivateTextAlongsideAMarker_ReturnsOnlyItsFixedSignal()
	{
		const string standardError = "email=person@example.com token=synthetic-secret path=C:/private/profile invalid_grant";

		Assert.Equal(ClaudeAuthenticationErrorSignals.InvalidGrantReported,
			ClaudeAuthenticationErrorClassifier.Classify(standardError));
	}

	[Fact]
	public void Observe_WhenMarkerEndsAtTheByteLimit_RecognizesIt()
	{
		const int limitBytes = 64 * 1024;
		byte[] marker = "invalid_grant"u8.ToArray();
		ClaudeAuthenticationErrorClassifier classifier = new();
		classifier.Observe(Encoding.UTF8.GetBytes(new string('x', limitBytes - marker.Length)));
		classifier.Observe(marker);

		Assert.Equal(ClaudeAuthenticationErrorSignals.InvalidGrantReported, classifier.Signals);
	}

	[Fact]
	public void Observe_WhenMarkerWouldFinishBeyondTheByteLimit_IgnoresTheRemainder()
	{
		const int limitBytes = 64 * 1024;
		ClaudeAuthenticationErrorClassifier classifier = new();
		classifier.Observe(Encoding.UTF8.GetBytes(new string('x', limitBytes - 1)));
		classifier.Observe("invalid_grant"u8.ToArray());
		classifier.Observe("OAuth token refresh failed"u8.ToArray());

		Assert.Equal(ClaudeAuthenticationErrorSignals.None, classifier.Signals);
	}

	[Fact]
	public void Classify_WithMultibyteText_EnforcesTheUtf8ByteLimit()
	{
		const int limitBytes = 64 * 1024;
		string standardError = new string('測', limitBytes / 3) + "invalid_grant";

		Assert.Equal(ClaudeAuthenticationErrorSignals.None,
			ClaudeAuthenticationErrorClassifier.Classify(standardError));
	}

	[Fact]
	public void Classify_WithNullInput_RejectsTheInvalidBoundary()
	{
		Assert.Throws<ArgumentNullException>(() => ClaudeAuthenticationErrorClassifier.Classify(null!));
	}
}
