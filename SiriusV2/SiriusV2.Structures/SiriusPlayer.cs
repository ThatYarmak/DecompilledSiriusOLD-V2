using System;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Players;
using Il2CppGameModes.LobbyMode;
using Il2CppGameModes.LobbyMode.LobbyCharacters;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Structures;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public struct SiriusPlayer
{
	public LobbyCharacter LobbyCharacter;

	public LobbyPlayer LobbyPlayer;

	public Player Player;

	private static IntPtr[] AdministratorMLangCodePageEncoding;

	public unsafe static SiriusPlayer Create(LobbyPlayer lobbyPlayer, Player player)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		SiriusPlayer result = default;
		int num3 = default;
		SiriusPlayer siriusPlayer = default;
		while (num2 != 1)
		{
			result = ((delegate*<ref int, ref int, ref int, ref SiriusPlayer, LobbyPlayer, Player, SiriusPlayer>)AdministratorMLangCodePageEncoding[num])(ref num, ref num2, ref num3, ref siriusPlayer, lobbyPlayer, player);
		}
		num2 = 0;
		return result;
	}

	public unsafe static SiriusPlayer Create()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		SiriusPlayer result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, SiriusPlayer>)AdministratorMLangCodePageEncoding[num])(ref num, ref num2, ref num3);
		}
		num2 = 1;
		return result;
	}

	private static SiriusPlayer StrictResourceManagerNeutralResourcesFound(ref int P_0, ref int P_1, ref int P_2, ref SiriusPlayer P_3, LobbyPlayer P_4, Player P_5)
	{
		P_3 = default;
		P_3.LobbyCharacter = P_4.field_Public_LobbyCharacter_0;
		P_3.LobbyPlayer = P_4;
		P_3.Player = P_5;
		SiriusPlayer result = P_3;
		P_1 = 1;
		return result;
	}

	private static SiriusPlayer UninstallOthersPermissionSetEntry(ref int P_0, ref int P_1, ref int P_2)
	{
		SiriusPlayer result = Create(((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_LobbyPlayer_0(), ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0());
		P_1 = 0;
		return result;
	}

	static SiriusPlayer()
	{
		ResourceTypeIdIntgetYearMonthPattern();
	}

	private unsafe static void ResourceTypeIdIntgetYearMonthPattern()
	{
		AdministratorMLangCodePageEncoding = new IntPtr[2];
		AdministratorMLangCodePageEncoding[0] = (nint)(delegate*<ref int, ref int, ref int, ref SiriusPlayer, LobbyPlayer, Player, SiriusPlayer>)(&StrictResourceManagerNeutralResourcesFound);
		AdministratorMLangCodePageEncoding[1] = (nint)(delegate*<ref int, ref int, ref int, SiriusPlayer>)(&UninstallOthersPermissionSetEntry);
	}
}
