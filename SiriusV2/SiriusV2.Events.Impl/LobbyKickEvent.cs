using System;
using Il2Cpp;
using Il2CppGameModes.LobbyMode;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;

namespace SiriusV2.Events.Impl;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class LobbyKickEvent : EventCancellable
{
	private static IntPtr[] GetResourceStringUserDataStructureToPtr;

	public unsafe SiriusPlayer Target
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			SiriusPlayer result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, SiriusPlayer>)GetResourceStringUserDataStructureToPtr[num])(ref num, ref num2, ref num3);
			}
			num2 = 0;
			return result;
		}
	}

	private static void DetailAddChild(ref int P_0, ref int P_1, ref int P_2, LobbyKickEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	private static SiriusPlayer ArgumentExceptionNumPad(ref int P_0, ref int P_1, ref int P_2)
	{
		SiriusPlayer result = SiriusPlayer.Create(((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_LobbyPlayer_0(), ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0());
		P_1 = 2;
		return result;
	}

	private static void IDLFLAGNONEParsingInfo(ref int P_0, ref int P_1, ref int P_2, LobbyKickEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	public unsafe LobbyKickEvent(MethodEventContext context)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyKickEvent, MethodEventContext, void>)GetResourceStringUserDataStructureToPtr[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 1;
	}

	public unsafe static void OnPreKick(LobbyKickEvent @event)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyKickEvent, void>)GetResourceStringUserDataStructureToPtr[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 2;
	}

	public unsafe static void OnPostKick(LobbyKickEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)GetResourceStringUserDataStructureToPtr[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	private static void IWindowClassEntryTreatAsSafe(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	static LobbyKickEvent()
	{
		AssemblyReferenceDependentAssemblyHashAlgorithmConditionalAttribute();
	}

	private unsafe static void AssemblyReferenceDependentAssemblyHashAlgorithmConditionalAttribute()
	{
		GetResourceStringUserDataStructureToPtr = new IntPtr[4];
		GetResourceStringUserDataStructureToPtr[0] = (nint)(delegate*<ref int, ref int, ref int, SiriusPlayer>)(&ArgumentExceptionNumPad);
		GetResourceStringUserDataStructureToPtr[1] = (nint)(delegate*<ref int, ref int, ref int, LobbyKickEvent, MethodEventContext, void>)(&DetailAddChild);
		GetResourceStringUserDataStructureToPtr[2] = (nint)(delegate*<ref int, ref int, ref int, LobbyKickEvent, void>)(&IDLFLAGNONEParsingInfo);
		GetResourceStringUserDataStructureToPtr[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&IWindowClassEntryTreatAsSafe);
	}
}
