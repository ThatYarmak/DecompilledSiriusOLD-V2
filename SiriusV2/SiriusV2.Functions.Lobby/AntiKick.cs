using System;
using System.Runtime.CompilerServices;
using MelonLoader;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Functions.Lobby;

public class AntiKick
{
	private static bool KoreanEraQueuedByRuntime;

	private static IntPtr[] FixupDataAccountRasAndIasServersSid;

	private static void CMSCOMSERVERFLAGISCLRCLASSFUNCDISPATCH(ref int P_0, ref int P_1, ref int P_2, AntiKick P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private unsafe static void getAceFlagsToTitleCase(ref int P_0, ref int P_1, ref int P_2, ref object P_3, LobbyKickEvent P_4)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[0] ^ 8);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[1] ^ 0xC8);
		((short[])P_3)[2] = 99;
		((short[])P_3)[3] = 107;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[4] ^ 0x5D);
		((short[])P_3)[5] = 66;
		((short[])P_3)[6] = 121;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[7] ^ 0xC2);
		((short[])P_3)[8] = 97;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[9] ^ 0x84);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[10] ^ 0xB9);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref DeleteSubdirectoriesAndFilesThrowOnUnmappableCharUseAsm.AtCDataVersionAdded))[11] ^ 0xBB);
		((short[])P_3)[12] = 100;
		logger.Msg(new string((char[]?)value));
		P_4.Cancel();
		P_1 = 0;
	}

	public unsafe static void DisableAntiKick()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)FixupDataAccountRasAndIasServersSid[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	private static void SetAtGetDecimal(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 3;
	}

	private static void CallElementIDispatchImplType(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (KoreanEraQueuedByRuntime ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	[getAccessEntriesRestore(1)]
	private unsafe static void MethodRentalExpandEnvironmentVariables(LobbyKickEvent e)
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, LobbyKickEvent, void>)FixupDataAccountRasAndIasServersSid[num])(ref num, ref num2, ref num3, ref obj, e);
		}
		num2 = 6;
	}

	public unsafe AntiKick()
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AntiKick, void>)FixupDataAccountRasAndIasServersSid[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 7;
	}

	private static void ThreadPoolDequeueWorkThrowException(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!KoreanEraQueuedByRuntime) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void ContractFailureKindDelete(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Subscribe<LobbyKickEvent>(MethodRentalExpandEnvironmentVariables);
		KoreanEraQueuedByRuntime = true;
		P_1 = 3;
	}

	public unsafe static void EnableAntiKick()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 3)
		{
			((delegate*<ref int, ref int, ref int, void>)FixupDataAccountRasAndIasServersSid[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void getPrincipalbodyWithStateAndLocal(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void StringToIntFreeCoTaskMem(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Unsubscribe<LobbyKickEvent>(MethodRentalExpandEnvironmentVariables);
		KoreanEraQueuedByRuntime = false;
		P_1 = 0;
	}

	static AntiKick()
	{
		DefineManifestResourceGetPermission();
	}

	private unsafe static void DefineManifestResourceGetPermission()
	{
		FixupDataAccountRasAndIasServersSid = new IntPtr[8];
		FixupDataAccountRasAndIasServersSid[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ThreadPoolDequeueWorkThrowException);
		FixupDataAccountRasAndIasServersSid[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SetAtGetDecimal);
		FixupDataAccountRasAndIasServersSid[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ContractFailureKindDelete);
		FixupDataAccountRasAndIasServersSid[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CallElementIDispatchImplType);
		FixupDataAccountRasAndIasServersSid[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getPrincipalbodyWithStateAndLocal);
		FixupDataAccountRasAndIasServersSid[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&StringToIntFreeCoTaskMem);
		FixupDataAccountRasAndIasServersSid[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, LobbyKickEvent, void>)(&getAceFlagsToTitleCase);
		FixupDataAccountRasAndIasServersSid[7] = (nint)(delegate*<ref int, ref int, ref int, AntiKick, void>)(&CMSCOMSERVERFLAGISCLRCLASSFUNCDISPATCH);
	}
}
