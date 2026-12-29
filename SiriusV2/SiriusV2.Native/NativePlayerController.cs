using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Players;
using Il2CppGameModes.LobbyMode;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using SiriusV2.Deobfuscator.Extensions.Players;
using SiriusV2.Imports;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Native;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class NativePlayerController
{
	private static IntPtr[] getIsNetFxLegacySecurityPolicyIsRelativeFileUrl;

	private unsafe static void BCompilerGlobalScopeAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_14 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_15 = new DefaultInterpolatedStringHandler(28, 1);
		object obj;
		object value = (obj = new char[28]);
		P_8 = obj;
		((short[])P_8)[0] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[0] ^ 0x86);
		((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[1] ^ 0xCE);
		((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[2] ^ 0xA2);
		((short[])P_8)[3] = 108;
		((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[4] ^ 0x36);
		((short[])P_8)[5] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[5] ^ 0xC3);
		((short[])P_8)[6] = 104;
		((short[])P_8)[7] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[7] ^ 0x5B);
		((short[])P_8)[8] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[8] ^ 0xE6);
		((short[])P_8)[9] = 116;
		((short[])P_8)[10] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[10] ^ 0x40);
		((short[])P_8)[11] = 104;
		((short[])P_8)[12] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[12] ^ 0x9E);
		((short[])P_8)[13] = 108;
		((short[])P_8)[14] = 97;
		((short[])P_8)[15] = 121;
		((short[])P_8)[16] = 101;
		((short[])P_8)[17] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[17] ^ 0x8C);
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[18] ^ 6);
		((short[])P_8)[19] = 32;
		((short[])P_8)[20] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[20] ^ 0xFE);
		((short[])P_8)[21] = 97;
		((short[])P_8)[22] = 105;
		((short[])P_8)[23] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[23] ^ 0xF4);
		((short[])P_8)[24] = 101;
		((short[])P_8)[25] = 100;
		((short[])P_8)[26] = (short)(((byte*)Unsafe.AsPointer(ref getCapacityConnectorPunctuation.TaskCanceledExceptionBestFitMapping))[26] ^ 0x65);
		((short[])P_8)[27] = 32;
		P_15.AppendLiteral(new string((char[]?)value));
		P_15.AppendFormatted(P_14);
		logger.Error(P_15.ToStringAndClear());
		P_1 = 18;
		P_2 = 12;
	}

	private static void getIsAnsiClassNameSpaceExtractor(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_4.Count) ? 1 : 0) * -7 + 10;
		P_0 = num2;
	}

	private static void GetChildrensetName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		CGUI.SetPlayers(lobby: true, P_5.ToArray());
		P_1 = 3;
		P_2 = 25;
	}

	public unsafe static Player GetSelectedMatchPlayer()
	{
		int num = 26;
		int num2 = 26;
		num2 = 26;
		Player result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Player>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num])(ref num, ref num2, ref num3);
		}
		num2 = 26;
		return result;
	}

	private static void AddOpcodeDeploymentManifestBytes(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		CGUI.SetPlayers(lobby: false, P_5);
		P_1 = 18;
		P_2 = 12;
	}

	private static void getDayNamesgetStructuralEqualityComparer(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		int num = ((P_6 < P_4.Count) ? 1 : 0) * -7 + 23;
		P_0 = num;
	}

	private static Player AddTicksDisallowBindingRedirectsValue(ref int P_0, ref int P_1, ref int P_2)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		Player val = new Player(GetDirectoryNameINVOKEKIND(lobby: false));
		P_1 = 0;
		return val;
	}

	private static void LoaderInformationExchange(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		List<CGUI.PlayerListEntry> list = new List<CGUI.PlayerListEntry>(P_4.Count);
		P_5 = list;
		int num = 0;
		P_6 = num;
		P_0 = 22;
	}

	private static IntPtr getNoneHostCanGenerate(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, bool P_4)
	{
		IntPtr selectedPlayer = CGUI.GetSelectedPlayer(P_4);
		P_3 = selectedPlayer;
		int num = ((!(P_3 == IntPtr.Zero)) ? 1 : 0) * 1 + 29;
		P_0 = num;
		IntPtr result = default;
		return result;
	}

	private static void TargetSetScopeRange(ref int P_0, ref int P_1, ref int P_2, byte[] P_3, bool P_4, int P_5)
	{
		P_1 = 0;
	}

	private unsafe static void typekindPublicationOnly(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_12 = P_3;
		Instance logger = Melon<Mod>.Logger;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		P_13 = defaultInterpolatedStringHandler;
		object obj;
		object value = (obj = new char[26]);
		P_8 = obj;
		((short[])P_8)[0] = 70;
		((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[1] ^ 0x12);
		((short[])P_8)[2] = 105;
		((short[])P_8)[3] = 108;
		((short[])P_8)[4] = 101;
		((short[])P_8)[5] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[5] ^ 0xF1);
		((short[])P_8)[6] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[6] ^ 0x4E);
		((short[])P_8)[7] = 116;
		((short[])P_8)[8] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[8] ^ 0x3D);
		((short[])P_8)[9] = 32;
		((short[])P_8)[10] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[10] ^ 0x13);
		((short[])P_8)[11] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[11] ^ 0x74);
		((short[])P_8)[12] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[12] ^ 0x8B);
		((short[])P_8)[13] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[13] ^ 0xE4);
		((short[])P_8)[14] = 101;
		((short[])P_8)[15] = 115;
		((short[])P_8)[16] = 115;
		((short[])P_8)[17] = 32;
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[18] ^ 0x19);
		((short[])P_8)[19] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[19] ^ 0xC6);
		((short[])P_8)[20] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[20] ^ 0x4D);
		((short[])P_8)[21] = 121;
		((short[])P_8)[22] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[22] ^ 0xF5);
		((short[])P_8)[23] = 114;
		((short[])P_8)[24] = (short)(((byte*)Unsafe.AsPointer(ref JulianEraStartNoGCRegionStatus.ToSerializedStringDefineGenericParameters))[24] ^ 0xC9);
		((short[])P_8)[25] = 35;
		P_13.AppendLiteral(new string((char[]?)value));
		P_13.AppendFormatted(P_6);
		object value2 = (obj = new char[2]);
		P_8 = obj;
		((short[])P_8)[0] = 58;
		((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetDaysInYearReflectionOnlyGetType.SerializationObjectManagerRaiseMethod))[1] ^ 0x11);
		P_13.AppendLiteral(new string((char[]?)value2));
		P_13.AppendFormatted(P_12.Message);
		logger.Warning(P_13.ToStringAndClear());
		P_1 = 18;
		P_2 = 8;
	}

	private static void CallConvFastcallBindToStorage(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		int num = ((P_6 < P_4.Count) ? 1 : 0) * -7 + 10;
		P_0 = num;
	}

	private static LobbyPlayer VTBYREFIsReEntrant(ref int P_0, ref int P_1, ref int P_2)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		LobbyPlayer val = new LobbyPlayer(GetDirectoryNameINVOKEKIND(lobby: true));
		P_1 = 0;
		return val;
	}

	private static void RemotingIdentityIDGuidLUNARETOROKUYOU(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		LobbyPlayer val = P_4[P_6];
		P_7 = val;
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 4 + 17;
		P_0 = num;
	}

	private static void TYPEFLAGFAPPOBJECTgetCommandLineParameters(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		List<LobbyPlayer> val = ((LobbyControllerBase)LobbyController.Method_Public_Static_get_LobbyController_PDM_0()).players.Method_Public_get_List_1_LobbyPlayer_0();
		P_4 = val;
		int num = ((P_4 != null) ? 1 : 0) * 1 + 14;
		P_0 = num;
	}

	private static void ImplementedInterfacesOI(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		List<CGUI.PlayerListEntry> list = new List<CGUI.PlayerListEntry>(P_4.Count);
		P_5 = list;
		int num = 0;
		P_6 = num;
		P_0 = 9;
	}

	private static void AddressOfMemberAppId(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		Player val = P_4[P_6];
		P_7 = val;
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 4 + 4;
		P_0 = num;
	}

	private static void removeContractFailedEmpty(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_0 = 6;
	}

	private static void PrivateBinPathProbesetTypeName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		CGUI.SetPlayers(lobby: false, Array.Empty<CGUI.PlayerListEntry>());
		P_1 = 18;
		P_2 = 12;
	}

	private static IntPtr SizeOfAddField(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, bool P_4)
	{
		IntPtr result = P_3;
		P_1 = 0;
		return result;
	}

	private unsafe static void MetadataTokenStringValue(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_14 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_15 = new DefaultInterpolatedStringHandler(28, 1);
		object obj;
		object value = (obj = new char[28]);
		P_8 = obj;
		((short[])P_8)[0] = 80;
		((short[])P_8)[1] = 117;
		((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[2] ^ 0xF1);
		((short[])P_8)[3] = 108;
		((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[4] ^ 0);
		((short[])P_8)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[5] ^ 0xC1);
		((short[])P_8)[6] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[6] ^ 0x65);
		((short[])P_8)[7] = 76;
		((short[])P_8)[8] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[8] ^ 0x4B);
		((short[])P_8)[9] = 98;
		((short[])P_8)[10] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[10] ^ 0xE0);
		((short[])P_8)[11] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[11] ^ 0x94);
		((short[])P_8)[12] = 80;
		((short[])P_8)[13] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[13] ^ 0xD7);
		((short[])P_8)[14] = 97;
		((short[])P_8)[15] = 121;
		((short[])P_8)[16] = 101;
		((short[])P_8)[17] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[17] ^ 0xCA);
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[18] ^ 0x20);
		((short[])P_8)[19] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[19] ^ 0xF6);
		((short[])P_8)[20] = 102;
		((short[])P_8)[21] = 97;
		((short[])P_8)[22] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[22] ^ 0xFB);
		((short[])P_8)[23] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[23] ^ 0xDC);
		((short[])P_8)[24] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[24] ^ 0xFE);
		((short[])P_8)[25] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[25] ^ 0xC1);
		((short[])P_8)[26] = 58;
		((short[])P_8)[27] = (short)(((byte*)Unsafe.AsPointer(ref IsolatedStorageFilePermissionAttributegetDirectory.getKeyDataWebpage))[27] ^ 0x8D);
		P_15.AppendLiteral(new string((char[]?)value));
		P_15.AppendFormatted(P_14);
		logger.Error(P_15.ToStringAndClear());
		P_1 = 3;
		P_2 = 25;
	}

	private static void AtImpliedSafeArraySubType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_1 = 0;
	}

	private unsafe static void MBTickCount(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_12 = P_3;
		Instance logger = Melon<Mod>.Logger;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		P_13 = defaultInterpolatedStringHandler;
		object obj;
		object value = (obj = new char[26]);
		P_8 = obj;
		((short[])P_8)[0] = 70;
		((short[])P_8)[1] = 97;
		((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[2] ^ 0xC2);
		((short[])P_8)[3] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[3] ^ 0xB8);
		((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[4] ^ 0xF6);
		((short[])P_8)[5] = 100;
		((short[])P_8)[6] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[6] ^ 0x6C);
		((short[])P_8)[7] = 116;
		((short[])P_8)[8] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[8] ^ 0x68);
		((short[])P_8)[9] = 32;
		((short[])P_8)[10] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[10] ^ 0x8E);
		((short[])P_8)[11] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[11] ^ 0x1B);
		((short[])P_8)[12] = 111;
		((short[])P_8)[13] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[13] ^ 0xE7);
		((short[])P_8)[14] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[14] ^ 0xE6);
		((short[])P_8)[15] = 115;
		((short[])P_8)[16] = 115;
		((short[])P_8)[17] = 32;
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[18] ^ 0x64);
		((short[])P_8)[19] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[19] ^ 0x11);
		((short[])P_8)[20] = 97;
		((short[])P_8)[21] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[21] ^ 0xE9);
		((short[])P_8)[22] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[22] ^ 0xB3);
		((short[])P_8)[23] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[23] ^ 0xCF);
		((short[])P_8)[24] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[24] ^ 0xA9);
		((short[])P_8)[25] = (short)(((byte*)Unsafe.AsPointer(ref DescriptionMetadataProductNormalizationForm.SinkStackAllGroups))[25] ^ 0x9F);
		P_13.AppendLiteral(new string((char[]?)value));
		P_13.AppendFormatted(P_6);
		object value2 = (obj = new char[2]);
		P_8 = obj;
		((short[])P_8)[0] = (short)(((byte*)Unsafe.AsPointer(ref AddScalarMulticastNotSupportedException.CspKeyContainerInfoTypeDependencyAttribute))[0] ^ 0x61);
		((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref AddScalarMulticastNotSupportedException.CspKeyContainerInfoTypeDependencyAttribute))[1] ^ 0xAB);
		P_13.AppendLiteral(new string((char[]?)value2));
		P_13.AppendFormatted(P_12.Message);
		logger.Warning(P_13.ToStringAndClear());
		P_1 = 3;
		P_2 = 21;
	}

	private static void FieldDefSoapInteger(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_1 = 13;
	}

	private unsafe static void GenericIdentityINVOCATIONFLAGSCONTAINSSTACKPOINTERS(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		string text = P_7.GetPlayerName();
		if (text == null)
		{
			object obj;
			object value = (obj = new char[7]);
			P_8 = obj;
			((short[])P_8)[0] = 85;
			((short[])P_8)[1] = 110;
			((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref SoapDayEncrypted.GregorianCalendarTypesAssemblyIsPrivate))[2] ^ 0x6C);
			((short[])P_8)[3] = (short)(((byte*)Unsafe.AsPointer(ref SoapDayEncrypted.GregorianCalendarTypesAssemblyIsPrivate))[3] ^ 0x84);
			((short[])P_8)[4] = 111;
			((short[])P_8)[5] = 119;
			((short[])P_8)[6] = 110;
			text = new string((char[]?)value);
		}
		string text2 = text;
		P_9 = text2;
		string text3 = P_7.GetPlayerID();
		if (text3 == null)
		{
			object obj;
			object value2 = (obj = new char[7]);
			P_8 = obj;
			((short[])P_8)[0] = 85;
			((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref CngSignatureIDEnableJITcompileTracking.GetDateTimeArraySoapYearMonth))[1] ^ 0x17);
			((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref CngSignatureIDEnableJITcompileTracking.GetDateTimeArraySoapYearMonth))[2] ^ 7);
			((short[])P_8)[3] = (short)(((byte*)Unsafe.AsPointer(ref CngSignatureIDEnableJITcompileTracking.GetDateTimeArraySoapYearMonth))[3] ^ 0x21);
			((short[])P_8)[4] = 111;
			((short[])P_8)[5] = (short)(((byte*)Unsafe.AsPointer(ref CngSignatureIDEnableJITcompileTracking.GetDateTimeArraySoapYearMonth))[5] ^ 0xED);
			((short[])P_8)[6] = 110;
			text3 = new string((char[]?)value2);
		}
		string text4 = text3;
		P_10 = text4;
		bool flag = P_7.IsNeighbor();
		P_11 = flag;
		P_5.Add(new CGUI.PlayerListEntry(((Il2CppObjectBase)P_7).Pointer, P_9, P_10, P_11, P_6));
		P_1 = 18;
		P_2 = 8;
	}

	private unsafe static IntPtr GetDirectoryNameINVOKEKIND(bool lobby)
	{
		int num = 28;
		int num2 = 28;
		num2 = 28;
		IntPtr result = default;
		int num3 = default;
		IntPtr intPtr = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref IntPtr, bool, IntPtr>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num])(ref num, ref num2, ref num3, ref intPtr, lobby);
		}
		num2 = 28;
		return result;
	}

	public unsafe static void SetAvatarPng(bool lobby, int index, byte[] encodedPngOrJpg)
	{
		int num = 31;
		int num2 = 31;
		num2 = 31;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, byte[], bool, int, void>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num])(ref num, ref num2, ref num3, encodedPngOrJpg, lobby, index);
		}
		num2 = 31;
	}

	private static void ToLowerInvariantsetEventHandle(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((((Il2CppObjectBase)P_7).Pointer == IntPtr.Zero) ? 1 : 0) * 3 + 18;
		P_0 = num;
	}

	private static void ClientSendMonday(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((((Il2CppObjectBase)P_7).Pointer == IntPtr.Zero) ? 1 : 0) * 3 + 5;
		P_0 = num;
	}

	private static void BackgroundGreenTraceLevel(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<Player> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref Player P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		List<Player> val = ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_List_1_Player_1();
		P_4 = val;
		int num = ((P_4 != null) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void CompletionNotificationopIncrement(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_4.Count) ? 1 : 0) * -7 + 23;
		P_0 = num2;
	}

	public unsafe static LobbyPlayer GetSelectedLobbyPlayer()
	{
		int num = 27;
		int num2 = 27;
		num2 = 27;
		LobbyPlayer result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, LobbyPlayer>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num])(ref num, ref num2, ref num3);
		}
		num2 = 27;
		return result;
	}

	private static void NameSpaceExtractorgetTrademark(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		P_0 = 19;
	}

	private static void WriterSeqNumOffset(ref int P_0, ref int P_1, ref int P_2, byte[] P_3, bool P_4, int P_5)
	{
		int num = ((P_3 == null) ? 1 : 0) * 1 + 32;
		P_0 = num;
	}

	public unsafe static void PublishMatchPlayers()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref GetEncodingAddConnectAccess.NoNameGenerateAppDomainEvidence);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 0;
		int num4 = 0;
		num4 = 0;
		int try0017_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		List<Player> val = default;
		List<CGUI.PlayerListEntry> list = default;
		int num27 = default;
		Player val2 = default;
		object obj3 = default;
		string text = default;
		string text2 = default;
		bool flag = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		Exception ex4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0017_dispatch)
				{
				case 724:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 3;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 352 + num9 * 80 + 56 + num2);
							num11 = *(int*)(ptr + 352 + num9 * 80 + 48 + num2);
							if (num6 < num10 + num11)
							{
								if (num10 <= num6)
								{
									break;
								}
								num8 = num9 - 1;
							}
							else
							{
								num7 = num9 + 1;
							}
						}
						int num12 = num9;
						int num13 = *(int*)(ptr + 352 + num12 * 80 + 72 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
								{
									int num16 = (int)array[7];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 8 + num2);
										num11 = 0;
										num10 = 4;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 672 + num9 * 48 + 32 + num2);
											num7 = *(int*)(ptr + 672 + num9 * 48 + 24 + num2);
											if (num18 < num8 + num7)
											{
												if (num8 <= num18)
												{
													break;
												}
												num10 = num9 - 1;
											}
											else
											{
												num11 = num9 + 1;
											}
										}
										num13 = num9;
										num12 = *(int*)(ptr + 672 + num13 * 48 + 40 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[6];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[0];
									if (num19 != 0 && num19 != 2 && num19 == 1)
									{
										break;
									}
									int num20 = (int)array[7];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 8 + num2);
										num7 = 0;
										num8 = 4;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 672 + num9 * 48 + 32 + num2);
											num11 = *(int*)(ptr + 672 + num9 * 48 + 24 + num2);
											if (num6 < num10 + num11)
											{
												if (num10 <= num6)
												{
													break;
												}
												num8 = num9 - 1;
											}
											else
											{
												num7 = num9 + 1;
											}
										}
										num12 = num9;
										num13 = *(int*)(ptr + 672 + num12 * 48 + 40 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[6];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 48 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 72 + num2);
									if (3 != num8)
									{
										goto IL_05cc;
									}
									num7 = *(int*)(ptr + num6 + 80 + num2);
									if (num7 != -1)
									{
										object obj = array2[num7];
										if (obj == null)
										{
											array2[num7] = Type.GetTypeFromHandle(array3[num7]);
											obj = array2[num7];
										}
										if (!((Type)obj).IsInstanceOfType((object?)ex))
										{
											num6 = *(int*)(ptr + num6 + 48 + num2);
											continue;
										}
									}
									goto IL_0634;
								}
								num14 = *(int*)(ptr + num14 + 56 + num2);
								continue;
							}
							goto IL_04f9;
							IL_05cc:
							if (4 != num8)
							{
								num14 = *(int*)(ptr + num14 + 56 + num2);
								continue;
							}
							goto IL_074f;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[7] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 72 + num2);
							if (3 != num22)
							{
								goto IL_00a1;
							}
							num14 = *(int*)(ptr + num5 + 80 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[3]))
								{
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_00fc;
						}
						goto IL_02b5;
						IL_02b5:
						array = (object[])array[6];
						ex = (Exception)array4[3];
						num23 = (int)array4[2];
						continue;
						IL_0634:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 64 + num2) + 56 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 8 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[6] = array;
								array4[3] = ex;
								array4[2] = num15;
								array4[7] = num18;
								array4[0] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + 8 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 72 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 8 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[6] = array;
								array4[3] = ex;
								array4[2] = num15;
								array4[7] = num9;
								array4[4] = num18;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 8 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 56 + num2);
						}
						break;
						IL_00fc:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 64 + num2) + 56 + num2);
						num15 = (int)array4[2];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 8 + num2);
								ex2 = (Exception)array4[3];
								array = (object[])array[6];
								array5 = new object[8];
								array5[5] = 0;
								array5[6] = array;
								array5[3] = array4[3];
								array5[2] = (int)array4[2];
								array5[7] = num13;
								array5[0] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + 8 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 72 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 8 + num2);
								array = (object[])array[6];
								array5 = new object[8];
								array5[5] = 0;
								array5[6] = array;
								array5[3] = array4[3];
								array5[2] = (int)array4[2];
								array5[7] = num19;
								array5[4] = num13;
								array5[0] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 8 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 56 + num2);
						}
						break;
						IL_074f:
						num24 = *(int*)(ptr + num6 + 40 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[6] = array;
						array4[3] = ex;
						array4[2] = num15;
						array4[7] = num6;
						array4[0] = 1;
						array = array4;
						num3 = *(int*)(ptr + num6 + 40 + num2);
						break;
						IL_04f9:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 72 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 56 + num2);
						}
						num18 = *(int*)(ptr + num12 + 8 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[6] = array;
						array4[3] = ex;
						array4[2] = num15;
						array4[7] = -1;
						array4[4] = -1;
						array4[0] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + 8 + num2);
						break;
						IL_00a1:
						if (4 != num22)
						{
							goto IL_02b5;
						}
						num6 = *(int*)(ptr + num5 + 40 + num2);
						ex2 = (Exception)array4[3];
						array = (object[])array[6];
						array5 = new object[8];
						array5[5] = 0;
						array5[6] = array;
						array5[3] = array4[3];
						array5[2] = (int)array4[2];
						array5[7] = num5;
						array5[0] = 1;
						array = array5;
						num3 = *(int*)(ptr + num5 + 40 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 13:
						num4 = 0;
						return;
					case 18:
					{
						num4 = 0;
						int num14 = num26;
						int num28 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 3;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 352 + num6 * 80 + 56 + num2);
							num8 = *(int*)(ptr + 352 + num6 * 80 + 48 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						int num15 = num6;
						int num19 = *(int*)(ptr + 352 + num15 * 80 + 72 + num2);
						int num13 = num19;
						num8 = num28;
						num7 = 0;
						num6 = 3;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 352 + num5 * 80 + 56 + num2);
							num22 = *(int*)(ptr + 352 + num5 * 80 + 48 + num2);
							if (num8 < num14 + num22)
							{
								if (num14 <= num8)
								{
									break;
								}
								num6 = num5 - 1;
							}
							else
							{
								num7 = num5 + 1;
							}
						}
						num15 = num5;
						int num9 = *(int*)(ptr + 352 + num15 * 80 + 72 + num2);
						num19 = num9;
						num22 = num28;
						num14 = 0;
						num5 = 4;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 672 + num6 * 48 + 32 + num2);
							num8 = *(int*)(ptr + 672 + num6 * 48 + 24 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						num15 = num6;
						int num10 = *(int*)(ptr + 672 + num15 * 48 + 40 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[5] != 1)
							{
								int num29 = (int)array[7];
								int num30;
								if (num13 == -1)
								{
									num30 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 8 + num2);
									num8 = 0;
									num7 = 4;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 672 + num6 * 48 + 32 + num2);
										num14 = *(int*)(ptr + 672 + num6 * 48 + 24 + num2);
										if (num11 < num5 + num14)
										{
											if (num5 <= num11)
											{
												break;
											}
											num7 = num6 - 1;
										}
										else
										{
											num8 = num6 + 1;
										}
									}
									num10 = num6;
									num15 = *(int*)(ptr + 672 + num10 * 48 + 40 + num2);
									num30 = num15;
								}
								if (num29 == num30)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 56 + num2);
											continue;
										}
										goto IL_0a05;
									}
									num3 = num28;
									break;
								}
								if ((int)array[7] == num9)
								{
									num3 = num28;
									break;
								}
								array = (object[])array[6];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 56 + num2);
									continue;
								}
								goto IL_0ace;
							}
							num3 = num28;
							break;
							IL_0a05:
							num10 = *(int*)(ptr + num13 + 72 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 8 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[6] = array;
								array4[1] = num28;
								array4[7] = num10;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num10 + 8 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 56 + num2);
							continue;
							IL_0ace:
							num14 = *(int*)(ptr + num13 + 72 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 8 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[6] = array;
								array4[1] = num28;
								array4[7] = num14;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num14 + 8 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 56 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num3])(ref num3, ref num4, ref num26, ex2, ref val, ref list, ref num27, ref val2, ref obj3, ref text, ref text2, ref flag, ref ex3, ref defaultInterpolatedStringHandler, ref ex4, ref defaultInterpolatedStringHandler2);
						break;
					}
				}
			}
			catch (Exception ex5)
			{
				if (num25 != 1)
				{
					ex = ex5;
					num23 = -1;
					try0017_dispatch = 724;
					continue;
				}
				throw ex5;
			}
		}
	}

	private unsafe static void getDataMatch(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		string text = P_7.GetLobbyPlayerName();
		if (text == null)
		{
			object obj;
			object value = (obj = new char[7]);
			P_8 = obj;
			((short[])P_8)[0] = (short)(((byte*)Unsafe.AsPointer(ref AddCurrentSize.FieldAccessMaskBinaryMethodReturnMessage))[0] ^ 0xB5);
			((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref AddCurrentSize.FieldAccessMaskBinaryMethodReturnMessage))[1] ^ 0x77);
			((short[])P_8)[2] = 107;
			((short[])P_8)[3] = 110;
			((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref AddCurrentSize.FieldAccessMaskBinaryMethodReturnMessage))[4] ^ 0x1F);
			((short[])P_8)[5] = 119;
			((short[])P_8)[6] = 110;
			text = new string((char[]?)value);
		}
		string text2 = text;
		P_9 = text2;
		string text3 = P_7.GetLobbyPlayerID();
		if (text3 == null)
		{
			object obj;
			object value2 = (obj = new char[7]);
			P_8 = obj;
			((short[])P_8)[0] = 85;
			((short[])P_8)[1] = 110;
			((short[])P_8)[2] = 107;
			((short[])P_8)[3] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionEntryPointSection.ISymbolDocumentsetDefaultRequestSet))[3] ^ 0x49);
			((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionEntryPointSection.ISymbolDocumentsetDefaultRequestSet))[4] ^ 0xA1);
			((short[])P_8)[5] = 119;
			((short[])P_8)[6] = 110;
			text3 = new string((char[]?)value2);
		}
		string text4 = text3;
		P_10 = text4;
		bool flag = false;
		P_11 = flag;
		P_5.Add(new CGUI.PlayerListEntry(((Il2CppObjectBase)P_7).Pointer, P_9, P_10, P_11, P_6));
		P_1 = 3;
		P_2 = 21;
	}

	private static void WellKnownGroupgetSystemConfigurationFile(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<LobbyPlayer> P_4, ref List<CGUI.PlayerListEntry> P_5, ref int P_6, ref LobbyPlayer P_7, ref object P_8, ref string P_9, ref string P_10, ref bool P_11, ref Exception P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15)
	{
		CGUI.SetPlayers(lobby: false, Array.Empty<CGUI.PlayerListEntry>());
		P_1 = 3;
		P_2 = 25;
	}

	private static IntPtr WindowsValueFixup(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, bool P_4)
	{
		IntPtr zero = IntPtr.Zero;
		P_1 = 0;
		return zero;
	}

	private static void GenerateIVgetEnd(ref int P_0, ref int P_1, ref int P_2, byte[] P_3, bool P_4, int P_5)
	{
		CGUI.SetPlayerAvatarBytes(P_4, ((Il2CppObjectBase)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_List_1_Player_1()[P_5]).Pointer, P_3, P_3.Length);
		P_1 = 0;
	}

	private static void setRolegetExists(ref int P_0, ref int P_1, ref int P_2, byte[] P_3, bool P_4, int P_5)
	{
		int num = ((P_3.Length != 0) ? 1 : 0) * 1 + 33;
		P_0 = num;
	}

	public unsafe static void PublishLobbyPlayers()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref IsolatedStoragePermissionAttributeStartOffset.BeginBufferedArrayGreen);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 13;
		int num4 = 13;
		num4 = 13;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		List<LobbyPlayer> val = default;
		List<CGUI.PlayerListEntry> list = default;
		int num27 = default;
		LobbyPlayer val2 = default;
		object obj3 = default;
		string text = default;
		string text2 = default;
		bool flag = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		Exception ex4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 725:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 3;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 288 + num9 * 80 + 48 + num2);
							num11 = *(int*)(ptr + 288 + num9 * 80 + 16 + num2);
							if (num6 < num10 + num11)
							{
								if (num10 <= num6)
								{
									break;
								}
								num8 = num9 - 1;
							}
							else
							{
								num7 = num9 + 1;
							}
						}
						int num12 = num9;
						int num13 = *(int*)(ptr + 288 + num12 * 80 + 72 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
								{
									int num16 = (int)array[7];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 32 + num2);
										num11 = 0;
										num10 = 4;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 608 + num9 * 64 + 40 + num2);
											num7 = *(int*)(ptr + 608 + num9 * 64 + 8 + num2);
											if (num18 < num8 + num7)
											{
												if (num8 <= num18)
												{
													break;
												}
												num10 = num9 - 1;
											}
											else
											{
												num11 = num9 + 1;
											}
										}
										num13 = num9;
										num12 = *(int*)(ptr + 608 + num13 * 64 + 56 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[1];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[4];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[7];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 32 + num2);
										num7 = 0;
										num8 = 4;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 608 + num9 * 64 + 40 + num2);
											num11 = *(int*)(ptr + 608 + num9 * 64 + 8 + num2);
											if (num6 < num10 + num11)
											{
												if (num10 <= num6)
												{
													break;
												}
												num8 = num9 - 1;
											}
											else
											{
												num7 = num9 + 1;
											}
										}
										num12 = num9;
										num13 = *(int*)(ptr + 608 + num12 * 64 + 56 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[1];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 16 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 16 + num2);
									if (3 != num8)
									{
										goto IL_05cf;
									}
									num7 = *(int*)(ptr + num6 + 64 + num2);
									if (num7 != -1)
									{
										object obj = array2[num7];
										if (obj == null)
										{
											array2[num7] = Type.GetTypeFromHandle(array3[num7]);
											obj = array2[num7];
										}
										if (!((Type)obj).IsInstanceOfType((object?)ex))
										{
											num6 = *(int*)(ptr + num6 + 48 + num2);
											continue;
										}
									}
									goto IL_0637;
								}
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_04fa;
							IL_05cf:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_0756;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[7] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 16 + num2);
							if (3 != num22)
							{
								goto IL_00a4;
							}
							num14 = *(int*)(ptr + num5 + 64 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[0]))
								{
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_00ff;
						}
						goto IL_02b6;
						IL_02b6:
						array = (object[])array[1];
						ex = (Exception)array4[0];
						num23 = (int)array4[6];
						continue;
						IL_0637:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 40 + num2) + 40 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 32 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[1] = array;
								array4[0] = ex;
								array4[6] = num15;
								array4[7] = num18;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 32 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 64 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 32 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[1] = array;
								array4[0] = ex;
								array4[6] = num15;
								array4[7] = num9;
								array4[3] = num18;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 32 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 40 + num2);
						}
						break;
						IL_00ff:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 40 + num2) + 40 + num2);
						num15 = (int)array4[6];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 32 + num2);
								ex2 = (Exception)array4[0];
								array = (object[])array[1];
								array5 = new object[8];
								array5[5] = 0;
								array5[1] = array;
								array5[0] = array4[0];
								array5[6] = (int)array4[6];
								array5[7] = num13;
								array5[4] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 32 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 64 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 32 + num2);
								array = (object[])array[1];
								array5 = new object[8];
								array5[5] = 0;
								array5[1] = array;
								array5[0] = array4[0];
								array5[6] = (int)array4[6];
								array5[7] = num19;
								array5[3] = num13;
								array5[4] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 32 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 40 + num2);
						}
						break;
						IL_0756:
						num24 = *(int*)(ptr + num6 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[1] = array;
						array4[0] = ex;
						array4[6] = num15;
						array4[7] = num6;
						array4[4] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + num2);
						break;
						IL_04fa:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 64 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
						}
						num18 = *(int*)(ptr + num12 + 32 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[1] = array;
						array4[0] = ex;
						array4[6] = num15;
						array4[7] = -1;
						array4[3] = -1;
						array4[4] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 32 + num2);
						break;
						IL_00a4:
						if (1 != num22)
						{
							goto IL_02b6;
						}
						num6 = *(int*)(ptr + num5 + num2);
						ex2 = (Exception)array4[0];
						array = (object[])array[1];
						array5 = new object[8];
						array5[5] = 0;
						array5[1] = array;
						array5[0] = array4[0];
						array5[6] = (int)array4[6];
						array5[7] = num5;
						array5[4] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 13;
						return;
					case 3:
					{
						num4 = 13;
						int num14 = num26;
						int num28 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 3;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 288 + num6 * 80 + 48 + num2);
							num8 = *(int*)(ptr + 288 + num6 * 80 + 16 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						int num15 = num6;
						int num19 = *(int*)(ptr + 288 + num15 * 80 + 72 + num2);
						int num13 = num19;
						num8 = num28;
						num7 = 0;
						num6 = 3;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 288 + num5 * 80 + 48 + num2);
							num22 = *(int*)(ptr + 288 + num5 * 80 + 16 + num2);
							if (num8 < num14 + num22)
							{
								if (num14 <= num8)
								{
									break;
								}
								num6 = num5 - 1;
							}
							else
							{
								num7 = num5 + 1;
							}
						}
						num15 = num5;
						int num9 = *(int*)(ptr + 288 + num15 * 80 + 72 + num2);
						num19 = num9;
						num22 = num28;
						num14 = 0;
						num5 = 4;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 608 + num6 * 64 + 40 + num2);
							num8 = *(int*)(ptr + 608 + num6 * 64 + 8 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						num15 = num6;
						int num10 = *(int*)(ptr + 608 + num15 * 64 + 56 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[5] != 1)
							{
								int num29 = (int)array[7];
								int num30;
								if (num13 == -1)
								{
									num30 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 32 + num2);
									num8 = 0;
									num7 = 4;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 608 + num6 * 64 + 40 + num2);
										num14 = *(int*)(ptr + 608 + num6 * 64 + 8 + num2);
										if (num11 < num5 + num14)
										{
											if (num5 <= num11)
											{
												break;
											}
											num7 = num6 - 1;
										}
										else
										{
											num8 = num6 + 1;
										}
									}
									num10 = num6;
									num15 = *(int*)(ptr + 608 + num10 * 64 + 56 + num2);
									num30 = num15;
								}
								if (num29 == num30)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 40 + num2);
											continue;
										}
										goto IL_0a05;
									}
									num3 = num28;
									break;
								}
								if ((int)array[7] == num9)
								{
									num3 = num28;
									break;
								}
								array = (object[])array[1];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 40 + num2);
									continue;
								}
								goto IL_0ad0;
							}
							num3 = num28;
							break;
							IL_0a05:
							num10 = *(int*)(ptr + num13 + 64 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 32 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[1] = array;
								array4[2] = num28;
								array4[7] = num10;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num10 + 32 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
							continue;
							IL_0ad0:
							num14 = *(int*)(ptr + num13 + 64 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 32 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[1] = array;
								array4[2] = num28;
								array4[7] = num14;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num14 + 32 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[num3])(ref num3, ref num4, ref num26, ex2, ref val, ref list, ref num27, ref val2, ref obj3, ref text, ref text2, ref flag, ref ex3, ref defaultInterpolatedStringHandler, ref ex4, ref defaultInterpolatedStringHandler2);
						break;
					}
				}
			}
			catch (Exception ex5)
			{
				if (num25 != 1)
				{
					ex = ex5;
					num23 = -1;
					try001a_dispatch = 725;
					continue;
				}
				throw ex5;
			}
		}
	}

	static NativePlayerController()
	{
		GivenNameToSByte();
	}

	private unsafe static void GivenNameToSByte()
	{
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl = new IntPtr[35];
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[0] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&BackgroundGreenTraceLevel);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[1] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&PrivateBinPathProbesetTypeName);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[2] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&ImplementedInterfacesOI);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[3] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&AddressOfMemberAppId);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[4] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&ClientSendMonday);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[5] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&removeContractFailedEmpty);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[6] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&GenericIdentityINVOCATIONFLAGSCONTAINSSTACKPOINTERS);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[7] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&typekindPublicationOnly);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[8] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&getIsAnsiClassNameSpaceExtractor);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[9] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&CallConvFastcallBindToStorage);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[10] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&AddOpcodeDeploymentManifestBytes);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[11] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&BCompilerGlobalScopeAttribute);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[12] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<Player>, ref List<CGUI.PlayerListEntry>, ref int, ref Player, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&FieldDefSoapInteger);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[13] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&TYPEFLAGFAPPOBJECTgetCommandLineParameters);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[14] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&WellKnownGroupgetSystemConfigurationFile);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[15] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&LoaderInformationExchange);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[16] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&RemotingIdentityIDGuidLUNARETOROKUYOU);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[17] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&ToLowerInvariantsetEventHandle);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[18] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&NameSpaceExtractorgetTrademark);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[19] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&getDataMatch);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[20] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&MBTickCount);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[21] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&CompletionNotificationopIncrement);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[22] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&getDayNamesgetStructuralEqualityComparer);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[23] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&GetChildrensetName);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[24] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&MetadataTokenStringValue);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[25] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<LobbyPlayer>, ref List<CGUI.PlayerListEntry>, ref int, ref LobbyPlayer, ref object, ref string, ref string, ref bool, ref Exception, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, void>)(&AtImpliedSafeArraySubType);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[26] = (nint)(delegate*<ref int, ref int, ref int, Player>)(&AddTicksDisallowBindingRedirectsValue);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[27] = (nint)(delegate*<ref int, ref int, ref int, LobbyPlayer>)(&VTBYREFIsReEntrant);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[28] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, bool, IntPtr>)(&getNoneHostCanGenerate);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[29] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, bool, IntPtr>)(&WindowsValueFixup);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[30] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, bool, IntPtr>)(&SizeOfAddField);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[31] = (nint)(delegate*<ref int, ref int, ref int, byte[], bool, int, void>)(&WriterSeqNumOffset);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[32] = (nint)(delegate*<ref int, ref int, ref int, byte[], bool, int, void>)(&setRolegetExists);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[33] = (nint)(delegate*<ref int, ref int, ref int, byte[], bool, int, void>)(&TargetSetScopeRange);
		getIsNetFxLegacySecurityPolicyIsRelativeFileUrl[34] = (nint)(delegate*<ref int, ref int, ref int, byte[], bool, int, void>)(&GenerateIVgetEnd);
	}
}
