using System;
using Il2Cpp;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Lobby.Player;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class AddLobbyPlayerEvent : Event
{
	private static IntPtr[] InitializedSetGroup;

	public unsafe LobbyPlayer AddedLobbyPlayer
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			LobbyPlayer result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, LobbyPlayer>)InitializedSetGroup[num])(ref num, ref num2, ref num3, this);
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
				((delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, LobbyPlayer, void>)InitializedSetGroup[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	public unsafe AddLobbyPlayerEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, MethodEventContext, void>)InitializedSetGroup[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	private static void IThreadPoolWorkItemDomainCompressedStack(ref int P_0, ref int P_1, ref int P_2, AddLobbyPlayerEvent P_3, LobbyPlayer P_4)
	{
		P_3.SetArgument<LobbyPlayer>(0, P_4);
		P_1 = 0;
	}

	private static void TrustedCredentialManagerAccessgetResourceTypeResourcesDependency(ref int P_0, ref int P_1, ref int P_2, AddLobbyPlayerEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static void SEPSecondSuffCapacity(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	public unsafe static void OnPreAddLobbyPlayer(AddLobbyPlayerEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, void>)InitializedSetGroup[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	private static LobbyPlayer schedulerServerWellKnownEntry(ref int P_0, ref int P_1, ref int P_2, AddLobbyPlayerEvent P_3)
	{
		LobbyPlayer argument = P_3.GetArgument<LobbyPlayer>(0);
		P_1 = 1;
		return argument;
	}

	private static void SyncHashtableBadData(ref int P_0, ref int P_1, ref int P_2, AddLobbyPlayerEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe static void OnPostAddLobbyPlayer(AddLobbyPlayerEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)InitializedSetGroup[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	static AddLobbyPlayerEvent()
	{
		getPersistKeyInCspTransformMetadata();
	}

	private unsafe static void getPersistKeyInCspTransformMetadata()
	{
		InitializedSetGroup = new IntPtr[5];
		InitializedSetGroup[0] = (nint)(delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, LobbyPlayer>)(&schedulerServerWellKnownEntry);
		InitializedSetGroup[1] = (nint)(delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, LobbyPlayer, void>)(&IThreadPoolWorkItemDomainCompressedStack);
		InitializedSetGroup[2] = (nint)(delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, MethodEventContext, void>)(&SyncHashtableBadData);
		InitializedSetGroup[3] = (nint)(delegate*<ref int, ref int, ref int, AddLobbyPlayerEvent, void>)(&TrustedCredentialManagerAccessgetResourceTypeResourcesDependency);
		InitializedSetGroup[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SEPSecondSuffCapacity);
	}
}
