using System;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Events.Impl.Game.Player.RuntimeTypeHandleInit;
using SiriusV2.Functions.Match;
using SiriusV2.Functions.Movement;
using SiriusV2.Functions.World;
using SiriusV2.Functions.World.Chams;
using SiriusV2.Functions.World.ESP;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Controllers.Impl;

public class FunctionStatesController : Controller
{
	private static IntPtr[] GenericParameterRegisterWellKnownClientType;

	private static void RfcNamePublisherMembershipCondition(ref int P_0, ref int P_1, ref int P_2, SwitchGameModeEvent P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_3.CurrentGameMode == 3) ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	private static void getCompletedTaskPm(ref int P_0, ref int P_1, ref int P_2, SwitchGameModeEvent P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = ((((int)P_3.CurrentGameMode == 2) ? 1 : 0) + -1) * -1 * 1 + 5;
		P_0 = num;
	}

	[getAccessEntriesRestore(1)]
	private unsafe static void MDgetEventTagSection(SwitchGameModeEvent e)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, SwitchGameModeEvent, void>)GenericParameterRegisterWellKnownClientType[num])(ref num, ref num2, ref num3, e);
		}
		num2 = 3;
	}

	private static void GetAllImplTypeCustDataIUnknownSafeHandle(ref int P_0, ref int P_1, ref int P_2, SwitchGameModeEvent P_3)
	{
		PlayerChams.DisableChams();
		KeyChams.DisableKeyChams();
		PlayerESP.DisablePlayerESP();
		ChinaHat.DisableChinaHat();
		NInameFromMinutes.getSecurityIdentifierDisableActivateAsActivator();
		Timer.DisableTimer();
		RiflePatcher.DisableRiflePatcher();
		P_1 = 0;
	}

	public unsafe override void Initialize()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 3)
		{
			((delegate*<ref int, ref int, ref int, FunctionStatesController, void>)GenericParameterRegisterWellKnownClientType[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void getExtensionCMSFILEHASHALGORITHM(ref int P_0, ref int P_1, ref int P_2, SwitchGameModeEvent P_3)
	{
		P_1 = 0;
	}

	private static void ExecuteWorkItemMscorlibDictionaryKeyCollectionDebugView(ref int P_0, ref int P_1, ref int P_2, FunctionStatesController P_3)
	{
		P_1 = 3;
	}

	private static void MethodSpecBake(ref int P_0, ref int P_1, ref int P_2, FunctionStatesController P_3)
	{
		EventManager.Subscribe<SwitchGameModeEvent>(MDgetEventTagSection);
		P_3.Initialized = true;
		P_1 = 3;
	}

	public unsafe FunctionStatesController()
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, FunctionStatesController, void>)GenericParameterRegisterWellKnownClientType[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 7;
	}

	private static void FiresetEnvoyInfo(ref int P_0, ref int P_1, ref int P_2, FunctionStatesController P_3)
	{
		int num = ((!P_3.Initialized) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void IsPathRootedCMSASSEMBLYDEPLOYMENTFLAGRUNAFTERINSTALL(ref int P_0, ref int P_1, ref int P_2, FunctionStatesController P_3)
	{
		((Controller)P_3)._002Ector();
		P_1 = 0;
	}

	static FunctionStatesController()
	{
		userPathXmlNsForClrTypeWithNs();
	}

	private unsafe static void userPathXmlNsForClrTypeWithNs()
	{
		GenericParameterRegisterWellKnownClientType = new IntPtr[8];
		GenericParameterRegisterWellKnownClientType[0] = (nint)(delegate*<ref int, ref int, ref int, FunctionStatesController, void>)(&FiresetEnvoyInfo);
		GenericParameterRegisterWellKnownClientType[1] = (nint)(delegate*<ref int, ref int, ref int, FunctionStatesController, void>)(&ExecuteWorkItemMscorlibDictionaryKeyCollectionDebugView);
		GenericParameterRegisterWellKnownClientType[2] = (nint)(delegate*<ref int, ref int, ref int, FunctionStatesController, void>)(&MethodSpecBake);
		GenericParameterRegisterWellKnownClientType[3] = (nint)(delegate*<ref int, ref int, ref int, SwitchGameModeEvent, void>)(&RfcNamePublisherMembershipCondition);
		GenericParameterRegisterWellKnownClientType[4] = (nint)(delegate*<ref int, ref int, ref int, SwitchGameModeEvent, void>)(&getCompletedTaskPm);
		GenericParameterRegisterWellKnownClientType[5] = (nint)(delegate*<ref int, ref int, ref int, SwitchGameModeEvent, void>)(&GetAllImplTypeCustDataIUnknownSafeHandle);
		GenericParameterRegisterWellKnownClientType[6] = (nint)(delegate*<ref int, ref int, ref int, SwitchGameModeEvent, void>)(&getExtensionCMSFILEHASHALGORITHM);
		GenericParameterRegisterWellKnownClientType[7] = (nint)(delegate*<ref int, ref int, ref int, FunctionStatesController, void>)(&IsPathRootedCMSASSEMBLYDEPLOYMENTFLAGRUNAFTERINSTALL);
	}
}
