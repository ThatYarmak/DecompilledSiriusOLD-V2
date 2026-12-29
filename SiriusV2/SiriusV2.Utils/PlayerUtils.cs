using System;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes;
using Il2CppGameModes.LobbyMode;
using Il2CppTMPro;
using SiriusV2.Deobfuscator.Extensions.Other;
using SiriusV2.Deobfuscator.Extensions.Players;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Utils;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class PlayerUtils
{
	private static IntPtr[] PercentPositivePatterngetInvalidHandle;

	private unsafe static string NotSupportedReadOnlyCollectiongetEventMapSection(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_LobbyPlayer_0()).transform.position;
		P_4 = position;
		string[] array = new string[5]
		{
			P_4.x.ToString(),
			null,
			null,
			null,
			null
		};
		object obj;
		object value = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYRedirectionProxy.CreateSubKeyResolveAsmEvent))[0] ^ 0x3B);
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYRedirectionProxy.CreateSubKeyResolveAsmEvent))[1] ^ 0xEC);
		array[1] = new string((char[]?)value);
		array[2] = P_4.y.ToString();
		object value2 = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = 44;
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref getExecutionIRuntimeEvidenceFactory.cFileNameeFixedBufferStatus))[1] ^ 0x42);
		array[3] = new string((char[]?)value2);
		array[4] = P_4.z.ToString();
		string result = string.Concat(array);
		P_1 = 0;
		return result;
	}

	private static string StringToHGlobalAutogetSkipVerification(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		P_1 = 0;
		return null;
	}

	public unsafe PlayerUtils()
	{
		int num = 30;
		int num2 = 30;
		num2 = 30;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PlayerUtils, void>)PercentPositivePatterngetInvalidHandle[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 30;
	}

	private static string CMSENTRYPOINTFLAGCUSTOMHOSTSPECIFIEDgetKeyContainerName(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique currentMode = Mod.CurrentMode;
		P_3 = currentMode;
		int num = P_3 - 1;
		num = num - (num - 3) * (((uint)num > 2u) ? 1 : 0) + 16;
		P_0 = num;
		string result = default;
		return result;
	}

	public unsafe static string GetSelfPlayerPosition()
	{
		int num = 20;
		int num2 = 20;
		num2 = 20;
		string result = default;
		int num3 = default;
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique val = default;
		Vector3 val2 = default;
		object obj = default;
		Vector3 val3 = default;
		Vector3 val4 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)PercentPositivePatterngetInvalidHandle[num])(ref num, ref num2, ref num3, ref val, ref val2, ref obj, ref val3, ref val4);
		}
		num2 = 20;
		return result;
	}

	private static string NoGCRegionDomainMask(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique currentMode = Mod.CurrentMode;
		P_3 = currentMode;
		int num = P_3 - 1;
		num = num - (num - 3) * (((uint)num > 2u) ? 1 : 0) + 26;
		P_0 = num;
		string result = default;
		return result;
	}

	private static string TaskWrapperAsyncResultSECURITYLOGONSESSIONDATA(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string lobbyPlayerName = ((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_LobbyPlayer_0().GetLobbyPlayerName();
		P_1 = 10;
		return lobbyPlayerName;
	}

	private unsafe static string tpwItemsTraceOperationEnd(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)MenuScenery.Method_Public_Static_get_MenuScenery_PDM_0().lobbyPlayerCharacter.Method_Public_get_ActorModel_0()).transform.position;
		P_7 = position;
		string[] array = new string[5]
		{
			P_7.x.ToString(),
			null,
			null,
			null,
			null
		};
		object obj;
		object value = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = 44;
		((short[])P_5)[1] = 32;
		array[1] = new string((char[]?)value);
		array[2] = P_7.y.ToString();
		object value2 = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref TraceOperationCreationXmlNsForClrTypeWithNsAndAssembly.GetScopePropsURI))[0] ^ 0x5B);
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref TraceOperationCreationXmlNsForClrTypeWithNsAndAssembly.GetScopePropsURI))[1] ^ 0x21);
		array[3] = new string((char[]?)value2);
		array[4] = P_7.z.ToString();
		string result = string.Concat(array);
		P_1 = 0;
		return result;
	}

	private unsafe static string HostExecutionContextManagerHebrewNumber(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().Method_Public_get_Actor_0()).transform.position;
		P_6 = position;
		string[] array = new string[5]
		{
			P_6.x.ToString(),
			null,
			null,
			null,
			null
		};
		object obj;
		object value = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref FileExistsIDefinitionIdentity.RemotingAssertAppContextDefaultValues))[0] ^ 0xB3);
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref FileExistsIDefinitionIdentity.RemotingAssertAppContextDefaultValues))[1] ^ 0x4B);
		array[1] = new string((char[]?)value);
		array[2] = P_6.y.ToString();
		object value2 = (obj = new char[2]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref BooleangetUtcTicks.FileCodeGroupUseSalt))[0] ^ 0x72);
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref BooleangetUtcTicks.FileCodeGroupUseSalt))[1] ^ 0x5E);
		array[3] = new string((char[]?)value2);
		array[4] = P_6.z.ToString();
		string result = string.Concat(array);
		P_1 = 0;
		return result;
	}

	public unsafe static string GetSelfPlayerPlayFabID()
	{
		int num = 10;
		int num2 = 10;
		num2 = 10;
		string result = default;
		int num3 = default;
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)PercentPositivePatterngetInvalidHandle[num])(ref num, ref num2, ref num3, ref val);
		}
		num2 = 10;
		return result;
	}

	private unsafe static string CaseInsensitiveComparerRemoveAtEnd(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		object obj;
		object value = (obj = new char[4]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref CommonAclToBoolean.StrongNameTokenFromAssemblyExNamedPermissionSets))[0] ^ 0x33);
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref CommonAclToBoolean.StrongNameTokenFromAssemblyExNamedPermissionSets))[1] ^ 0xD4);
		((short[])P_5)[2] = 110;
		((short[])P_5)[3] = 101;
		string result = new string((char[]?)value);
		P_1 = 0;
		return result;
	}

	private static string ResourceManagerControlsetLocked(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string playerID = ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().GetPlayerID();
		P_1 = 0;
		return playerID;
	}

	private static string ForgetPropertyName(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string text = ((TMP_Text)MenuScenery.Method_Public_Static_get_MenuScenery_PDM_0().lobbyPlayerCharacter.Method_Public_get_LobbyCharacterUi_0().nameText).text;
		P_1 = 10;
		return text;
	}

	public unsafe static string GetSelfPlayerNickname()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		string result = default;
		int num3 = default;
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique val = default;
		while (num2 != 10)
		{
			result = ((delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)PercentPositivePatterngetInvalidHandle[num])(ref num, ref num2, ref num3, ref val);
		}
		num2 = 0;
		return result;
	}

	private static string NumLockOnVisibleOnly(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string playerName = ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().GetPlayerName();
		P_1 = 10;
		return playerName;
	}

	private static string OpenExistingVARFLAGFDEFAULTCOLLELEM(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		P_0 = 5;
		string result = default;
		return result;
	}

	private static void InheritedObjectTypePEFileEvidenceFactory(ref int P_0, ref int P_1, ref int P_2, PlayerUtils P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static string ReadPermissionsFileSystemSecurity(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		P_1 = 10;
		return null;
	}

	private static string MuiResourceIdLookupMapEntryLdsflda(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string lobbyPlayerID = ((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_LobbyPlayer_0().GetLobbyPlayerID();
		P_1 = 0;
		return lobbyPlayerID;
	}

	private static string OnlyOnCanceledJson(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		P_0 = 15;
		string result = default;
		return result;
	}

	private static string UseUserProtectedKeyBinaryFormatter(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		string result = MenuScenery.Method_Public_Static_get_MenuScenery_PDM_0().lobbyPlayerCharacter.field_Private_InterfacePublicAbstractObBoObAcBoInOb1BoInUnique_0.Method_Public_Abstract_Virtual_New_get_ValueTypePublicSealedObBy_sVoStVoByVoUnique_1().Decrypt();
		P_1 = 0;
		return result;
	}

	private static string StatusLevelLogicalSetData(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique currentMode = Mod.CurrentMode;
		P_3 = currentMode;
		int num = P_3 - 1;
		num = num - (num - 3) * (((uint)num > 2u) ? 1 : 0) + 6;
		P_0 = num;
		string result = default;
		return result;
	}

	private static string AbortRequestedActive(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique P_3, ref Vector3 P_4, ref object P_5, ref Vector3 P_6, ref Vector3 P_7)
	{
		P_0 = 25;
		string result = default;
		return result;
	}

	static PlayerUtils()
	{
		HeaderNamespaceU();
	}

	private unsafe static void HeaderNamespaceU()
	{
		PercentPositivePatterngetInvalidHandle = new IntPtr[31];
		PercentPositivePatterngetInvalidHandle[0] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&StatusLevelLogicalSetData);
		PercentPositivePatterngetInvalidHandle[1] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&OpenExistingVARFLAGFDEFAULTCOLLELEM);
		PercentPositivePatterngetInvalidHandle[2] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&TaskWrapperAsyncResultSECURITYLOGONSESSIONDATA);
		PercentPositivePatterngetInvalidHandle[3] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&NumLockOnVisibleOnly);
		PercentPositivePatterngetInvalidHandle[4] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&ForgetPropertyName);
		PercentPositivePatterngetInvalidHandle[5] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&ReadPermissionsFileSystemSecurity);
		PercentPositivePatterngetInvalidHandle[6] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&NumLockOnVisibleOnly);
		PercentPositivePatterngetInvalidHandle[7] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&TaskWrapperAsyncResultSECURITYLOGONSESSIONDATA);
		PercentPositivePatterngetInvalidHandle[8] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&ForgetPropertyName);
		PercentPositivePatterngetInvalidHandle[9] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&OpenExistingVARFLAGFDEFAULTCOLLELEM);
		PercentPositivePatterngetInvalidHandle[10] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&CMSENTRYPOINTFLAGCUSTOMHOSTSPECIFIEDgetKeyContainerName);
		PercentPositivePatterngetInvalidHandle[11] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&OnlyOnCanceledJson);
		PercentPositivePatterngetInvalidHandle[12] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&MuiResourceIdLookupMapEntryLdsflda);
		PercentPositivePatterngetInvalidHandle[13] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&ResourceManagerControlsetLocked);
		PercentPositivePatterngetInvalidHandle[14] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&UseUserProtectedKeyBinaryFormatter);
		PercentPositivePatterngetInvalidHandle[15] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&StringToHGlobalAutogetSkipVerification);
		PercentPositivePatterngetInvalidHandle[16] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&ResourceManagerControlsetLocked);
		PercentPositivePatterngetInvalidHandle[17] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&MuiResourceIdLookupMapEntryLdsflda);
		PercentPositivePatterngetInvalidHandle[18] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&UseUserProtectedKeyBinaryFormatter);
		PercentPositivePatterngetInvalidHandle[19] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, string>)(&OnlyOnCanceledJson);
		PercentPositivePatterngetInvalidHandle[20] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&NoGCRegionDomainMask);
		PercentPositivePatterngetInvalidHandle[21] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&AbortRequestedActive);
		PercentPositivePatterngetInvalidHandle[22] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&NotSupportedReadOnlyCollectiongetEventMapSection);
		PercentPositivePatterngetInvalidHandle[23] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&HostExecutionContextManagerHebrewNumber);
		PercentPositivePatterngetInvalidHandle[24] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&tpwItemsTraceOperationEnd);
		PercentPositivePatterngetInvalidHandle[25] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&CaseInsensitiveComparerRemoveAtEnd);
		PercentPositivePatterngetInvalidHandle[26] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&HostExecutionContextManagerHebrewNumber);
		PercentPositivePatterngetInvalidHandle[27] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&NotSupportedReadOnlyCollectiongetEventMapSection);
		PercentPositivePatterngetInvalidHandle[28] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&tpwItemsTraceOperationEnd);
		PercentPositivePatterngetInvalidHandle[29] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique, ref Vector3, ref object, ref Vector3, ref Vector3, string>)(&AbortRequestedActive);
		PercentPositivePatterngetInvalidHandle[30] = (nint)(delegate*<ref int, ref int, ref int, PlayerUtils, void>)(&InheritedObjectTypePEFileEvidenceFactory);
	}
}
