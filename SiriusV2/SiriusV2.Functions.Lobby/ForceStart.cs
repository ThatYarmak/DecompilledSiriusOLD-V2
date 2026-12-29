using System;
using Il2Cpp;
using Il2CppGameModes.LobbyMode;
using Il2CppSystem.Collections.Generic;
using SiriusV2.Utils.Messages;

namespace SiriusV2.Functions.Lobby;

public class ForceStart
{
	private static IntPtr[] setXmlElementNameHandleRef;

	public unsafe ForceStart()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ForceStart, void>)setXmlElementNameHandleRef[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 9;
	}

	private static void GetUninitializedObjectgrfStateBits(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		int num = ((P_4 == 1) ? 1 : 0) * 2 + 2;
		P_0 = num;
	}

	public unsafe static void Start(int mode)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		Enumerator<LobbyPlayer> val = default;
		while (num2 != 9)
		{
			((delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)setXmlElementNameHandleRef[num])(ref num, ref num2, ref num3, ref val, mode);
		}
		num2 = 0;
	}

	private static void FriendlyNameWriteAllLines(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		int num = (P_3.MoveNext() ? 1 : 0) * -2 + 8;
		P_0 = num;
	}

	private static void UniqueKeyContainerNameDeconstruct(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		_ = P_3.Current;
		int num = (P_3.MoveNext() ? 1 : 0) * -2 + 8;
		P_0 = num;
	}

	private static void GetEnumeratordCompletionNotification(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		int num = ((P_4 == 0) ? 1 : 0) * 2 + 1;
		P_0 = num;
	}

	private static void OSVersionDynamicResolver(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		Enumerator<LobbyPlayer> enumerator = ((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_List_1_LobbyPlayer_0().GetEnumerator();
		P_3 = enumerator;
		P_0 = 7;
	}

	private static void CMSHASHDIGESTMETHODSHATrimFreeSizeOK(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		int num = ((((int)Mod.CurrentMode == 2) ? 1 : 0) + -1) * -1 * 3 + 5;
		P_0 = num;
	}

	private static void CompilerGeneratedAttributegetAsyncState(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		P_1 = 9;
	}

	private static void getAllowMultiplegetSourcePath(ref int P_0, ref int P_1, ref int P_2, ForceStart P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void RefusedSetShortDatePattern(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		MessageUtils.CreateStartMatchMessage();
		P_1 = 9;
	}

	private static void MyPicturesIsAuthenticated(ref int P_0, ref int P_1, ref int P_2, ref Enumerator<LobbyPlayer> P_3, int P_4)
	{
		P_1 = 9;
	}

	static ForceStart()
	{
		getStackBehaviourPushRunContinuationsAsynchronously();
	}

	private unsafe static void getStackBehaviourPushRunContinuationsAsynchronously()
	{
		setXmlElementNameHandleRef = new IntPtr[10];
		setXmlElementNameHandleRef[0] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&GetEnumeratordCompletionNotification);
		setXmlElementNameHandleRef[1] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&GetUninitializedObjectgrfStateBits);
		setXmlElementNameHandleRef[2] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&CompilerGeneratedAttributegetAsyncState);
		setXmlElementNameHandleRef[3] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&RefusedSetShortDatePattern);
		setXmlElementNameHandleRef[4] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&CMSHASHDIGESTMETHODSHATrimFreeSizeOK);
		setXmlElementNameHandleRef[5] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&OSVersionDynamicResolver);
		setXmlElementNameHandleRef[6] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&UniqueKeyContainerNameDeconstruct);
		setXmlElementNameHandleRef[7] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&FriendlyNameWriteAllLines);
		setXmlElementNameHandleRef[8] = (nint)(delegate*<ref int, ref int, ref int, ref Enumerator<LobbyPlayer>, int, void>)(&MyPicturesIsAuthenticated);
		setXmlElementNameHandleRef[9] = (nint)(delegate*<ref int, ref int, ref int, ForceStart, void>)(&getAllowMultiplegetSourcePath);
	}
}
