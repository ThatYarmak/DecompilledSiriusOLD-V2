using System;
using Il2Cpp;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Deobfuscator.Extensions.Other;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class EncryptedStringExtension
{
	private static IntPtr[] InternalEncoderBestFitFallbackBufferGetGetMethod;

	private static ValueTypePublicSealedObBy_sVoStVoByVoUnique getDeformatterAlgorithmMagicNumber(ref int P_0, ref int P_1, ref int P_2, string P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		ValueTypePublicSealedObBy_sVoStVoByVoUnique val = new ValueTypePublicSealedObBy_sVoStVoByVoUnique(P_3);
		P_1 = 1;
		return val;
	}

	public unsafe static ValueTypePublicSealedObBy_sVoStVoByVoUnique Encrypt(this string str)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		ValueTypePublicSealedObBy_sVoStVoByVoUnique result = default;
		int num3 = default;
		while (num2 != 1)
		{
			result = ((delegate*<ref int, ref int, ref int, string, ValueTypePublicSealedObBy_sVoStVoByVoUnique>)InternalEncoderBestFitFallbackBufferGetGetMethod[num])(ref num, ref num2, ref num3, str);
		}
		num2 = 0;
		return result;
	}

	public unsafe static string Decrypt(this ValueTypePublicSealedObBy_sVoStVoByVoUnique str)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		string result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ValueTypePublicSealedObBy_sVoStVoByVoUnique, string>)InternalEncoderBestFitFallbackBufferGetGetMethod[num])(ref num, ref num2, ref num3, str);
		}
		num2 = 1;
		return result;
	}

	private static string MainAssemblyMuiResourceTypeIdIntEntry(ref int P_0, ref int P_1, ref int P_2, ValueTypePublicSealedObBy_sVoStVoByVoUnique P_3)
	{
		string result = ObjectPublicAbstractSealedStObStOb0.Method_Public_Static_String_ValueTypePublicSealedObBy_sVoStVoByVoUnique_PDM_0(P_3);
		P_1 = 0;
		return result;
	}

	static EncryptedStringExtension()
	{
		getIsAsyncTokenGroupsAndPrivileges();
	}

	private unsafe static void getIsAsyncTokenGroupsAndPrivileges()
	{
		InternalEncoderBestFitFallbackBufferGetGetMethod = new IntPtr[2];
		InternalEncoderBestFitFallbackBufferGetGetMethod[0] = (nint)(delegate*<ref int, ref int, ref int, string, ValueTypePublicSealedObBy_sVoStVoByVoUnique>)(&getDeformatterAlgorithmMagicNumber);
		InternalEncoderBestFitFallbackBufferGetGetMethod[1] = (nint)(delegate*<ref int, ref int, ref int, ValueTypePublicSealedObBy_sVoStVoByVoUnique, string>)(&MainAssemblyMuiResourceTypeIdIntEntry);
	}
}
