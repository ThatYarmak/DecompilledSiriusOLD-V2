using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppGameModes.Shared.Models.Customization;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Imports;
using SiriusV2.Information;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Spawner;
using SiriusV2.Utils.Other;
using UnityEngine;

namespace SiriusV2.Controllers.Impl;

public class InitializeController : Controller
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void MetadataSectionManifestHashSizeDecoderUTFFallbackBuffer(int index);

	[GetPrimeHSTRINGHEADER(1)]
	private static MetadataSectionManifestHashSizeDecoderUTFFallbackBuffer MulticastNotSupportedExceptionGetRefTypeOfImplType;

	private static IntPtr[] RemoveMethodCustomAttributeFormatException;

	private static void RegisterProviderCMSSECTIONIDCOMREDIRECTIONSECTION(ref int P_0, ref int P_1, ref int P_2, InitializeController P_3)
	{
		P_1 = 4;
	}

	public unsafe override void Initialize()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 4)
		{
			((delegate*<ref int, ref int, ref int, InitializeController, void>)RemoveMethodCustomAttributeFormatException[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void setDynamicBaseIFormattable(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		CustomizationItemInfo val = P_5[P_6];
		P_7 = val;
		PlayerInformation.Skins[P_6] = new Tuple<CustomizationItemInfo, bool>(P_7, P_7.isDefaultValue);
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < PlayerInformation.Skins.Length) ? 1 : 0) * -2 + 18;
		P_0 = num2;
	}

	private static void EventRegistrationTokensetHex(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		EventManager.Unsubscribe<SwitchGameModeEvent>(P_14.getDirectoryNamegetCer);
		P_1 = 0;
	}

	private static void CreateSHAsetProduceLegacyHmacValues(ref int P_0, ref int P_1, ref int P_2, InitializeController P_3)
	{
		int num = ((!P_3.Initialized) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void ContractgetIsInitialized(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((PlayerInformation.Perks != null) ? 1 : 0) * 3 + 23;
		P_0 = num;
	}

	private static void SerObjectInfoInitSecureString(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		CustomizationEmotionsInfo val = P_8[P_9];
		P_10 = val;
		PlayerInformation.Emotions[P_9] = new Tuple<CustomizationEmotionsInfo, bool>(P_10, P_10.isDefaultValue);
		int num = P_9 + 1;
		P_9 = num;
		int num2 = ((P_9 < PlayerInformation.Emotions.Length) ? 1 : 0) * -2 + 22;
		P_0 = num2;
	}

	private static void getDateStartHelpLink(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((P_15 != null) ? 1 : 0) * 1 + 8;
		P_0 = num;
	}

	private unsafe static void ARMlptcomp(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		MulticastNotSupportedExceptionGetRefTypeOfImplType = WorldUtils.QueueSpawnItem;
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(MulticastNotSupportedExceptionGetRefTypeOfImplType);
		P_3 = functionPointerForDelegate;
		CGUI.SetupSpawnItemPointer(P_3);
		GC.KeepAlive(MulticastNotSupportedExceptionGetRefTypeOfImplType);
		Instance logger = Melon<Mod>.Logger;
		P_4 = new DefaultInterpolatedStringHandler(62, 1);
		object obj;
		object value = (obj = new char[61]);
		P_5 = obj;
		((short[])P_5)[0] = 91;
		((short[])P_5)[1] = 73;
		((short[])P_5)[2] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[2] ^ 0x82);
		((short[])P_5)[3] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[3] ^ 0x83);
		((short[])P_5)[4] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[4] ^ 0xB0);
		((short[])P_5)[5] = 105;
		((short[])P_5)[6] = 97;
		((short[])P_5)[7] = 108;
		((short[])P_5)[8] = 105;
		((short[])P_5)[9] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[9] ^ 0x5B);
		((short[])P_5)[10] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[10] ^ 0x77);
		((short[])P_5)[11] = 67;
		((short[])P_5)[12] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[12] ^ 0xF1);
		((short[])P_5)[13] = 110;
		((short[])P_5)[14] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[14] ^ 5);
		((short[])P_5)[15] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[15] ^ 0xA1);
		((short[])P_5)[16] = 111;
		((short[])P_5)[17] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[17] ^ 0x1B);
		((short[])P_5)[18] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[18] ^ 0x61);
		((short[])P_5)[19] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[19] ^ 0x2D);
		((short[])P_5)[20] = 114;
		((short[])P_5)[21] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[21] ^ 0x3D);
		((short[])P_5)[22] = 32;
		((short[])P_5)[23] = 73;
		((short[])P_5)[24] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[24] ^ 0x69);
		((short[])P_5)[25] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[25] ^ 0x70);
		((short[])P_5)[26] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[26] ^ 0x43);
		((short[])P_5)[27] = 32;
		((short[])P_5)[28] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[28] ^ 0xB0);
		((short[])P_5)[29] = 112;
		((short[])P_5)[30] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[30] ^ 0x30);
		((short[])P_5)[31] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[31] ^ 0xC6);
		((short[])P_5)[32] = 110;
		((short[])P_5)[33] = 101;
		((short[])P_5)[34] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[34] ^ 0xF2);
		((short[])P_5)[35] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[35] ^ 0x1D);
		((short[])P_5)[36] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[36] ^ 0x2F);
		((short[])P_5)[37] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[37] ^ 0x59);
		((short[])P_5)[38] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[38] ^ 0xD0);
		((short[])P_5)[39] = 108;
		((short[])P_5)[40] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[40] ^ 0x91);
		((short[])P_5)[41] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[41] ^ 0xB5);
		((short[])P_5)[42] = 99;
		((short[])P_5)[43] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[43] ^ 0xCB);
		((short[])P_5)[44] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[44] ^ 0xFE);
		((short[])P_5)[45] = 114;
		((short[])P_5)[46] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[46] ^ 0xE2);
		((short[])P_5)[47] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[47] ^ 0x35);
		((short[])P_5)[48] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[48] ^ 0x3B);
		((short[])P_5)[49] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[49] ^ 0x25);
		((short[])P_5)[50] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[50] ^ 0x38);
		((short[])P_5)[51] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[51] ^ 0xDA);
		((short[])P_5)[52] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[52] ^ 0);
		((short[])P_5)[53] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[53] ^ 0x15);
		((short[])P_5)[54] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[54] ^ 0x62);
		((short[])P_5)[55] = 32;
		((short[])P_5)[56] = 97;
		((short[])P_5)[57] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[57] ^ 0x17);
		((short[])P_5)[58] = (short)(((byte*)Unsafe.AsPointer(ref StoreDeploymentMetadataEnumerationLdlocaS.EraTokenExecuteAssembly))[58] ^ 0x32);
		((short[])P_5)[59] = 48;
		((short[])P_5)[60] = 120;
		P_4.AppendLiteral(new string((char[]?)value));
		long value2 = P_3.ToInt64();
		object value3 = (obj = new char[1]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref valueThreadPoolWaitOrTimerCallback.GetMethodsetLastWriteTimeUtc))[0] ^ 0xE8);
		P_4.AppendFormatted(value2, new string((char[]?)value3));
		object value4 = (obj = new char[1]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref OtherNeutralsEventWrittenEventArgs.CUSTOMThisOrganizationSid))[0] ^ 0x44);
		P_4.AppendLiteral(new string((char[]?)value4));
		logger.Msg(P_4.ToStringAndClear());
		P_1 = 0;
	}

	private static void getPrincipalTemplates(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		Il2CppArrayBase<CustomizationEmotionsInfo> val = Object.FindObjectsOfType<CustomizationEmotionsInfo>();
		P_8 = val;
		PlayerInformation.Emotions = new Tuple<CustomizationEmotionsInfo, bool>[P_8.Count];
		int num = 0;
		P_9 = num;
		P_0 = 21;
	}

	private static void PercentGroupSizesAssemblyKeyNameAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0052: Expected Obj, but got Unknown
		CustomizationPerkInfo val = P_11[P_12];
		P_13 = val;
		PlayerInformation.Perks[P_12] = new Tuple<CustomizationPerkInfo, bool>(P_13, Object.op_Implicit((Object)(object)P_13));
		int num = P_12 + 1;
		P_12 = num;
		int num2 = ((P_12 < PlayerInformation.Perks.Length) ? 1 : 0) * -2 + 26;
		P_0 = num2;
	}

	[getAccessEntriesRestore(1)]
	private unsafe void getDirectoryNamegetCer(SwitchGameModeEvent e)
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		object obj = default;
		GameObject val = default;
		Il2CppArrayBase<CustomizationItemInfo> val2 = default;
		int num4 = default;
		CustomizationItemInfo val3 = default;
		Il2CppArrayBase<CustomizationEmotionsInfo> val4 = default;
		int num5 = default;
		CustomizationEmotionsInfo val5 = default;
		Il2CppArrayBase<CustomizationPerkInfo> val6 = default;
		int num6 = default;
		CustomizationPerkInfo val7 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)RemoveMethodCustomAttributeFormatException[num])(ref num, ref num2, ref num3, ref obj, ref val, ref val2, ref num4, ref val3, ref val4, ref num5, ref val5, ref val6, ref num6, ref val7, this, e);
		}
		num2 = 6;
	}

	private unsafe static void UseNewMaxArraySizeTargetedPatchBand(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected Obj, but got Unknown
		object obj;
		object value = (obj = new char[28]);
		P_3 = obj;
		((short[])P_3)[0] = 65;
		((short[])P_3)[1] = 110;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[2] ^ 0x90);
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[4] ^ 0x85);
		((short[])P_3)[5] = 67;
		((short[])P_3)[6] = 104;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[7] ^ 0x38);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[8] ^ 0xA);
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[10] ^ 0xFF);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[11] ^ 0xC8);
		((short[])P_3)[12] = 111;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[13] ^ 0x4C);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[14] ^ 0xC1);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[15] ^ 0xC6);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[16] ^ 0x3E);
		((short[])P_3)[17] = 116;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[18] ^ 0x32);
		((short[])P_3)[19] = 68;
		((short[])P_3)[20] = 101;
		((short[])P_3)[21] = 116;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[22] ^ 0xC5);
		((short[])P_3)[23] = 99;
		((short[])P_3)[24] = 116;
		((short[])P_3)[25] = 111;
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[26] ^ 0xC9);
		((short[])P_3)[27] = (short)(((byte*)Unsafe.AsPointer(ref AnsiEventSource.ChannelAsyncCausalityOperation))[27] ^ 0xCF);
		GameObject val = GameObject.Find(new string((char[]?)value));
		P_4 = val;
		int num = ((!((Object)(object)P_4 != (Object)null)) ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	public unsafe InitializeController()
	{
		int num = 27;
		int num2 = 27;
		num2 = 27;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, InitializeController, void>)RemoveMethodCustomAttributeFormatException[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 27;
	}

	private static void SerializedArgDeploymentMetadataMaximumAge(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((P_12 < PlayerInformation.Perks.Length) ? 1 : 0) * -2 + 26;
		P_0 = num;
	}

	private static void TokenMandatoryPolicySend(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		P_1 = 0;
	}

	private static void CompatibleFrameworksMetadataEntryFieldIdLessThan(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		Il2CppArrayBase<CustomizationPerkInfo> val = Object.FindObjectsOfType<CustomizationPerkInfo>();
		P_11 = val;
		PlayerInformation.Perks = new Tuple<CustomizationPerkInfo, bool>[P_11.Count];
		int num = 0;
		P_12 = num;
		P_0 = 25;
	}

	private static void RaiseMethodgetParameters(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_15.CurrentGameMode == 3) ? 1 : 0) * 1 + 10;
		P_0 = num;
	}

	private unsafe static void getEndgetCount()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		IntPtr intPtr = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref IntPtr, ref DefaultInterpolatedStringHandler, ref object, void>)RemoveMethodCustomAttributeFormatException[num])(ref num, ref num2, ref num3, ref intPtr, ref defaultInterpolatedStringHandler, ref obj);
		}
		num2 = 3;
	}

	private static void ReturnConsoleSpecialKey(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((P_6 < PlayerInformation.Skins.Length) ? 1 : 0) * -2 + 18;
		P_0 = num;
	}

	private static void setNoPromptSafeLsaReturnBufferHandle(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		P_1 = 0;
	}

	private static void DetermineApplicationTrustDigitSubstitution(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((P_9 < PlayerInformation.Emotions.Length) ? 1 : 0) * -2 + 22;
		P_0 = num;
	}

	private static void CharSetUnicodeAuthenticationMethod(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		int num = ((MulticastNotSupportedExceptionGetRefTypeOfImplType == null) ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	private static void IContextPropertySetDynamicBase(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((!P_14.Initialized) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static void PiPadLeft(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		SpawnerManager.Initialize();
		SpawnerPreview.Initialize();
		getEndgetCount();
		int num = ((PlayerInformation.Skins != null) ? 1 : 0) * 3 + 15;
		P_0 = num;
	}

	private static void IsNestedFamilyDefineDocument(ref int P_0, ref int P_1, ref int P_2, ref IntPtr P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		P_1 = 0;
	}

	private static void CommandLineEventManifestOptions(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		Il2CppArrayBase<CustomizationItemInfo> val = Object.FindObjectsOfType<CustomizationItemInfo>();
		P_5 = val;
		PlayerInformation.Skins = new Tuple<CustomizationItemInfo, bool>[P_5.Count];
		int num = 0;
		P_6 = num;
		P_0 = 17;
	}

	private unsafe static void CMSSECTIONIDCOMREDIRECTIONSECTIONPARAMFLAGFOPT(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[32]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[0] ^ 0x44);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[1] ^ 0xE5);
		((short[])P_3)[2] = 105;
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = 100;
		((short[])P_3)[6] = 32;
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 32;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[10] ^ 0x9B);
		((short[])P_3)[11] = 105;
		((short[])P_3)[12] = 110;
		((short[])P_3)[13] = 100;
		((short[])P_3)[14] = 32;
		((short[])P_3)[15] = 65;
		((short[])P_3)[16] = 110;
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[17] ^ 0xF6);
		((short[])P_3)[18] = 105;
		((short[])P_3)[19] = 67;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[20] ^ 0xC0);
		((short[])P_3)[21] = 101;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[22] ^ 0x59);
		((short[])P_3)[23] = 116;
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[24] ^ 0x4D);
		((short[])P_3)[25] = 111;
		((short[])P_3)[26] = 111;
		((short[])P_3)[27] = 108;
		((short[])P_3)[28] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[28] ^ 0xE);
		((short[])P_3)[29] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[29] ^ 0xC2);
		((short[])P_3)[30] = 116;
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref getDeformatterAlgorithmInterop.LogRemotingStageLeftAltPressed))[31] ^ 0x5F);
		logger.Warning(new string((char[]?)value));
		SpawnerManager.Initialize();
		SpawnerPreview.Initialize();
		getEndgetCount();
		int num = ((PlayerInformation.Skins != null) ? 1 : 0) * 3 + 15;
		P_0 = num;
	}

	private static void DarkRedgetCategoryMembershipSection(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		int num = ((PlayerInformation.Emotions != null) ? 1 : 0) * 3 + 19;
		P_0 = num;
	}

	private static void ASSEMBLYFLAGSINITIALIZEDOnStart(ref int P_0, ref int P_1, ref int P_2, InitializeController P_3)
	{
		EventManager.Subscribe<SwitchGameModeEvent>(P_3.getDirectoryNamegetCer);
		getEndgetCount();
		P_3.Initialized = true;
		P_1 = 4;
	}

	private unsafe static void IsNegativeInfinitygetHasProperties(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref GameObject P_4, ref Il2CppArrayBase<CustomizationItemInfo> P_5, ref int P_6, ref CustomizationItemInfo P_7, ref Il2CppArrayBase<CustomizationEmotionsInfo> P_8, ref int P_9, ref CustomizationEmotionsInfo P_10, ref Il2CppArrayBase<CustomizationPerkInfo> P_11, ref int P_12, ref CustomizationPerkInfo P_13, InitializeController P_14, SwitchGameModeEvent P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		Object.Destroy((Object)(object)P_4);
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[27]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[0] ^ 0xD3);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[1] ^ 0x96);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[2] ^ 0xDF);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[3] ^ 0xB0);
		((short[])P_3)[4] = 67;
		((short[])P_3)[5] = 104;
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 97;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[8] ^ 0x74);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[9] ^ 0x82);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[10] ^ 0x65);
		((short[])P_3)[11] = 111;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[12] ^ 0xE6);
		((short[])P_3)[13] = 107;
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[14] ^ 0xD0);
		((short[])P_3)[15] = 116;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[16] ^ 0xE1);
		((short[])P_3)[17] = 68;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[18] ^ 0xDB);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[19] ^ 0xD9);
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[20] ^ 0x28);
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[21] ^ 0x9D);
		((short[])P_3)[22] = 111;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[23] ^ 0x91);
		((short[])P_3)[24] = 101;
		((short[])P_3)[25] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[25] ^ 0xAF);
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref PoprefChangeNotify.DenyOnlyPrimaryGroupSidgetActivationTypeName))[26] ^ 0x43);
		logger.Msg(new string((char[]?)value));
		P_0 = 14;
	}

	private static void ConcurrentDictionaryAcquiringAllLocksInterfaceIsDual(ref int P_0, ref int P_1, ref int P_2, InitializeController P_3)
	{
		((Controller)P_3)._002Ector();
		P_1 = 0;
	}

	static InitializeController()
	{
		MuiResourceTypeIdStringStringIdsSetSymCustomAttribute();
	}

	private unsafe static void MuiResourceTypeIdStringStringIdsSetSymCustomAttribute()
	{
		RemoveMethodCustomAttributeFormatException = new IntPtr[28];
		RemoveMethodCustomAttributeFormatException[0] = (nint)(delegate*<ref int, ref int, ref int, InitializeController, void>)(&CreateSHAsetProduceLegacyHmacValues);
		RemoveMethodCustomAttributeFormatException[1] = (nint)(delegate*<ref int, ref int, ref int, InitializeController, void>)(&RegisterProviderCMSSECTIONIDCOMREDIRECTIONSECTION);
		RemoveMethodCustomAttributeFormatException[2] = (nint)(delegate*<ref int, ref int, ref int, InitializeController, void>)(&ASSEMBLYFLAGSINITIALIZEDOnStart);
		RemoveMethodCustomAttributeFormatException[3] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, ref DefaultInterpolatedStringHandler, ref object, void>)(&CharSetUnicodeAuthenticationMethod);
		RemoveMethodCustomAttributeFormatException[4] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, ref DefaultInterpolatedStringHandler, ref object, void>)(&IsNestedFamilyDefineDocument);
		RemoveMethodCustomAttributeFormatException[5] = (nint)(delegate*<ref int, ref int, ref int, ref IntPtr, ref DefaultInterpolatedStringHandler, ref object, void>)(&ARMlptcomp);
		RemoveMethodCustomAttributeFormatException[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&IContextPropertySetDynamicBase);
		RemoveMethodCustomAttributeFormatException[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&getDateStartHelpLink);
		RemoveMethodCustomAttributeFormatException[8] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&TokenMandatoryPolicySend);
		RemoveMethodCustomAttributeFormatException[9] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&RaiseMethodgetParameters);
		RemoveMethodCustomAttributeFormatException[10] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&setNoPromptSafeLsaReturnBufferHandle);
		RemoveMethodCustomAttributeFormatException[11] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&UseNewMaxArraySizeTargetedPatchBand);
		RemoveMethodCustomAttributeFormatException[12] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&IsNegativeInfinitygetHasProperties);
		RemoveMethodCustomAttributeFormatException[13] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&CMSSECTIONIDCOMREDIRECTIONSECTIONPARAMFLAGFOPT);
		RemoveMethodCustomAttributeFormatException[14] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&PiPadLeft);
		RemoveMethodCustomAttributeFormatException[15] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&CommandLineEventManifestOptions);
		RemoveMethodCustomAttributeFormatException[16] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&setDynamicBaseIFormattable);
		RemoveMethodCustomAttributeFormatException[17] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&ReturnConsoleSpecialKey);
		RemoveMethodCustomAttributeFormatException[18] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&DarkRedgetCategoryMembershipSection);
		RemoveMethodCustomAttributeFormatException[19] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&getPrincipalTemplates);
		RemoveMethodCustomAttributeFormatException[20] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&SerObjectInfoInitSecureString);
		RemoveMethodCustomAttributeFormatException[21] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&DetermineApplicationTrustDigitSubstitution);
		RemoveMethodCustomAttributeFormatException[22] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&ContractgetIsInitialized);
		RemoveMethodCustomAttributeFormatException[23] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&CompatibleFrameworksMetadataEntryFieldIdLessThan);
		RemoveMethodCustomAttributeFormatException[24] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&PercentGroupSizesAssemblyKeyNameAttribute);
		RemoveMethodCustomAttributeFormatException[25] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&SerializedArgDeploymentMetadataMaximumAge);
		RemoveMethodCustomAttributeFormatException[26] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref GameObject, ref Il2CppArrayBase<CustomizationItemInfo>, ref int, ref CustomizationItemInfo, ref Il2CppArrayBase<CustomizationEmotionsInfo>, ref int, ref CustomizationEmotionsInfo, ref Il2CppArrayBase<CustomizationPerkInfo>, ref int, ref CustomizationPerkInfo, InitializeController, SwitchGameModeEvent, void>)(&EventRegistrationTokensetHex);
		RemoveMethodCustomAttributeFormatException[27] = (nint)(delegate*<ref int, ref int, ref int, InitializeController, void>)(&ConcurrentDictionaryAcquiringAllLocksInterfaceIsDual);
	}
}
