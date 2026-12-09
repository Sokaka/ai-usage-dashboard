namespace AiUsageDashboard.Tests;

internal static class TerminalFixtureRuntime
{
	private const string FixtureName = "AiUsageDashboard.TerminalFixture";

	internal static string GetExecutablePath()
	{
		string testOutputDirectory = Path.GetDirectoryName(typeof(TerminalFixtureRuntime).Assembly.Location) ??
			throw new InvalidOperationException("The test assembly output directory is unavailable.");
		DirectoryInfo frameworkDirectory = new(testOutputDirectory);
		DirectoryInfo configurationDirectory = frameworkDirectory.Parent ??
			throw new InvalidOperationException($"The test configuration directory is unavailable: {testOutputDirectory}");
		string executablePath = Path.Combine(
			RepositoryTestPaths.Root,
			"tests", FixtureName, "bin", configurationDirectory.Name, frameworkDirectory.Name,
			$"{FixtureName}.exe");

		if (!File.Exists(executablePath))
		{
			throw new FileNotFoundException("The self-contained terminal fixture build output is missing.", executablePath);
		}

		return executablePath;
	}

	internal static void CopyTo(string destinationDirectory)
	{
		string sourceDirectory = Path.GetDirectoryName(GetExecutablePath()) ??
			throw new InvalidOperationException("The terminal fixture runtime directory is unavailable.");

		foreach (string sourcePath in Directory.EnumerateFiles(sourceDirectory, "*", SearchOption.AllDirectories))
		{
			string destinationPath = Path.Combine(destinationDirectory, Path.GetRelativePath(sourceDirectory, sourcePath));
			string parentDirectory = Path.GetDirectoryName(destinationPath) ??
				throw new InvalidOperationException($"The terminal fixture destination has no parent: {destinationPath}");
			Directory.CreateDirectory(parentDirectory);
			File.Copy(sourcePath, destinationPath, overwrite: true);
		}
	}
}
