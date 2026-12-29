using System;
using Il2Cpp;
using Il2CppUi.Screens.CustomGame;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;

namespace SiriusV2.Events.Impl;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class LobbyJoinEvent : EventCancellable
{
	private static IntPtr[] getMonthGenitiveNamesgetApartmentState;

	public unsafe CustomGameScreen CustomGameScreen
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			CustomGameScreen result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, LobbyJoinEvent, CustomGameScreen>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe ObjectPublicStObInObBoBoInObBoObUnique Lobby
	{
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			ObjectPublicStObInObBoBoInObBoObUnique result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, LobbyJoinEvent, ObjectPublicStObInObBoBoInObBoObUnique>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
	}

	public unsafe SiriusPlayer Target
	{
		get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			SiriusPlayer result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, SiriusPlayer>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3);
			}
			num2 = 2;
			return result;
		}
	}

	private static ObjectPublicStObInObBoBoInObBoObUnique cFileNameeFixedBufferBaseType(ref int P_0, ref int P_1, ref int P_2, LobbyJoinEvent P_3)
	{
		CustomGameScreen customGameScreen = P_3.CustomGameScreen;
		if (customGameScreen == null)
		{
			P_1 = 0;
			return null;
		}
		ObjectPublicStObInObBoBoInObBoObUnique field_Private_ObjectPublicStObInObBoBoInObBoObUnique_ = customGameScreen.field_Private_ObjectPublicStObInObBoBoInObBoObUnique_0;
		P_1 = 0;
		return field_Private_ObjectPublicStObInObBoBoInObBoObUnique_;
	}

	private static SiriusPlayer CMSHASHTRANSFORMMANIFESTINVARIANTView(ref int P_0, ref int P_1, ref int P_2)
	{
		SiriusPlayer result = SiriusPlayer.Create();
		P_1 = 0;
		return result;
	}

	public unsafe static void OnPreJoin(LobbyJoinEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyJoinEvent, void>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 4;
	}

	public unsafe static void OnPostJoin(LobbyJoinEvent @event)
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3);
		}
		num2 = 5;
	}

	public unsafe LobbyJoinEvent(MethodEventContext context)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyJoinEvent, MethodEventContext, void>)getMonthGenitiveNamesgetApartmentState[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 3;
	}

	private static CustomGameScreen StoreTransactionOperationCdfIdentity(ref int P_0, ref int P_1, ref int P_2, LobbyJoinEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is CustomGameScreen) ? instance : null);
		P_1 = 1;
		return (CustomGameScreen)result;
	}

	private static void EnvironmentVariableTargetAsReadOnly(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void FUNCFLAGFRESTRICTEDIsInvalidNumber(ref int P_0, ref int P_1, ref int P_2, LobbyJoinEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static void RegisterTypeForComClientsThreadTransferReceiveHandled(ref int P_0, ref int P_1, ref int P_2, LobbyJoinEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	static LobbyJoinEvent()
	{
		BaseDirectorygetAsError();
	}

	private unsafe static void BaseDirectorygetAsError()
	{
		getMonthGenitiveNamesgetApartmentState = new IntPtr[6];
		getMonthGenitiveNamesgetApartmentState[0] = (nint)(delegate*<ref int, ref int, ref int, LobbyJoinEvent, CustomGameScreen>)(&StoreTransactionOperationCdfIdentity);
		getMonthGenitiveNamesgetApartmentState[1] = (nint)(delegate*<ref int, ref int, ref int, LobbyJoinEvent, ObjectPublicStObInObBoBoInObBoObUnique>)(&cFileNameeFixedBufferBaseType);
		getMonthGenitiveNamesgetApartmentState[2] = (nint)(delegate*<ref int, ref int, ref int, SiriusPlayer>)(&CMSHASHTRANSFORMMANIFESTINVARIANTView);
		getMonthGenitiveNamesgetApartmentState[3] = (nint)(delegate*<ref int, ref int, ref int, LobbyJoinEvent, MethodEventContext, void>)(&RegisterTypeForComClientsThreadTransferReceiveHandled);
		getMonthGenitiveNamesgetApartmentState[4] = (nint)(delegate*<ref int, ref int, ref int, LobbyJoinEvent, void>)(&FUNCFLAGFRESTRICTEDIsInvalidNumber);
		getMonthGenitiveNamesgetApartmentState[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&EnvironmentVariableTargetAsReadOnly);
	}
}
