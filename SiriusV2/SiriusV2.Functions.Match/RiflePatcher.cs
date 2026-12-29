using System;
using SiriusV2.Events;
using SiriusV2.Events.Impl.Game.Items.Rifle;
using SiriusV2.Imports;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Functions.Match;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class RiflePatcher
{
	public static bool IsEnabled;

	private static IntPtr[] setPermitOnlySetInstanceSystemConfigurationFile;

	private static void ConsoleApplicationgetRoleClaimType(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3)
	{
		int num = ((!CGUI.IsRifleInfinityAmmoEnabled()) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static void QueueDebugViewgetOriginalIssuer(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		P_1 = 0;
	}

	private static void getXCertificategetCopyright(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3)
	{
		P_3.Rifle.Method_Protected_set_Void_Int32_PDM_0(99999999);
		P_3.Rifle.maxBullets = 99999999;
		P_1 = 0;
	}

	private static void getCurrentDirectoryGetItem(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!IsEnabled) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private unsafe static void MemberAccessMaskAppDomainTimerSafeHandle(RifleShootEvent e)
	{
		int num = 13;
		int num2 = 13;
		num2 = 13;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3);
		}
		num2 = 13;
	}

	private static void AddStringAddConnectAccess(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (IsEnabled ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	private static void MLangDecoderMEMBERIDNIL(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void NonBlockingRsaSign(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3)
	{
		P_1 = 0;
	}

	public unsafe static void DisableRiflePatcher()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	private static void MLSATRANSLATEDNAME(ref int P_0, ref int P_1, ref int P_2)
	{
		CGUI.IsSilentAimEnabled();
		P_1 = 0;
	}

	private static void XNameTypeConstructorName(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Subscribe<RiflePickUpEvent>(setMonitoringIsEnabledAllowExponent);
		EventManager.Subscribe<RifleSetCooldownEvent>(CompleteOnInvokePromiseWindowObject);
		EventManager.Subscribe<RifleShootEvent>(MemberAccessMaskAppDomainTimerSafeHandle);
		IsEnabled = true;
		P_1 = 4;
	}

	private static void getLargestWindowWidthFUNCKIND(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 4;
	}

	public unsafe static void EnableRiflePatcher()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 4)
		{
			((delegate*<ref int, ref int, ref int, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void DBCSDecodermtime(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		int num = ((!CGUI.IsRifleNoCooldownEnabled()) ? 1 : 0) * 1 + 11;
		P_0 = num;
	}

	private unsafe static void setMonitoringIsEnabledAllowExponent(RiflePickUpEvent e)
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3, e);
		}
		num2 = 6;
	}

	private static void AllowTrailingSignIThreadPoolWorkItem(ref int P_0, ref int P_1, ref int P_2)
	{
		EventManager.Unsubscribe<RiflePickUpEvent>(setMonitoringIsEnabledAllowExponent);
		EventManager.Unsubscribe<RifleSetCooldownEvent>(CompleteOnInvokePromiseWindowObject);
		EventManager.Unsubscribe<RifleShootEvent>(MemberAccessMaskAppDomainTimerSafeHandle);
		IsEnabled = false;
		P_1 = 0;
	}

	public unsafe RiflePatcher()
	{
		int num = 14;
		int num2 = 14;
		num2 = 14;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RiflePatcher, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 14;
	}

	private unsafe static void CompleteOnInvokePromiseWindowObject(RifleSetCooldownEvent e)
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)setPermitOnlySetInstanceSystemConfigurationFile[num])(ref num, ref num2, ref num3, e);
		}
		num2 = 9;
	}

	private static void BlockObjRefSurrogate(ref int P_0, ref int P_1, ref int P_2, RiflePatcher P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void HashElementTransformMetadataSizeGetEqualityComparerForSerialization(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		P_3.Cooldown = 0f;
		P_3.Cancel();
		P_1 = 0;
	}

	private static void CryptAcquireContextFlagsDXYN(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		int num = ((!P_3.IsPre) ? 1 : 0) * 2 + 10;
		P_0 = num;
	}

	static RiflePatcher()
	{
		StringWriterPrinter();
	}

	private unsafe static void StringWriterPrinter()
	{
		setPermitOnlySetInstanceSystemConfigurationFile = new IntPtr[15];
		setPermitOnlySetInstanceSystemConfigurationFile[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getCurrentDirectoryGetItem);
		setPermitOnlySetInstanceSystemConfigurationFile[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getLargestWindowWidthFUNCKIND);
		setPermitOnlySetInstanceSystemConfigurationFile[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&XNameTypeConstructorName);
		setPermitOnlySetInstanceSystemConfigurationFile[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AddStringAddConnectAccess);
		setPermitOnlySetInstanceSystemConfigurationFile[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&MLangDecoderMEMBERIDNIL);
		setPermitOnlySetInstanceSystemConfigurationFile[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AllowTrailingSignIThreadPoolWorkItem);
		setPermitOnlySetInstanceSystemConfigurationFile[6] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)(&ConsoleApplicationgetRoleClaimType);
		setPermitOnlySetInstanceSystemConfigurationFile[7] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)(&getXCertificategetCopyright);
		setPermitOnlySetInstanceSystemConfigurationFile[8] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)(&NonBlockingRsaSign);
		setPermitOnlySetInstanceSystemConfigurationFile[9] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)(&CryptAcquireContextFlagsDXYN);
		setPermitOnlySetInstanceSystemConfigurationFile[10] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)(&DBCSDecodermtime);
		setPermitOnlySetInstanceSystemConfigurationFile[11] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)(&HashElementTransformMetadataSizeGetEqualityComparerForSerialization);
		setPermitOnlySetInstanceSystemConfigurationFile[12] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)(&QueueDebugViewgetOriginalIssuer);
		setPermitOnlySetInstanceSystemConfigurationFile[13] = (nint)(delegate*<ref int, ref int, ref int, void>)(&MLSATRANSLATEDNAME);
		setPermitOnlySetInstanceSystemConfigurationFile[14] = (nint)(delegate*<ref int, ref int, ref int, RiflePatcher, void>)(&BlockObjRefSurrogate);
	}
}
