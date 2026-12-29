using System;
using SiriusV2.Functions.World;
using SiriusV2.Imports;

namespace SiriusV2.Functions;

public class InLobby
{
	private static IntPtr[] EagerlyGenerateRandomAsymmKeysObjRefSurrogate;

	public unsafe static void OnUpdate()
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)EagerlyGenerateRandomAsymmKeysObjRefSurrogate[num])(ref num, ref num2, ref num3);
		}
		num2 = 7;
	}

	private static void XmlSyntaxExceptionCryptoStream(ref int P_0, ref int P_1, ref int P_2)
	{
		ChinaHat.DisableChinaHat();
		P_1 = 8;
	}

	private static void GetPrimaryAndSecondarygetSubKeyCount(ref int P_0, ref int P_1, ref int P_2, InLobby P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void ReadCharsgetRoot(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsCustomWorldInLobby()) ? 1 : 0) * 2 + 1;
		P_0 = num;
	}

	private static void EnvelopeEndGetCurrent(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsCustomWorldEnabled()) ? 1 : 0) * 1 + 2;
		P_0 = num;
	}

	public unsafe static void OnLateUpdate()
	{
		int num = 8;
		int num2 = 8;
		num2 = 8;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)EagerlyGenerateRandomAsymmKeysObjRefSurrogate[num])(ref num, ref num2, ref num3);
		}
		num2 = 8;
	}

	private static void AddClaimsOtherArray(ref int P_0, ref int P_1, ref int P_2)
	{
		ChinaHat.EnableChinaHat();
		P_1 = 8;
	}

	public unsafe static void OnGUI()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 8)
		{
			((delegate*<ref int, ref int, ref int, void>)EagerlyGenerateRandomAsymmKeysObjRefSurrogate[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void getActivationDatasetAsDispatch(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsChinaHatEnabled()) ? 1 : 0) * 1 + 5;
		P_0 = num;
	}

	private static void EventHandleIntPtrBlobData(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void SingleProducerSingleConsumerQueueDebugViewISCIIEncoder(ref int P_0, ref int P_1, ref int P_2)
	{
		CustomWorld.DoCustomWorld();
		P_0 = 4;
	}

	private static void BeginCatchBlockMarshal(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void removeReflectionOnlyAssemblyResolveConstants(ref int P_0, ref int P_1, ref int P_2)
	{
		CustomWorld.ApplyOldValues();
		int num = ((!CGUI.IsChinaHatEnabled()) ? 1 : 0) * 1 + 5;
		P_0 = num;
	}

	public unsafe InLobby()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, InLobby, void>)EagerlyGenerateRandomAsymmKeysObjRefSurrogate[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 9;
	}

	static InLobby()
	{
		BeginReadEnumPrivateFiles();
	}

	private unsafe static void BeginReadEnumPrivateFiles()
	{
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate = new IntPtr[10];
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ReadCharsgetRoot);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&EnvelopeEndGetCurrent);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SingleProducerSingleConsumerQueueDebugViewISCIIEncoder);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&removeReflectionOnlyAssemblyResolveConstants);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getActivationDatasetAsDispatch);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AddClaimsOtherArray);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[6] = (nint)(delegate*<ref int, ref int, ref int, void>)(&XmlSyntaxExceptionCryptoStream);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[7] = (nint)(delegate*<ref int, ref int, ref int, void>)(&EventHandleIntPtrBlobData);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[8] = (nint)(delegate*<ref int, ref int, ref int, void>)(&BeginCatchBlockMarshal);
		EagerlyGenerateRandomAsymmKeysObjRefSurrogate[9] = (nint)(delegate*<ref int, ref int, ref int, InLobby, void>)(&GetPrimaryAndSecondarygetSubKeyCount);
	}
}
