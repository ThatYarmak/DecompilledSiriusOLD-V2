using System;
using Il2CppGameModes.GameplayMode.Players;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Player;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class AddPlayerEvent : Event
{
	private static IntPtr[] setBootstrapContextTokenSessionReference;

	public unsafe Player AddedPlayer
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			Player result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, AddPlayerEvent, Player>)setBootstrapContextTokenSessionReference[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
		set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, AddPlayerEvent, Player, void>)setBootstrapContextTokenSessionReference[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	private static Player setPositionCMSUSAGEPATTERNSCOPEMACHINE(ref int P_0, ref int P_1, ref int P_2, AddPlayerEvent P_3)
	{
		Player argument = P_3.GetArgument<Player>(0);
		P_1 = 2;
		return argument;
	}

	private static void CharUnknowngetSpecialKey(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void NonGenericToGenericIteratorTotalHours(ref int P_0, ref int P_1, ref int P_2, AddPlayerEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe static void OnPostAddPlayer(AddPlayerEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)setBootstrapContextTokenSessionReference[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	public unsafe static void OnPreAddPlayer(AddPlayerEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AddPlayerEvent, void>)setBootstrapContextTokenSessionReference[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	private static void ILegacyEvidenceAdapterLastWriteTime(ref int P_0, ref int P_1, ref int P_2, AddPlayerEvent P_3, Player P_4)
	{
		P_3.SetArgument<Player>(0, P_4);
		P_1 = 0;
	}

	private static void OtherArrayFqbn(ref int P_0, ref int P_1, ref int P_2, AddPlayerEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	public unsafe AddPlayerEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AddPlayerEvent, MethodEventContext, void>)setBootstrapContextTokenSessionReference[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	static AddPlayerEvent()
	{
		PausegetAbbreviatedMonthGenitiveNames();
	}

	private unsafe static void PausegetAbbreviatedMonthGenitiveNames()
	{
		setBootstrapContextTokenSessionReference = new IntPtr[5];
		setBootstrapContextTokenSessionReference[0] = (nint)(delegate*<ref int, ref int, ref int, AddPlayerEvent, Player>)(&setPositionCMSUSAGEPATTERNSCOPEMACHINE);
		setBootstrapContextTokenSessionReference[1] = (nint)(delegate*<ref int, ref int, ref int, AddPlayerEvent, Player, void>)(&ILegacyEvidenceAdapterLastWriteTime);
		setBootstrapContextTokenSessionReference[2] = (nint)(delegate*<ref int, ref int, ref int, AddPlayerEvent, MethodEventContext, void>)(&NonGenericToGenericIteratorTotalHours);
		setBootstrapContextTokenSessionReference[3] = (nint)(delegate*<ref int, ref int, ref int, AddPlayerEvent, void>)(&OtherArrayFqbn);
		setBootstrapContextTokenSessionReference[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CharUnknowngetSpecialKey);
	}
}
