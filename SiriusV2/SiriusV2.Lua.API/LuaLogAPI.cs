using System;
using System.Runtime.CompilerServices;
using MelonLoader;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Lua.API;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class LuaLogAPI
{
	public readonly string _scriptName;

	private static IntPtr[] CommandGetIssuerName;

	private unsafe static void NullTextReaderDefineLocalVariable(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4, LuaLogAPI P_5, object P_6)
	{
		P_3 = new DefaultInterpolatedStringHandler(8, 2);
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 76;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref SpecialNameAttributeHIJRI.LCIDConversionAttributeServerSecurity))[2] ^ 0xEF);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref SpecialNameAttributeHIJRI.LCIDConversionAttributeServerSecurity))[3] ^ 0xF);
		((short[])P_4)[4] = 58;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref SpecialNameAttributeHIJRI.LCIDConversionAttributeServerSecurity))[5] ^ 0x80);
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(P_5._scriptName);
		object value2 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref INVOKEPROPERTYPUTREFDateTimeRawInfo.CursorLeftSafeArray))[0] ^ 0xFC);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref INVOKEPROPERTYPUTREFDateTimeRawInfo.CursorLeftSafeArray))[1] ^ 0xCB);
		P_3.AppendLiteral(new string((char[]?)value2));
		P_3.AppendFormatted<object>(P_6);
		MelonLogger.Warning(P_3.ToStringAndClear());
		P_1 = 0;
	}

	public unsafe void error(object value)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)CommandGetIssuerName[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj, this, value);
		}
		num2 = 3;
	}

	private unsafe static void PrivateProcessMessageExecuteAssembly(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4, LuaLogAPI P_5, object P_6)
	{
		P_3 = new DefaultInterpolatedStringHandler(8, 2);
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 76;
		((short[])P_4)[2] = 117;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref cbSizeInstanceTypeCode.IsInputRedirectedCastclass))[3] ^ 0x43);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref cbSizeInstanceTypeCode.IsInputRedirectedCastclass))[4] ^ 0xE1);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref cbSizeInstanceTypeCode.IsInputRedirectedCastclass))[5] ^ 0x75);
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(P_5._scriptName);
		object value2 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = 93;
		((short[])P_4)[1] = 32;
		P_3.AppendLiteral(new string((char[]?)value2));
		P_3.AppendFormatted<object>(P_6);
		MelonLogger.Error(P_3.ToStringAndClear());
		P_1 = 0;
	}

	public unsafe LuaLogAPI(string scriptName)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		object obj = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, ref object, LuaLogAPI, string, void>)CommandGetIssuerName[num])(ref num, ref num2, ref num3, ref obj, this, scriptName);
		}
		num2 = 0;
	}

	private unsafe static void IStringableHelpersetRead(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4, LuaLogAPI P_5, object P_6)
	{
		P_3 = new DefaultInterpolatedStringHandler(8, 2);
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 76;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetCurFileSTOREASSEMBLYSTATUSPARTIALINSTALL.ConvOvfURegistrySecurity))[2] ^ 0xEF);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetCurFileSTOREASSEMBLYSTATUSPARTIALINSTALL.ConvOvfURegistrySecurity))[3] ^ 0xF);
		((short[])P_4)[4] = 58;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetCurFileSTOREASSEMBLYSTATUSPARTIALINSTALL.ConvOvfURegistrySecurity))[5] ^ 0x80);
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(P_5._scriptName);
		object value2 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref BoxUnaligned.MissingSerializationObjectManager))[0] ^ 0xFC);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref BoxUnaligned.MissingSerializationObjectManager))[1] ^ 0xCB);
		P_3.AppendLiteral(new string((char[]?)value2));
		P_3.AppendFormatted<object>(P_6);
		MelonLogger.Msg(P_3.ToStringAndClear());
		P_1 = 0;
	}

	public unsafe void info(object value)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)CommandGetIssuerName[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj, this, value);
		}
		num2 = 1;
	}

	public unsafe void warning(object value)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)CommandGetIssuerName[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj, this, value);
		}
		num2 = 2;
	}

	private unsafe static void CopyToAsyncInternaldgetIsThreadPoolThread(ref int P_0, ref int P_1, ref int P_2, ref object P_3, LuaLogAPI P_4, string P_5)
	{
		P_4._002Ector();
		string scriptName;
		if (!string.IsNullOrWhiteSpace(P_5))
		{
			scriptName = P_5;
		}
		else
		{
			object obj;
			object value = (obj = new char[3]);
			P_3 = obj;
			((short[])P_3)[0] = 76;
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsNestedPublicInternalLow.GREGORIANXLITENGLISHHeaders))[1] ^ 0xF8);
			((short[])P_3)[2] = 97;
			scriptName = new string((char[]?)value);
		}
		P_4._scriptName = scriptName;
		P_1 = 2;
	}

	private unsafe static void ApplicationGetStringArray(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4, LuaLogAPI P_5, object P_6)
	{
		P_3 = new DefaultInterpolatedStringHandler(14, 2);
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref LeaseTimeGetRuntimeDirectory.FUNCFLAGFSOURCEDateMapping))[0] ^ 0xBD);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref LeaseTimeGetRuntimeDirectory.FUNCFLAGFSOURCEDateMapping))[1] ^ 0x64);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref LeaseTimeGetRuntimeDirectory.FUNCFLAGFSOURCEDateMapping))[2] ^ 0x55);
		((short[])P_4)[3] = 97;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref LeaseTimeGetRuntimeDirectory.FUNCFLAGFSOURCEDateMapping))[4] ^ 0x92);
		((short[])P_4)[5] = 32;
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(P_5._scriptName);
		object value2 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = 58;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref IEnumSTOREDEPLOYMENTMETADATAPROPERTYgetCurrencyDecimalSeparator.CreateFlagsFusionLog))[1] ^ 0xEA);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref IEnumSTOREDEPLOYMENTMETADATAPROPERTYgetCurrencyDecimalSeparator.CreateFlagsFusionLog))[2] ^ 0xF8);
		((short[])P_4)[3] = 98;
		((short[])P_4)[4] = 117;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref IEnumSTOREDEPLOYMENTMETADATAPROPERTYgetCurrencyDecimalSeparator.CreateFlagsFusionLog))[5] ^ 0x7F);
		((short[])P_4)[6] = 93;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref IEnumSTOREDEPLOYMENTMETADATAPROPERTYgetCurrencyDecimalSeparator.CreateFlagsFusionLog))[7] ^ 0xE4);
		P_3.AppendLiteral(new string((char[]?)value2));
		P_3.AppendFormatted<object>(P_6);
		MelonLogger.Msg(P_3.ToStringAndClear());
		P_1 = 0;
	}

	public unsafe void debug(object value)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)CommandGetIssuerName[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj, this, value);
		}
		num2 = 4;
	}

	static LuaLogAPI()
	{
		StoreDeploymentMetadataEnumerationMaxStackSize();
	}

	private unsafe static void StoreDeploymentMetadataEnumerationMaxStackSize()
	{
		CommandGetIssuerName = new IntPtr[5];
		CommandGetIssuerName[0] = (nint)(delegate*<ref int, ref int, ref int, ref object, LuaLogAPI, string, void>)(&CopyToAsyncInternaldgetIsThreadPoolThread);
		CommandGetIssuerName[1] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)(&IStringableHelpersetRead);
		CommandGetIssuerName[2] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)(&NullTextReaderDefineLocalVariable);
		CommandGetIssuerName[3] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)(&PrivateProcessMessageExecuteAssembly);
		CommandGetIssuerName[4] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, LuaLogAPI, object, void>)(&ApplicationGetStringArray);
	}
}
