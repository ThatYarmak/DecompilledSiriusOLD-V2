using System;
using Il2Cpp;
using Il2CppExitGames.Client.Photon;
using Il2CppSystem;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Information;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Utils.Other;

namespace SiriusV2.Controllers.Impl;

public class LobbyDataController : Controller
{
	private static IntPtr[] ResourceTypeManifestResourcesDependencyGenericExecute;

	private static void TargetExceptionEventSourceOptions(ref int P_0, ref int P_1, ref int P_2, LobbyDataController P_3)
	{
		EventManager.Subscribe<SwitchGameModeEvent>(ServiceSidsetActivationArguments);
		P_3.Initialized = true;
		P_1 = 4;
	}

	private static void pfnDeferredFillIngetIsMailNewsDisplay(ref int P_0, ref int P_1, ref int P_2, LobbyDataController P_3)
	{
		P_1 = 4;
	}

	private static void TaskToApmTan(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		Hashtable val = ((ObjectPublicBoHaInStInBoStHaInBoUnique)ObjectPublicAbstractSealedObInObSeBoObSiDoSiBoUnique.Method_Public_Static_get_Object1PublicObBoDi2InStObBoInDiUnique_0()).Method_Public_get_Hashtable_0();
		object obj;
		object value = (obj = new char[2]);
		P_3 = obj;
		((short[])P_3)[0] = 67;
		((short[])P_3)[1] = 50;
		LobbyInformation.LobbyName = UnmanagedUtils.DecryptFromHexUtf16Xor(val[Object.op_Implicit(new string((char[]?)value))].ToString(), 72);
		Hashtable val2 = ((ObjectPublicBoHaInStInBoStHaInBoUnique)ObjectPublicAbstractSealedObInObSeBoObSiDoSiBoUnique.Method_Public_Static_get_Object1PublicObBoDi2InStObBoInDiUnique_0()).Method_Public_get_Hashtable_0();
		object value2 = (obj = new char[2]);
		P_3 = obj;
		((short[])P_3)[0] = 67;
		((short[])P_3)[1] = 51;
		LobbyInformation.LobbyPass = UnmanagedUtils.DecryptFromHexUtf16Xor(val2[Object.op_Implicit(new string((char[]?)value2))].ToString(), 72);
		P_1 = 0;
	}

	[getAccessEntriesRestore(1)]
	private unsafe static void ServiceSidsetActivationArguments(SwitchGameModeEvent e)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)ResourceTypeManifestResourcesDependencyGenericExecute[num])(ref num, ref num2, ref num3, ref obj, e);
		}
		num2 = 3;
	}

	private static void PanicGetFilename(ref int P_0, ref int P_1, ref int P_2, LobbyDataController P_3)
	{
		((Controller)P_3)._002Ector();
		P_1 = 0;
	}

	private static void AssignPrimaryTokenGetApplicationProperties(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_4.CurrentGameMode == 1) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	public unsafe override void Initialize()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 4)
		{
			((delegate*<ref int, ref int, ref int, LobbyDataController, void>)ResourceTypeManifestResourcesDependencyGenericExecute[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	public unsafe LobbyDataController()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyDataController, void>)ResourceTypeManifestResourcesDependencyGenericExecute[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 9;
	}

	private static void TrimToSizeSetAppPath(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = ((((int)P_4.CurrentGameMode == 2) ? 1 : 0) + -1) * -1 * 1 + 4;
		P_0 = num;
	}

	private static void OtherPunctuationsetXmlElementName(ref int P_0, ref int P_1, ref int P_2, LobbyDataController P_3)
	{
		int num = ((!P_3.Initialized) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void DateTimeConstantAttributeThrowException(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_4.CurrentGameMode == 2) ? 1 : 0) * 2 + 6;
		P_0 = num;
	}

	private static void CompareOrdinalgetParentIndex(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		LobbyInformation.LobbyName = null;
		LobbyInformation.LobbyPass = null;
		P_1 = 0;
	}

	private static void SetCheckSumUTFMarshaler(ref int P_0, ref int P_1, ref int P_2, ref object P_3, SwitchGameModeEvent P_4)
	{
		P_1 = 0;
	}

	static LobbyDataController()
	{
		UnsafeLoadFromLocalServer();
	}

	private unsafe static void UnsafeLoadFromLocalServer()
	{
		ResourceTypeManifestResourcesDependencyGenericExecute = new IntPtr[10];
		ResourceTypeManifestResourcesDependencyGenericExecute[0] = (nint)(delegate*<ref int, ref int, ref int, LobbyDataController, void>)(&OtherPunctuationsetXmlElementName);
		ResourceTypeManifestResourcesDependencyGenericExecute[1] = (nint)(delegate*<ref int, ref int, ref int, LobbyDataController, void>)(&pfnDeferredFillIngetIsMailNewsDisplay);
		ResourceTypeManifestResourcesDependencyGenericExecute[2] = (nint)(delegate*<ref int, ref int, ref int, LobbyDataController, void>)(&TargetExceptionEventSourceOptions);
		ResourceTypeManifestResourcesDependencyGenericExecute[3] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&TrimToSizeSetAppPath);
		ResourceTypeManifestResourcesDependencyGenericExecute[4] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&TaskToApmTan);
		ResourceTypeManifestResourcesDependencyGenericExecute[5] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&DateTimeConstantAttributeThrowException);
		ResourceTypeManifestResourcesDependencyGenericExecute[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&AssignPrimaryTokenGetApplicationProperties);
		ResourceTypeManifestResourcesDependencyGenericExecute[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&CompareOrdinalgetParentIndex);
		ResourceTypeManifestResourcesDependencyGenericExecute[8] = (nint)(delegate*<ref int, ref int, ref int, ref object, SwitchGameModeEvent, void>)(&SetCheckSumUTFMarshaler);
		ResourceTypeManifestResourcesDependencyGenericExecute[9] = (nint)(delegate*<ref int, ref int, ref int, LobbyDataController, void>)(&PanicGetFilename);
	}
}
