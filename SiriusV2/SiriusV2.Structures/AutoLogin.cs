using System;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Structures;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public struct AutoLogin
{
	[CompilerGenerated]
	private string SecurityAssertcParams;

	[CompilerGenerated]
	private string CurrentIdDecoderExceptionFallback;

	private static IntPtr[] TokenizerStreamsetHostCanGenerate;

	public unsafe string password
	{
		[CompilerGenerated]
		readonly get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			string result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, ref AutoLogin, string>)TokenizerStreamsetHostCanGenerate[num])(ref num, ref num2, ref num3, ref this);
			}
			num2 = 0;
			return result;
		}
		[CompilerGenerated]
		set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, ref AutoLogin, string, void>)TokenizerStreamsetHostCanGenerate[num])(ref num, ref num2, ref num3, ref this, value);
			}
			num2 = 1;
		}
	}

	public unsafe string username
	{
		[CompilerGenerated]
		readonly get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			string result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, ref AutoLogin, string>)TokenizerStreamsetHostCanGenerate[num])(ref num, ref num2, ref num3, ref this);
			}
			num2 = 2;
			return result;
		}
		[CompilerGenerated]
		set
		{
			int num = 3;
			int num2 = 3;
			num2 = 3;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, ref AutoLogin, string, void>)TokenizerStreamsetHostCanGenerate[num])(ref num, ref num2, ref num3, ref this, value);
			}
			num2 = 3;
		}
	}

	private static string SymLanguageVendorASSEMBLYFLAGSTOKENMASK(ref int P_0, ref int P_1, ref int P_2, ref AutoLogin P_3)
	{
		string result = P_3.SecurityAssertcParams;
		P_1 = 2;
		return result;
	}

	private static void AllowParenthesisTraceFormat(ref int P_0, ref int P_1, ref int P_2, ref AutoLogin P_3, string P_4)
	{
		P_3.SecurityAssertcParams = P_4;
		P_1 = 0;
	}

	private static string CreateTextCommonPictures(ref int P_0, ref int P_1, ref int P_2, ref AutoLogin P_3)
	{
		string result = P_3.CurrentIdDecoderExceptionFallback;
		P_1 = 0;
		return result;
	}

	private static void PiFileSourceName(ref int P_0, ref int P_1, ref int P_2, ref AutoLogin P_3, string P_4)
	{
		P_3.CurrentIdDecoderExceptionFallback = P_4;
		P_1 = 0;
	}

	static AutoLogin()
	{
		DeserializeRemotingSurrogate();
	}

	private unsafe static void DeserializeRemotingSurrogate()
	{
		TokenizerStreamsetHostCanGenerate = new IntPtr[4];
		TokenizerStreamsetHostCanGenerate[0] = (nint)(delegate*<ref int, ref int, ref int, ref AutoLogin, string>)(&SymLanguageVendorASSEMBLYFLAGSTOKENMASK);
		TokenizerStreamsetHostCanGenerate[1] = (nint)(delegate*<ref int, ref int, ref int, ref AutoLogin, string, void>)(&AllowParenthesisTraceFormat);
		TokenizerStreamsetHostCanGenerate[2] = (nint)(delegate*<ref int, ref int, ref int, ref AutoLogin, string>)(&CreateTextCommonPictures);
		TokenizerStreamsetHostCanGenerate[3] = (nint)(delegate*<ref int, ref int, ref int, ref AutoLogin, string, void>)(&PiFileSourceName);
	}
}
