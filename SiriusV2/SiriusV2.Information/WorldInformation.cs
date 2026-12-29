using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems.Base;
using Il2CppGameModes.GameplayMode.Levels.Basement.Objectives;
using Il2CppGameModes.GameplayMode.Players.InventoryManager;
using Il2CppGameModes.Shared.Models;
using Il2CppGameModes.Shared.Models.Bones;
using Il2CppSystem.Collections.Generic;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Information;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class WorldInformation
{
	public static List<ActorModelBones> ActorsBones;

	public static List<InventorySlotManager> SlotManagers;

	public static List<InventoryItem> Items;

	public static List<KeyInventoryItem> Keys;

	public static List<RifleInventoryItem> Rifles;

	private static IntPtr[] ReleaseTLibAttrsetIsSecured;

	private static List<ActorModelBone> AddOnLogMessageANSICodePage(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 8;
		P_0 = num;
		List<ActorModelBone> result = default;
		return result;
	}

	public unsafe WorldInformation()
	{
		int num = 17;
		int num2 = 17;
		num2 = 17;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, WorldInformation, void>)ReleaseTLibAttrsetIsSecured[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 17;
	}

	private static List<ActorModelBone> AssertFiltersSecureStringToGlobalAllocAnsi(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_ = P_5.field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_0;
		P_6 = field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_;
		int num = ((P_6 == null) ? 1 : 0) * 2 + 4;
		P_0 = num;
		List<ActorModelBone> result = default;
		return result;
	}

	public unsafe static List<ActorModelBone> GetHeads()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		List<ActorModelBone> result = default;
		int num3 = default;
		List<ActorModelBone> list = default;
		int num4 = default;
		ActorModelBones val = default;
		Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> val2 = default;
		ActorModelBone val3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)ReleaseTLibAttrsetIsSecured[num])(ref num, ref num2, ref num3, ref list, ref num4, ref val, ref val2, ref val3);
		}
		num2 = 1;
		return result;
	}

	private static List<Transform> CMSASSEMBLYDEPLOYMENTFLAGRUNAFTERINSTALLLIBFLAGS(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		ActorModelBones val = ActorsBones[P_4];
		P_5 = val;
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 3 + 11;
		P_0 = num;
		List<Transform> result = default;
		return result;
	}

	private static List<ActorModelBone> QueueDebugViewIEnumSTORECATEGORYINSTANCE(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		List<ActorModelBone> result = P_3;
		P_1 = 0;
		return result;
	}

	private static List<ActorModelBone> FoundDatePatternLongPathFile(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 8;
		P_0 = num2;
		List<ActorModelBone> result = default;
		return result;
	}

	private static List<ActorModelBone> GetDayOfWeekKeyStore(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		P_3.Add(P_7);
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 8;
		P_0 = num2;
		List<ActorModelBone> result = default;
		return result;
	}

	public unsafe static List<Transform> GetHeadsTransforms()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		List<Transform> result = default;
		int num3 = default;
		List<Transform> list = default;
		int num4 = default;
		ActorModelBones val = default;
		Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> val2 = default;
		ActorModelBone val3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)ReleaseTLibAttrsetIsSecured[num])(ref num, ref num2, ref num3, ref list, ref num4, ref val, ref val2, ref val3);
		}
		num2 = 9;
		return result;
	}

	private static List<Transform> getIsCOMObjectAnyOtherOriginScheme(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		List<Transform> result = P_3;
		P_1 = 0;
		return result;
	}

	private static List<Transform> ArgumentOutOfRangeExceptionGetDeploymentComponentManifest(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 16;
		P_0 = num2;
		List<Transform> result = default;
		return result;
	}

	unsafe static WorldInformation()
	{
		SecureStringToGlobalAllocUnicodeMakeString();
		int num = 18;
		int num2 = 18;
		num2 = 18;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ReleaseTLibAttrsetIsSecured[num])(ref num, ref num2, ref num3);
		}
		num2 = 18;
	}

	private static List<Transform> VARFLAGFREQUESTEDITConfigId(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		P_3.Add(((Component)P_7).transform);
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 16;
		P_0 = num2;
		List<Transform> result = default;
		return result;
	}

	private static List<Transform> setPositionDSASignatureDeformatter(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = ((P_4 < ActorsBones.Count) ? 1 : 0) * -6 + 16;
		P_0 = num;
		List<Transform> result = default;
		return result;
	}

	private static List<ActorModelBone> JoinSChannelAuthenticationSid(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		ActorModelBones val = ActorsBones[P_4];
		P_5 = val;
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 3 + 3;
		P_0 = num;
		List<ActorModelBone> result = default;
		return result;
	}

	private static List<Transform> removeUnhandledExceptionAccountControllersSid(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		List<Transform> list = new List<Transform>(ActorsBones.Count);
		P_3 = list;
		int num = 0;
		P_4 = num;
		P_0 = 15;
		List<Transform> result = default;
		return result;
	}

	private static List<Transform> DateTimeFormatFlagsGetComSlotForMethodInfo(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = ((!P_6.TryGetValue((EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique)0, ref P_7)) ? 1 : 0) * 1 + 13;
		P_0 = num;
		List<Transform> result = default;
		return result;
	}

	private static void ResourceManagerMemoryStream(ref int P_0, ref int P_1, ref int P_2)
	{
		ActorsBones = new List<ActorModelBones>();
		SlotManagers = new List<InventorySlotManager>();
		Items = new List<InventoryItem>();
		Keys = new List<KeyInventoryItem>();
		Rifles = new List<RifleInventoryItem>();
		P_1 = 0;
	}

	public unsafe static void PushSlotManagers()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, void>)ReleaseTLibAttrsetIsSecured[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static List<ActorModelBone> AccessiblegetCharUnknownLow(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		int num = ((!P_6.TryGetValue((EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique)0, ref P_7)) ? 1 : 0) * 1 + 5;
		P_0 = num;
		List<ActorModelBone> result = default;
		return result;
	}

	private static void CreateCodeGroupsetEnabled(ref int P_0, ref int P_1, ref int P_2, WorldInformation P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void GetArgumentsFPreDeclId(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 2;
	}

	private static List<Transform> getAsUiEnumerableToBindableIterableAdapter(ref int P_0, ref int P_1, ref int P_2, ref List<Transform> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_ = P_5.field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_0;
		P_6 = field_Private_Dictionary_2_EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique_ActorModelBone_;
		int num = ((P_6 == null) ? 1 : 0) * 2 + 12;
		P_0 = num;
		List<Transform> result = default;
		return result;
	}

	private static List<ActorModelBone> HashElementsSEPAm(ref int P_0, ref int P_1, ref int P_2, ref List<ActorModelBone> P_3, ref int P_4, ref ActorModelBones P_5, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone> P_6, ref ActorModelBone P_7)
	{
		List<ActorModelBone> list = new List<ActorModelBone>(ActorsBones.Count);
		P_3 = list;
		int num = 0;
		P_4 = num;
		P_0 = 7;
		List<ActorModelBone> result = default;
		return result;
	}

	private unsafe static void SecureStringToGlobalAllocUnicodeMakeString()
	{
		ReleaseTLibAttrsetIsSecured = new IntPtr[19];
		ReleaseTLibAttrsetIsSecured[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&GetArgumentsFPreDeclId);
		ReleaseTLibAttrsetIsSecured[1] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&HashElementsSEPAm);
		ReleaseTLibAttrsetIsSecured[2] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&JoinSChannelAuthenticationSid);
		ReleaseTLibAttrsetIsSecured[3] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&AssertFiltersSecureStringToGlobalAllocAnsi);
		ReleaseTLibAttrsetIsSecured[4] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&AccessiblegetCharUnknownLow);
		ReleaseTLibAttrsetIsSecured[5] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&GetDayOfWeekKeyStore);
		ReleaseTLibAttrsetIsSecured[6] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&FoundDatePatternLongPathFile);
		ReleaseTLibAttrsetIsSecured[7] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&AddOnLogMessageANSICodePage);
		ReleaseTLibAttrsetIsSecured[8] = (nint)(delegate*<ref int, ref int, ref int, ref List<ActorModelBone>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<ActorModelBone>>)(&QueueDebugViewIEnumSTORECATEGORYINSTANCE);
		ReleaseTLibAttrsetIsSecured[9] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&removeUnhandledExceptionAccountControllersSid);
		ReleaseTLibAttrsetIsSecured[10] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&CMSASSEMBLYDEPLOYMENTFLAGRUNAFTERINSTALLLIBFLAGS);
		ReleaseTLibAttrsetIsSecured[11] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&getAsUiEnumerableToBindableIterableAdapter);
		ReleaseTLibAttrsetIsSecured[12] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&DateTimeFormatFlagsGetComSlotForMethodInfo);
		ReleaseTLibAttrsetIsSecured[13] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&VARFLAGFREQUESTEDITConfigId);
		ReleaseTLibAttrsetIsSecured[14] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&ArgumentOutOfRangeExceptionGetDeploymentComponentManifest);
		ReleaseTLibAttrsetIsSecured[15] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&setPositionDSASignatureDeformatter);
		ReleaseTLibAttrsetIsSecured[16] = (nint)(delegate*<ref int, ref int, ref int, ref List<Transform>, ref int, ref ActorModelBones, ref Dictionary<EnumPublicSealedvaHEHAHEFEHACEHEFELIUnique, ActorModelBone>, ref ActorModelBone, List<Transform>>)(&getIsCOMObjectAnyOtherOriginScheme);
		ReleaseTLibAttrsetIsSecured[17] = (nint)(delegate*<ref int, ref int, ref int, WorldInformation, void>)(&CreateCodeGroupsetEnabled);
		ReleaseTLibAttrsetIsSecured[18] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ResourceManagerMemoryStream);
	}
}
