using System;
using SiriusV2.Functions.Lobby;
using SiriusV2.Functions.Menu.Unlocker;
using SiriusV2.Imports;
using SiriusV2.Information;
using SiriusV2.Spawner;
using SiriusV2.Utils;
using SiriusV2.Utils.Other;
using UnityEngine;

namespace SiriusV2.Functions;

public class InAny
{
	public static bool IsSkinsAlreadyUnlocked;

	public static bool IsEmotionsAlreadyUnlocked;

	private static IntPtr[] PUBLICKEYReferenceToTextBuffer;

	private static void OIFailContinueFilter(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		AntiPasswords.DisableAntiPasswords();
		int num = ((!CGUI.IsUnlockerEnabled()) ? 1 : 0) * 11 + 12;
		P_0 = num;
	}

	private static void getLinuxReleaseVarDesc(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsUnlockSkinsEnabled()) ? 1 : 0) * 1 + 13;
		P_0 = num;
	}

	public unsafe static void OnLateUpdate()
	{
		int num = 24;
		int num2 = 24;
		num2 = 24;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)PUBLICKEYReferenceToTextBuffer[num])(ref num, ref num2, ref num3);
		}
		num2 = 24;
	}

	private static void ISoapXsdSerializationInfo(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		UnlockTrophies.Unlock();
		int num = ((!CGUI.IsCrossEmotionsEnabled()) ? 1 : 0) * 1 + 21;
		P_0 = num;
	}

	private static void NewIDInProcessServer(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsUnlockTrophiesEnabled()) ? 1 : 0) * 1 + 19;
		P_0 = num;
	}

	private static void AllowHexPrefixAreAccessRulesCanonical(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsUnlockEmotionsEnabled()) ? 1 : 0) * 1 + 16;
		P_0 = num;
	}

	private static void IMuiResourceIdLookupMapEntrygetMonthNames(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		CrossEmotions.Unlock();
		P_1 = 0;
	}

	private static void PrivilegeDomainMask(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 2;
	}

	public unsafe static void OnUpdate()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		KeyCode val = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref KeyCode, void>)PUBLICKEYReferenceToTextBuffer[num])(ref num, ref num2, ref num3, ref val);
		}
		num2 = 1;
	}

	private static void getActivationTypeDateMapping(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsUnlockerEnabled()) ? 1 : 0) * 11 + 12;
		P_0 = num;
	}

	private static void getDaysReplicator(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		CrossEmotions.Lock();
		P_1 = 0;
	}

	private static void ArgRegSubKeyAbsentGetFunctionPointerForDelegate(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		UnlockSkins.Lock();
		int num = ((!CGUI.IsUnlockEmotionsEnabled()) ? 1 : 0) * 1 + 16;
		P_0 = num;
	}

	private static void AddOvfsetSecurityZone(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		AntiPasswords.EnableAntiPasswords();
		P_0 = 11;
	}

	private static void CoshResourceLocator(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		AntiKick.EnableAntiKick();
		P_0 = 8;
	}

	private static void InternalEncodingDataItemsetPadding(ref int P_0, ref int P_1, ref int P_2, InAny P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void SerializationFieldInfogetRegisteredHandlers(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		UnlockEmotions.Unlock();
		P_0 = 18;
	}

	private static void OnlyReferenceRegisteredGetResourceString(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		UnlockEmotions.Lock();
		int num = ((!CGUI.IsUnlockTrophiesEnabled()) ? 1 : 0) * 1 + 19;
		P_0 = num;
	}

	private static void CpblkCModReqd(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		CGUI.SetClickGUIEnabled(!CGUI.IsClickGUIEnabled());
		int num = ((!CGUI.IsAntiKickEnabled()) ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	public unsafe static void OnGUI()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, void>)PUBLICKEYReferenceToTextBuffer[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void LdelemIMCMkeys(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		UnlockSkins.Unlock();
		P_0 = 15;
	}

	private static void EventCacheKeyEqualityComparerInternalMessageWrapper(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		P_1 = 0;
	}

	private static void getRootDirectoryCreateSignature(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsAntiPasswordsEnabled()) ? 1 : 0) * 1 + 9;
		P_0 = num;
	}

	private static void FullTrustZoneInternetCommonPrograms(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		CGUI.PrepareAndSend(((object)Mod.CurrentMode/*cast due to constrained. prefix*/).ToString(), PlayerUtils.GetSelfPlayerNickname(), PlayerUtils.GetSelfPlayerPlayFabID(), LobbyInformation.LobbyPass, LobbyInformation.LobbyName, PlayerUtils.GetSelfPlayerPosition());
		SpawnerPreview.Tick();
		KeyCode val = UnmanagedUtils.ConvertImGuiKeyToKeyCode(CGUI.GetClickGUIKeybind());
		P_3 = val;
		int num = ((!Input.GetKeyDown(P_3)) ? 1 : 0) * 3 + 2;
		P_0 = num;
	}

	private static void FileFlagssetAppDomainManagerAssembly(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsAntiKickEnabled()) ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	private static void getLocalFullTrustZoneTrusted(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		P_1 = 0;
	}

	private static void DisposeResolveEvent(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((int)P_3 != 0) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	private static void FXAssemblyPrevStack(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		int num = ((!CGUI.IsCrossEmotionsEnabled()) ? 1 : 0) * 1 + 21;
		P_0 = num;
	}

	private static void setIsBackgroundcapacity(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3)
	{
		AntiKick.DisableAntiKick();
		int num = ((!CGUI.IsAntiPasswordsEnabled()) ? 1 : 0) * 1 + 9;
		P_0 = num;
	}

	public unsafe InAny()
	{
		int num = 25;
		int num2 = 25;
		num2 = 25;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, InAny, void>)PUBLICKEYReferenceToTextBuffer[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 25;
	}

	private static void AttributeUsageAttributegetDayNames(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	static InAny()
	{
		GreengetRemoveMethod();
	}

	private unsafe static void GreengetRemoveMethod()
	{
		PUBLICKEYReferenceToTextBuffer = new IntPtr[26];
		PUBLICKEYReferenceToTextBuffer[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&PrivilegeDomainMask);
		PUBLICKEYReferenceToTextBuffer[1] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&FullTrustZoneInternetCommonPrograms);
		PUBLICKEYReferenceToTextBuffer[2] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&DisposeResolveEvent);
		PUBLICKEYReferenceToTextBuffer[3] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&getLocalFullTrustZoneTrusted);
		PUBLICKEYReferenceToTextBuffer[4] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&CpblkCModReqd);
		PUBLICKEYReferenceToTextBuffer[5] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&FileFlagssetAppDomainManagerAssembly);
		PUBLICKEYReferenceToTextBuffer[6] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&CoshResourceLocator);
		PUBLICKEYReferenceToTextBuffer[7] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&setIsBackgroundcapacity);
		PUBLICKEYReferenceToTextBuffer[8] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&getRootDirectoryCreateSignature);
		PUBLICKEYReferenceToTextBuffer[9] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&AddOvfsetSecurityZone);
		PUBLICKEYReferenceToTextBuffer[10] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&OIFailContinueFilter);
		PUBLICKEYReferenceToTextBuffer[11] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&getActivationTypeDateMapping);
		PUBLICKEYReferenceToTextBuffer[12] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&getLinuxReleaseVarDesc);
		PUBLICKEYReferenceToTextBuffer[13] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&LdelemIMCMkeys);
		PUBLICKEYReferenceToTextBuffer[14] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&ArgRegSubKeyAbsentGetFunctionPointerForDelegate);
		PUBLICKEYReferenceToTextBuffer[15] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&AllowHexPrefixAreAccessRulesCanonical);
		PUBLICKEYReferenceToTextBuffer[16] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&SerializationFieldInfogetRegisteredHandlers);
		PUBLICKEYReferenceToTextBuffer[17] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&OnlyReferenceRegisteredGetResourceString);
		PUBLICKEYReferenceToTextBuffer[18] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&NewIDInProcessServer);
		PUBLICKEYReferenceToTextBuffer[19] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&ISoapXsdSerializationInfo);
		PUBLICKEYReferenceToTextBuffer[20] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&FXAssemblyPrevStack);
		PUBLICKEYReferenceToTextBuffer[21] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&IMuiResourceIdLookupMapEntrygetMonthNames);
		PUBLICKEYReferenceToTextBuffer[22] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&getDaysReplicator);
		PUBLICKEYReferenceToTextBuffer[23] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, void>)(&EventCacheKeyEqualityComparerInternalMessageWrapper);
		PUBLICKEYReferenceToTextBuffer[24] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AttributeUsageAttributegetDayNames);
		PUBLICKEYReferenceToTextBuffer[25] = (nint)(delegate*<ref int, ref int, ref int, InAny, void>)(&InternalEncodingDataItemsetPadding);
	}
}
