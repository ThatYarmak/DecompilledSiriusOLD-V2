using System;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.GlobalQuests.LeversQuest;
using Il2CppGameModes.GameplayMode.GlobalQuests.ManQuest;
using Il2CppGameModes.GameplayMode.Interactables.SceneObjects.EasterSnow;
using Il2CppGameModes.GameplayMode.Interactables.SceneObjects.Rocket;
using Il2CppGameModes.GameplayMode.LucyEasterEgg;
using Il2CppHoloNetwork;
using SiriusV2.Deobfuscator.Extensions.Network;
using SiriusV2.Imports;
using UnityEngine;

namespace SiriusV2.Functions.Match;

public class ForceEvent
{
	private static IntPtr[] SharedIntShadowCopyDirectories;

	private static void lpfuncdescLoadDriver(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 11;
	}

	private static void CMSHASHDIGESTMETHODgetMaxCharCount(ref int P_0, ref int P_1, ref int P_2)
	{
		((HoloNetBehavior)Object.FindObjectOfType<RocketLaunchButton>()).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)Object2PublicTVo1.Method_Public_Static_T_0<Object3PublicVo89>());
		int num = ((!CGUI.IsLucyPressed()) ? 1 : 0) * 1 + 9;
		P_0 = num;
	}

	private static void BltUnSMinor(ref int P_0, ref int P_1, ref int P_2)
	{
		Object.FindObjectOfType<EasterSnowStartHelper>().Method_Private_Void_Object2PublicObVoObObObObObObObOb5_PDM_0(Object2PublicObVoObObObObObObObOb5.Method_Public_Static_Object2PublicObVoObObObObObObObOb5_PDM_0());
		int num = ((!CGUI.IsManInHatPressed()) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	public unsafe static void OnUpdate()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 11)
		{
			((delegate*<ref int, ref int, ref int, void>)SharedIntShadowCopyDirectories[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void FromStringSetImplementationFlags(ref int P_0, ref int P_1, ref int P_2)
	{
		Object.FindObjectOfType<ManInHatController>().Method_Protected_Void_Object3PublicVo154_PDM_0(Object2PublicTVo1.Method_Public_Static_T_0<Object3PublicVo154>());
		int num = ((!CGUI.IsMayakPressed()) ? 1 : 0) * 1 + 5;
		P_0 = num;
	}

	public unsafe ForceEvent()
	{
		int num = 11;
		int num2 = 11;
		num2 = 11;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ForceEvent, void>)SharedIntShadowCopyDirectories[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 11;
	}

	private static void getCoClassMayFail(ref int P_0, ref int P_1, ref int P_2)
	{
		((HoloNetBehavior)Object.FindObjectOfType<LucyCutsceneController>()).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)Object2PublicTVo1.Method_Public_Static_T_0<Object3PublicVo42>());
		P_1 = 11;
	}

	private static void NotHandledContractRuntimeIgnoredAttribute(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsLucyPressed()) ? 1 : 0) * 1 + 9;
		P_0 = num;
	}

	private static void VectorViewToReadOnlyCollectionAdapterThisCall(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsMayakPressed()) ? 1 : 0) * 1 + 5;
		P_0 = num;
	}

	private static void MetadataSectionCompatibleFrameworksDataNativeCppClassAttribute(ref int P_0, ref int P_1, ref int P_2)
	{
		((HoloNetBehavior)Object.FindObjectOfType<LeversQuestCounter>()).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)Object2PublicTVo1.Method_Public_Static_T_0<Object3PublicVo156>());
		int num = ((!CGUI.IsRocketPressed()) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static void parallelOptionsReparsePoint(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsRocketPressed()) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static void NativeVersionInfosetBindingRedirects(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsEasterSnowPressed()) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void setDelegateDisconnectedObject(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsManInHatPressed()) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	private static void getOptionsGetDateTimeFormats(ref int P_0, ref int P_1, ref int P_2, ForceEvent P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	static ForceEvent()
	{
		IsGenericTypeCCMACPASCAL();
	}

	private unsafe static void IsGenericTypeCCMACPASCAL()
	{
		SharedIntShadowCopyDirectories = new IntPtr[12];
		SharedIntShadowCopyDirectories[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&NativeVersionInfosetBindingRedirects);
		SharedIntShadowCopyDirectories[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&BltUnSMinor);
		SharedIntShadowCopyDirectories[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&setDelegateDisconnectedObject);
		SharedIntShadowCopyDirectories[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&FromStringSetImplementationFlags);
		SharedIntShadowCopyDirectories[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&VectorViewToReadOnlyCollectionAdapterThisCall);
		SharedIntShadowCopyDirectories[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&MetadataSectionCompatibleFrameworksDataNativeCppClassAttribute);
		SharedIntShadowCopyDirectories[6] = (nint)(delegate*<ref int, ref int, ref int, void>)(&parallelOptionsReparsePoint);
		SharedIntShadowCopyDirectories[7] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CMSHASHDIGESTMETHODgetMaxCharCount);
		SharedIntShadowCopyDirectories[8] = (nint)(delegate*<ref int, ref int, ref int, void>)(&NotHandledContractRuntimeIgnoredAttribute);
		SharedIntShadowCopyDirectories[9] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getCoClassMayFail);
		SharedIntShadowCopyDirectories[10] = (nint)(delegate*<ref int, ref int, ref int, void>)(&lpfuncdescLoadDriver);
		SharedIntShadowCopyDirectories[11] = (nint)(delegate*<ref int, ref int, ref int, ForceEvent, void>)(&getOptionsGetDateTimeFormats);
	}
}
