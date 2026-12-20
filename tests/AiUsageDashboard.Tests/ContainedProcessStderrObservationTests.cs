using System.Text;

using AiUsageDashboard.AntigravitySpike;

namespace AiUsageDashboard.Tests;

public sealed class ContainedProcessStderrObservationTests
{
	private sealed class ChunkedReadStream : MemoryStream
	{
		private readonly int _maximumChunkBytes;

		internal int ReadCount { get; private set; }

		internal ChunkedReadStream(byte[] contents, int maximumChunkBytes)
			: base(contents, writable: false)
		{
			_maximumChunkBytes = maximumChunkBytes;
		}

		public override ValueTask<int> ReadAsync(
			Memory<byte> buffer,
			CancellationToken cancellationToken = default)
		{
			ReadCount++;
			return base.ReadAsync(
				buffer[..Math.Min(buffer.Length, _maximumChunkBytes)],
				cancellationToken);
		}
	}

	[Fact]
	public async Task ReadBoundedAsync_WithObserver_ObservesOnlyBoundedPrefixAndDrainsRemainingChunks()
	{
		byte[] contents = Encoding.UTF8.GetBytes("ABCDEFGHIJKL");
		using ChunkedReadStream stream = new(contents, maximumChunkBytes: 3);
		StringBuilder observed = new();
		List<int> chunkLengths = new();

		WindowsAntigravityOfficialPrintProcessRunner.BoundedReadResult result =
			await WindowsAntigravityOfficialPrintProcessRunner.ReadBoundedAsync(
				stream,
				maximumSavedBytes: 8,
				saveBytes: false,
				CancellationToken.None,
				observeBytes: chunk =>
				{
					chunkLengths.Add(chunk.Length);
					observed.Append(Encoding.UTF8.GetString(chunk.Span));
				});

		Assert.Equal("ABCDEFGH", observed.ToString());
		Assert.Equal([3, 3, 2], chunkLengths);
		Assert.Equal(contents.Length, stream.Position);
		Assert.Equal(5, stream.ReadCount);
		Assert.True(result.HadAnyBytes);
		Assert.True(result.LimitExceeded);
		Assert.Empty(result.Bytes);
	}

	[Fact]
	public async Task ReadBoundedAsync_WhenObserverThrows_DisablesObservationAndStillDrainsWithoutSaving()
	{
		byte[] contents = Encoding.UTF8.GetBytes("synthetic-stderr");
		using ChunkedReadStream stream = new(contents, maximumChunkBytes: 2);
		int observationCount = 0;
		ReadOnlyMemory<byte> borrowedChunk = ReadOnlyMemory<byte>.Empty;

		WindowsAntigravityOfficialPrintProcessRunner.BoundedReadResult result =
			await WindowsAntigravityOfficialPrintProcessRunner.ReadBoundedAsync(
				stream,
				maximumSavedBytes: 64,
				saveBytes: false,
				CancellationToken.None,
				observeBytes: chunk =>
				{
					observationCount++;
					borrowedChunk = chunk;
					throw new IOException("synthetic-private-observer-message");
				});

		Assert.Equal(1, observationCount);
		Assert.Equal(contents.Length, stream.Position);
		Assert.True(result.HadAnyBytes);
		Assert.False(result.LimitExceeded);
		Assert.Empty(result.Bytes);
		Assert.False(borrowedChunk.IsEmpty);
		Assert.All(borrowedChunk.ToArray(), value => Assert.Equal(0, value));
	}

	[Fact]
	public async Task ReadBoundedAsync_WithObserver_PreservesExistingSavedOutputAndClearsBorrowedBuffer()
	{
		byte[] contents = Encoding.UTF8.GetBytes("synthetic-output");
		using ChunkedReadStream stream = new(contents, maximumChunkBytes: 3);
		int observedBytes = 0;
		ReadOnlyMemory<byte> borrowedChunk = ReadOnlyMemory<byte>.Empty;

		WindowsAntigravityOfficialPrintProcessRunner.BoundedReadResult result =
			await WindowsAntigravityOfficialPrintProcessRunner.ReadBoundedAsync(
				stream,
				maximumSavedBytes: 64,
				saveBytes: true,
				CancellationToken.None,
				observeBytes: chunk =>
				{
					observedBytes += chunk.Length;
					borrowedChunk = chunk;
				});

		Assert.Equal(contents.Length, observedBytes);
		Assert.Equal(contents, result.Bytes);
		Assert.False(result.LimitExceeded);
		Assert.False(borrowedChunk.IsEmpty);
		Assert.All(borrowedChunk.ToArray(), value => Assert.Equal(0, value));
	}

	[Theory]
	[InlineData("", false)]
	[InlineData("synthetic-stderr", true)]
	public async Task ReadBoundedAsync_WithZeroObservationLimit_DrainsWithoutInvokingObserver(
		string output,
		bool expectedLimitExceeded)
	{
		using ChunkedReadStream stream = new(
			Encoding.UTF8.GetBytes(output), maximumChunkBytes: 2);
		int observationCount = 0;

		WindowsAntigravityOfficialPrintProcessRunner.BoundedReadResult result =
			await WindowsAntigravityOfficialPrintProcessRunner.ReadBoundedAsync(
				stream,
				maximumSavedBytes: 0,
				saveBytes: false,
				CancellationToken.None,
				observeBytes: _ => observationCount++);

		Assert.Equal(0, observationCount);
		Assert.Equal(stream.Length, stream.Position);
		Assert.Equal(expectedLimitExceeded, result.LimitExceeded);
		Assert.Empty(result.Bytes);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	[Trait("Category", "WindowsIntegration")]
	public async Task ProcessRunner_WithOptionalStderrObserver_PreservesExistingResultAndContainment(
		bool observeStandardError)
	{
		using TemporaryDirectory directory = new();
		TerminalFixtureRuntime.CopyTo(directory.Path);
		string executablePath = Path.Combine(
			directory.Path, "AiUsageDashboard.TerminalFixture.exe");
		File.WriteAllText(
			Path.Combine(directory.Path, "spawn-child-and-hang.mode"),
			string.Empty);
		string jobName = $"Local\\AiUsageDashboard.Tests.{Guid.NewGuid():N}";
		int observedBytes = 0;
		Action<ReadOnlyMemory<byte>>? observer = observeStandardError
			? chunk => observedBytes += chunk.Length
			: null;
		WindowsAntigravityOfficialPrintProcessRunner runner = new();

		using AntigravityOfficialPrintProcessResult result = await runner.RunAsync(
			WindowsAntigravityOfficialPrintProcessRunner.CreateStartInfo(executablePath),
			jobName,
			beforeStartAsync: null,
			CancellationToken.None,
			observeStandardError: observer);

		Assert.NotEqual(0, result.ExitCode);
		Assert.True(result.HasStderr);
		Assert.False(result.StdoutLimitExceeded);
		Assert.False(result.StderrLimitExceeded);
		Assert.Equal(observeStandardError, observedBytes > 0);
		Assert.False(File.Exists(Path.Combine(directory.Path, "runner-pids.txt")));
		bool jobStillExists = WindowsProcessJob.TryOpenExisting(
			jobName, out WindowsProcessJob? remainingJob);
		using (remainingJob)
		{
			Assert.False(jobStillExists);
		}
	}
}
