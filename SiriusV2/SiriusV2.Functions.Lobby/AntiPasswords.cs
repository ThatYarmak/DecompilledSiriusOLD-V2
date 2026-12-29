using System;
using System.Runtime.CompilerServices;
using MelonLoader;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Utils.Other;

namespace SiriusV2.Functions.Lobby;

public class AntiPasswords
{
	private static bool DenyChildAttachThrowOnUnmappableCharEnabled;

	private static IntPtr[] BoxProcessorArchitectureIA;

	[getAccessEntriesRestore(1)]
	private unsafe static void TasksFlowActivityIdsgetInstance(LobbyJoinEvent e)
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, LobbyJoinEvent, void>)BoxProcessorArchitectureIA[num])(ref num, ref num2, ref num3, ref obj, e);
		}
		num2 = 6;
	}

	private static void ISTOREENUMFILESFLAGINCLUDEMISSINGFILESgetAreAuditRulesProtected(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 3;
	}

	private unsafe static void SyncStreamHasVarArgs(ref int P_0, ref int P_1, ref int P_2, ref object P_3, LobbyJoinEvent P_4)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[0] ^ 0xD8);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[1] ^ 0x39);
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[3] ^ 0xCE);
		((short[])P_3)[4] = 119;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[5] ^ 0x77);
		((short[])P_3)[6] = 114;
		((short[])P_3)[7] = 100;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[8] ^ 0xC6);
		((short[])P_3)[9] = 66;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[10] ^ 0x20);
		((short[])P_3)[11] = 112;
		((short[])P_3)[12] = 97;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[13] ^ 0x73);
		((short[])P_3)[14] = 115;
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref InverseQCharSize.ReadOnlyDictionaryKeyEnumeratorgetIsEnabled))[16] ^ 0x1A);
		logger.Msg(new string((char[]?)value));
		LobbyUtils.JoinLobby(P_4.Lobby);
		P_4.Cancel();
		P_1 = 0;
	}

	private static void SingleOffsetsetAssertion(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (DenyChildAttachThrowOnUnmappableCharEnabled ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	public unsafe AntiPasswords()
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AntiPasswords, void>)BoxProcessorArchitectureIA[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 7;
	}

	public unsafe static void DisableAntiPasswords()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)BoxProcessorArchitectureIA[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	private static void OriginalExceptiongetFormatProvider(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	public unsafe static void EnableAntiPasswords()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 3)
		{
			((delegate*<ref int, ref int, ref int, void>)BoxProcessorArchitectureIA[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void CultureTypesDefaultDllImportSearchPathsAttribute(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Unsubscribe<LobbyJoinEvent>(TasksFlowActivityIdsgetInstance);
		DenyChildAttachThrowOnUnmappableCharEnabled = false;
		P_1 = 0;
	}

	private static void getClaimsPrincipalSelectorBinaryWriter(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!DenyChildAttachThrowOnUnmappableCharEnabled) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void AddStringgetServicePack(ref int P_0, ref int P_1, ref int P_2, AntiPasswords P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void ReadStringRSA(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Subscribe<LobbyJoinEvent>(TasksFlowActivityIdsgetInstance);
		DenyChildAttachThrowOnUnmappableCharEnabled = true;
		P_1 = 3;
	}

	static AntiPasswords()
	{
		getClaimsdAccountSchemaAdminsSid();
	}

	private unsafe static void getClaimsdAccountSchemaAdminsSid()
	{
		BoxProcessorArchitectureIA = new IntPtr[8];
		BoxProcessorArchitectureIA[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getClaimsPrincipalSelectorBinaryWriter);
		BoxProcessorArchitectureIA[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ISTOREENUMFILESFLAGINCLUDEMISSINGFILESgetAreAuditRulesProtected);
		BoxProcessorArchitectureIA[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ReadStringRSA);
		BoxProcessorArchitectureIA[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SingleOffsetsetAssertion);
		BoxProcessorArchitectureIA[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&OriginalExceptiongetFormatProvider);
		BoxProcessorArchitectureIA[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CultureTypesDefaultDllImportSearchPathsAttribute);
		BoxProcessorArchitectureIA[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, LobbyJoinEvent, void>)(&SyncStreamHasVarArgs);
		BoxProcessorArchitectureIA[7] = (nint)(delegate*<ref int, ref int, ref int, AntiPasswords, void>)(&AddStringgetServicePack);
	}
}
