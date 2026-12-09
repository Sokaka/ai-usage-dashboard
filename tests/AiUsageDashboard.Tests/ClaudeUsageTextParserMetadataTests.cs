using System.IO;

using AiUsageDashboard.App.Providers;

namespace AiUsageDashboard.Tests;

public sealed class ClaudeUsageTextParserMetadataTests
{
	[Theory]
	[InlineData("resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("resets Jul 17, 10:59am (Asia/Taipei) · day 4 of 7")]
	[InlineData("day 5 of 7 · pace: on track · resets Jul 17, 10:59am (Asia/Taipei) · weekly window")]
	public void Parse_WithQuotaAnnotations_PreservesLegacyMetrics(string details)
	{
		const string legacy = """
			You are currently using your subscription to power your Claude Code usage

			Current session: 20% used · resets Jul 15, 2:19pm (Asia/Taipei)
			Current week (all models): 50% used · resets Jul 17, 10:59am (Asia/Taipei)
			Current week (Fable): 10% used · resets Jul 17, 10:59am (Asia/Taipei)
			""";
		string annotated = $"""
			You are currently using your subscription to power your Claude Code usage

			Current session: 20% used · active window · resets Jul 15, 2:19pm (Asia/Taipei) · pace: normal
			Current week (all models): 50% used · {details}
			Current week (Fable): 10% used · {details}
			""";
		DateTimeOffset observedAt = new(2026, 7, 15, 2, 0, 0, TimeSpan.Zero);

		ClaudeUsageTextParser.Result expected = ClaudeUsageTextParser.Parse(legacy, observedAt);
		ClaudeUsageTextParser.Result actual = ClaudeUsageTextParser.Parse(annotated, observedAt);

		Assert.Equal(expected.IsStale, actual.IsStale);
		Assert.Equal(expected.Metrics, actual.Metrics);
	}

	[Fact]
	public void Parse_WithAnnotatedWeeklyQuotasAndNoSession_ReturnsOnlyReportedMetrics()
	{
		const string output = """
			You are currently using your subscription to power your Claude Code usage

			Current week (all models): 50% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)
			Current week (Fable): 10% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)
			""";

		ClaudeUsageTextParser.Result result = ClaudeUsageTextParser.Parse(
			output,
			new DateTimeOffset(2026, 7, 15, 2, 0, 0, TimeSpan.Zero));

		Assert.Equal(2, result.Metrics.Count);
		Assert.Equal(50, result.Metrics[0].UsedPercent);
		Assert.Equal(10, result.Metrics[1].UsedPercent);
		Assert.All(result.Metrics, metric => Assert.Equal(
			new DateTimeOffset(2026, 7, 17, 10, 59, 0, TimeSpan.FromHours(8)),
			metric.ResetsAt));
	}

	[Fact]
	public void Parse_WithAnnotatedZeroQuotasWithoutReset_DoesNotInventResetTime()
	{
		const string output = """
			You are currently using your subscription to power your Claude Code usage

			Current session: 0% used · active window
			Current week (all models): 0% used · day 1 of 7
			Current week (Fable): 0% used · pace: on track
			""";

		ClaudeUsageTextParser.Result result = ClaudeUsageTextParser.Parse(
			output,
			new DateTimeOffset(2026, 7, 15, 2, 0, 0, TimeSpan.Zero));

		Assert.Equal(3, result.Metrics.Count);
		Assert.All(result.Metrics, metric =>
		{
			Assert.Equal(0, metric.UsedPercent);
			Assert.Null(metric.ResetsAt);
		});
	}

	[Fact]
	public void Parse_WithAnnotatedUnknownTimeZone_PreservesPercentWithoutInventingTime()
	{
		const string output = """
			You are currently using your subscription to power your Claude Code usage

			Showing last-known usage
			Current week (all models): 50% used · day 5 of 7 · resets Jul 17, 10:59am (Unknown/Nowhere) · weekly window
			""";

		ClaudeUsageTextParser.Result result = ClaudeUsageTextParser.Parse(
			output,
			new DateTimeOffset(2026, 7, 15, 2, 0, 0, TimeSpan.Zero));

		Assert.True(result.IsStale);
		Assert.Equal(50, Assert.Single(result.Metrics).UsedPercent);
		Assert.Null(result.Metrics[0].ResetsAt);
	}

	[Theory]
	[InlineData("50% used · day 5 of 7")]
	[InlineData("101% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("1.5% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("-1% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("50% remaining · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · day 5 of 7 - resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · day 5 of 7 · resets")]
	[InlineData("50% used · day 5 of 7 · resets ")]
	[InlineData("0% used · reset Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("0% used · Resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("0% used · 101% used")]
	[InlineData("0% used · 1.5% used")]
	[InlineData("0% used · 20 used")]
	[InlineData("0% used · Current session: unknown")]
	[InlineData("0% used · Current week (Fable): unknown")]
	[InlineData("50% used · resets Jul 17, 10:59am (Asia/Taipei) · 50% used")]
	[InlineData("50% used · resets Jul 17, 10:59am (Asia/Taipei) · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · resets Jul 17, 10:59am (Asia/Taipei) · resets Jul 18, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei) 101% used")]
	[InlineData("50% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei) resets Jul 18, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · resets Jul 17, 10:59am (Asia/Taipei) Current week (Fable): 10% used")]
	[InlineData("50% used · · resets Jul 17, 10:59am (Asia/Taipei)")]
	[InlineData("50% used · day\t5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)")]
	public void Parse_WithAnnotationsAndMalformedCoreFields_FailsClosed(string quota)
	{
		string output = $"""
			You are currently using your subscription to power your Claude Code usage

			Current week (all models): {quota}
			""";

		Assert.Throws<InvalidDataException>(() => ClaudeUsageTextParser.Parse(
			output,
			new DateTimeOffset(2026, 7, 15, 2, 0, 0, TimeSpan.Zero)));
	}

	[Theory]
	[InlineData(50, "Jul 17, 10:59am", false)]
	[InlineData(51, "Jul 17, 10:59am", true)]
	[InlineData(50, "Jul 18, 10:59am", true)]
	public void Parse_WithRepeatedQuotaAndDifferentAnnotations_RejectsOnlyCoreConflicts(
		int percentage,
		string reset,
		bool shouldReject)
	{
		string output = $"""
			You are currently using your subscription to power your Claude Code usage

			Current week (all models): 50% used · day 5 of 7 · resets Jul 17, 10:59am (Asia/Taipei)
			Current week (all models): {percentage}% used · resets {reset} (Asia/Taipei) · pace: on track
			""";
		DateTimeOffset observedAt = new(2026, 7, 15, 2, 0, 0, TimeSpan.Zero);

		if (shouldReject)
		{
			Assert.Throws<InvalidDataException>(() => ClaudeUsageTextParser.Parse(output, observedAt));
			return;
		}

		ClaudeUsageTextParser.Result result = ClaudeUsageTextParser.Parse(output, observedAt);

		Assert.Equal(50, Assert.Single(result.Metrics).UsedPercent);
	}
}
