using System;
using Il2CppGameModes.GameplayMode.Players;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Player;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class RemovePlayerEvent : Event
{
	private static IntPtr[] TokenSessionReferenceIFileEntry;

	public unsafe Player RemovedPlayer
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
				result = ((delegate*<ref int, ref int, ref int, RemovePlayerEvent, Player>)TokenSessionReferenceIFileEntry[num])(ref num, ref num2, ref num3, this);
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
				((delegate*<ref int, ref int, ref int, RemovePlayerEvent, Player, void>)TokenSessionReferenceIFileEntry[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	private static void ChannelSchemeComEventsSink(ref int P_0, ref int P_1, ref int P_2, RemovePlayerEvent P_3, Player P_4)
	{
		P_3.SetArgument<Player>(0, P_4);
		P_1 = 0;
	}

	public unsafe static void OnPostRemovePlayer(RemovePlayerEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)TokenSessionReferenceIFileEntry[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	private static void CallerResolvedReferencesIsPrefix(ref int P_0, ref int P_1, ref int P_2, RemovePlayerEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe RemovePlayerEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RemovePlayerEvent, MethodEventContext, void>)TokenSessionReferenceIFileEntry[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	public unsafe static void OnPreRemovePlayer(RemovePlayerEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RemovePlayerEvent, void>)TokenSessionReferenceIFileEntry[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	private static void getAppDomainManagerAssemblyTKINDDISPATCH(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void TOKENUSERGetFileName(ref int P_0, ref int P_1, ref int P_2, RemovePlayerEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static Player MutexAuditRuleParser(ref int P_0, ref int P_1, ref int P_2, RemovePlayerEvent P_3)
	{
		Player argument = P_3.GetArgument<Player>(0);
		P_1 = 2;
		return argument;
	}

	static RemovePlayerEvent()
	{
		WindowsIdentityFriendlyName();
	}

	private unsafe static void WindowsIdentityFriendlyName()
	{
		TokenSessionReferenceIFileEntry = new IntPtr[5];
		TokenSessionReferenceIFileEntry[0] = (nint)(delegate*<ref int, ref int, ref int, RemovePlayerEvent, Player>)(&MutexAuditRuleParser);
		TokenSessionReferenceIFileEntry[1] = (nint)(delegate*<ref int, ref int, ref int, RemovePlayerEvent, Player, void>)(&ChannelSchemeComEventsSink);
		TokenSessionReferenceIFileEntry[2] = (nint)(delegate*<ref int, ref int, ref int, RemovePlayerEvent, MethodEventContext, void>)(&CallerResolvedReferencesIsPrefix);
		TokenSessionReferenceIFileEntry[3] = (nint)(delegate*<ref int, ref int, ref int, RemovePlayerEvent, void>)(&TOKENUSERGetFileName);
		TokenSessionReferenceIFileEntry[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getAppDomainManagerAssemblyTKINDDISPATCH);
	}
}
