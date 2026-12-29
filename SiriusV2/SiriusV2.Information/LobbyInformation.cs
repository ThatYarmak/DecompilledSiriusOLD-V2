using System;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Information;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class LobbyInformation
{
	public static string LobbyName;

	public static string LobbyPass;

	private static IntPtr[] CompleteOnCountdownPromiseIsLetterOrDigit;

	private static void StreamReaderGetUserStoreForAssembly(ref int P_0, ref int P_1, ref int P_2, LobbyInformation P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	public unsafe LobbyInformation()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, LobbyInformation, void>)CompleteOnCountdownPromiseIsLetterOrDigit[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	static LobbyInformation()
	{
		EmptyTypesSafeDirectories();
	}

	private unsafe static void EmptyTypesSafeDirectories()
	{
		CompleteOnCountdownPromiseIsLetterOrDigit = new IntPtr[1];
		CompleteOnCountdownPromiseIsLetterOrDigit[0] = (nint)(delegate*<ref int, ref int, ref int, LobbyInformation, void>)(&StreamReaderGetUserStoreForAssembly);
	}
}
