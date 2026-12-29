using System;
using SiriusV2.Information.ContainsKeygetMajor;

namespace SiriusV2.Information;

public class ModInfo
{
	[GetPrimeHSTRINGHEADER(1)]
	public static string ModVersion;

	private static IntPtr[] DemandedResourcesgetSandboxInterop;

	static ModInfo()
	{
		APPXFLAGSAPPXMASKEncrypt();
		object obj;
		object value = (obj = new char[5]);
		((short[])obj)[0] = 49;
		((short[])obj)[1] = 46;
		((short[])obj)[2] = 48;
		((short[])obj)[3] = 46;
		((short[])obj)[4] = 48;
		ModVersion = new string((char[]?)value);
	}

	public unsafe ModInfo()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, ModInfo, void>)DemandedResourcesgetSandboxInterop[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void VTUSERDEFINEDConcurrentStackFastPopFailed(ref int P_0, ref int P_1, ref int P_2, ModInfo P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	private unsafe static void APPXFLAGSAPPXMASKEncrypt()
	{
		DemandedResourcesgetSandboxInterop = new IntPtr[1];
		DemandedResourcesgetSandboxInterop[0] = (nint)(delegate*<ref int, ref int, ref int, ModInfo, void>)(&VTUSERDEFINEDConcurrentStackFastPopFailed);
	}
}
