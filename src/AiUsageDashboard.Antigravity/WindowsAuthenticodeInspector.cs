using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace AiUsageDashboard.AntigravitySpike;

internal sealed record WindowsAuthenticodeInspection(
	int WinVerifyTrustStatus,
	string? SignerSubject,
	string? SignerThumbprint);

internal interface IWindowsAuthenticodeInspector
{
	WindowsAuthenticodeInspection Inspect(string absolutePath);
}

internal sealed class WindowsAuthenticodeInspector : IWindowsAuthenticodeInspector
{
	[StructLayout(LayoutKind.Sequential)]
	private struct CryptProviderCertificatePrefix
	{
		internal uint StructureSize;

		internal IntPtr CertificateContext;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustFileInfo
	{
		internal uint StructureSize;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string FilePath;

		internal IntPtr FileHandle;

		internal IntPtr KnownSubject;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustData
	{
		internal uint StructureSize;

		internal IntPtr PolicyCallbackData;

		internal IntPtr SipClientData;

		internal uint UiChoice;

		internal uint RevocationChecks;

		internal uint UnionChoice;

		internal IntPtr FileInfo;

		internal uint StateAction;

		internal IntPtr StateData;

		[MarshalAs(UnmanagedType.LPWStr)]
		internal string? UrlReference;

		internal uint ProviderFlags;

		internal uint UiContext;
	}

	private const uint CacheOnlyUrlRetrieval = 0x00001000;
	private const uint ChoiceFile = 1;
	private const uint RevocationCheckChainExcludeRoot = 0x00000080;
	private const uint RevokeWholeChain = 1;
	private const uint StateActionClose = 2;
	private const uint StateActionVerify = 1;
	private const uint UiContextExecute = 0;
	private const uint UiNone = 2;
	private static readonly Guid GenericVerifyV2Action =
		new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

	public WindowsAuthenticodeInspection Inspect(string absolutePath)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(absolutePath);

		if (!OperatingSystem.IsWindows())
		{
			throw new PlatformNotSupportedException(
				"Authenticode verification requires Windows.");
		}

		WinTrustFileInfo fileInfo = new()
		{
			StructureSize = checked((uint)Marshal.SizeOf<WinTrustFileInfo>()),
			FilePath = absolutePath,
			FileHandle = IntPtr.Zero,
			KnownSubject = IntPtr.Zero
		};
		IntPtr fileInfoPointer = Marshal.AllocHGlobal(
			Marshal.SizeOf<WinTrustFileInfo>());

		try
		{
			Marshal.StructureToPtr(fileInfo, fileInfoPointer, fDeleteOld: false);
			return VerifyFile(absolutePath, fileInfoPointer);
		}
		finally
		{
			Marshal.DestroyStructure<WinTrustFileInfo>(fileInfoPointer);
			Marshal.FreeHGlobal(fileInfoPointer);
		}
	}

	private static WindowsAuthenticodeInspection VerifyFile(
		string absolutePath,
		IntPtr fileInfoPointer)
	{
		WinTrustData trustData = new()
		{
			StructureSize = checked((uint)Marshal.SizeOf<WinTrustData>()),
			PolicyCallbackData = IntPtr.Zero,
			SipClientData = IntPtr.Zero,
			UiChoice = UiNone,
			RevocationChecks = RevokeWholeChain,
			UnionChoice = ChoiceFile,
			FileInfo = fileInfoPointer,
			StateAction = StateActionVerify,
			StateData = IntPtr.Zero,
			UrlReference = null,
			ProviderFlags =
				RevocationCheckChainExcludeRoot | CacheOnlyUrlRetrieval,
			UiContext = UiContextExecute
		};
		Exception? inspectionFailure = null;

		try
		{
			int trustStatus = WinVerifyTrust(
				IntPtr.Zero,
				GenericVerifyV2Action,
				ref trustData);
			(string? subject, string? thumbprint) = ReadSigner(trustData.StateData);
			return new WindowsAuthenticodeInspection(trustStatus, subject, thumbprint);
		}
		catch (Exception exception)
		{
			inspectionFailure = exception;
			throw;
		}
		finally
		{
			trustData.StateAction = StateActionClose;
			int closeStatus = WinVerifyTrust(
				IntPtr.Zero,
				GenericVerifyV2Action,
				ref trustData);
			if (closeStatus != 0)
			{
				throw new IOException(
					$"Authenticode state cleanup failed for {absolutePath} with status 0x{unchecked((uint)closeStatus):X8}.",
					inspectionFailure);
			}
		}
	}

	private static (string? Subject, string? Thumbprint) ReadSigner(IntPtr stateData)
	{
		if (stateData == IntPtr.Zero)
		{
			return (null, null);
		}

		IntPtr providerData = WTHelperProvDataFromStateData(stateData);
		if (providerData == IntPtr.Zero)
		{
			return (null, null);
		}

		IntPtr signer = WTHelperGetProvSignerFromChain(providerData, 0, false, 0);
		if (signer == IntPtr.Zero)
		{
			return (null, null);
		}

		IntPtr providerCertificate = WTHelperGetProvCertFromChain(signer, 0);
		if (providerCertificate == IntPtr.Zero)
		{
			return (null, null);
		}

		// 只讀取 CRYPT_PROVIDER_CERT 的固定前綴；cbStruct 可包含後續欄位。
		uint structureSize = unchecked((uint)Marshal.ReadInt32(providerCertificate));
		if (structureSize < checked((uint)Marshal.SizeOf<CryptProviderCertificatePrefix>()))
		{
			return (null, null);
		}

		CryptProviderCertificatePrefix certificatePrefix =
			Marshal.PtrToStructure<CryptProviderCertificatePrefix>(providerCertificate);
		if (certificatePrefix.CertificateContext == IntPtr.Zero)
		{
			return (null, null);
		}

		try
		{
			using X509Certificate2 certificate = new(certificatePrefix.CertificateContext);
			string? thumbprint = certificate.Thumbprint?
				.Replace(" ", string.Empty, StringComparison.Ordinal)
				.ToUpperInvariant();
			return (certificate.Subject, thumbprint);
		}
		catch (CryptographicException)
		{
			return (null, null);
		}
	}

	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[DllImport(
		"wintrust.dll",
		CharSet = CharSet.Unicode,
		ExactSpelling = true,
		PreserveSig = true)]
	private static extern int WinVerifyTrust(
		IntPtr windowHandle,
		[MarshalAs(UnmanagedType.LPStruct)] Guid actionId,
		ref WinTrustData trustData);

	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[DllImport("wintrust.dll", ExactSpelling = true)]
	private static extern IntPtr WTHelperProvDataFromStateData(IntPtr stateData);

	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[DllImport("wintrust.dll", ExactSpelling = true)]
	private static extern IntPtr WTHelperGetProvSignerFromChain(
		IntPtr providerData,
		uint signerIndex,
		[MarshalAs(UnmanagedType.Bool)] bool counterSigner,
		uint counterSignerIndex);

	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[DllImport("wintrust.dll", ExactSpelling = true)]
	private static extern IntPtr WTHelperGetProvCertFromChain(
		IntPtr signer,
		uint certificateIndex);
}
