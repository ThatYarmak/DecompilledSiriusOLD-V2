using System;
using Il2Cpp;
using Il2CppTMPro;
using SiriusV2.Deobfuscator.Extensions.Other;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Deobfuscator.Extensions.Players;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class LobbyPlayerExtension
{
	private static IntPtr[] NULLCUSTOMsetSurrogateSelector;

	public unsafe static string GetLobbyPlayerName(this LobbyPlayer lobbyPlayer)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		string result = default;
		int num3 = default;
		while (num2 != 1)
		{
			result = ((delegate*<ref int, ref int, ref int, LobbyPlayer, string>)NULLCUSTOMsetSurrogateSelector[num])(ref num, ref num2, ref num3, lobbyPlayer);
		}
		num2 = 0;
		return result;
	}

	public unsafe static string GetLobbyPlayerID(this LobbyPlayer lobbyPlayer)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		string result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, LobbyPlayer, string>)NULLCUSTOMsetSurrogateSelector[num])(ref num, ref num2, ref num3, lobbyPlayer);
		}
		num2 = 1;
		return result;
	}

	private static string ClaimTypesOr(ref int P_0, ref int P_1, ref int P_2, LobbyPlayer P_3)
	{
		string text = ((TMP_Text)P_3.field_Public_LobbyCharacter_0.Method_Public_get_LobbyCharacterUi_0().nameText).text;
		P_1 = 1;
		return text;
	}

	private static string setOffsetHighsetMonitoringIsEnabled(ref int P_0, ref int P_1, ref int P_2, LobbyPlayer P_3)
	{
		string result = P_3.Method_Public_Virtual_Final_New_get_ValueTypePublicSealedObBy_sVoStVoByVoUnique_0().Decrypt();
		P_1 = 0;
		return result;
	}

	static LobbyPlayerExtension()
	{
		RegisterObjectBoundTypeLoadException();
	}

	private unsafe static void RegisterObjectBoundTypeLoadException()
	{
		NULLCUSTOMsetSurrogateSelector = new IntPtr[2];
		NULLCUSTOMsetSurrogateSelector[0] = (nint)(delegate*<ref int, ref int, ref int, LobbyPlayer, string>)(&ClaimTypesOr);
		NULLCUSTOMsetSurrogateSelector[1] = (nint)(delegate*<ref int, ref int, ref int, LobbyPlayer, string>)(&setOffsetHighsetMonitoringIsEnabled);
	}
}
