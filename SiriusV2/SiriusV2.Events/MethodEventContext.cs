using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class MethodEventContext
{
	[CompilerGenerated]
	private readonly MethodInfo IContextPropertyIsJITOptimizerDisabled;

	[CompilerGenerated]
	private readonly object SetParametersVTI;

	[CompilerGenerated]
	private readonly object[] endActiongetRights;

	private static IntPtr[] getReplacementFallbackIsInvalidTime;

	public unsafe MethodInfo Method
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			MethodInfo result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, MethodEventContext, MethodInfo>)getReplacementFallbackIsInvalidTime[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe object Instance
	{
		[CompilerGenerated]
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			object result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, MethodEventContext, object>)getReplacementFallbackIsInvalidTime[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
	}

	public unsafe object[] Arguments
	{
		[CompilerGenerated]
		get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			object[] result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, MethodEventContext, object[]>)getReplacementFallbackIsInvalidTime[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 2;
			return result;
		}
	}

	private static object getCurrentUICultureRecordDelayedFixup(ref int P_0, ref int P_1, ref int P_2, MethodEventContext P_3)
	{
		object result = P_3.SetParametersVTI;
		P_1 = 0;
		return result;
	}

	public unsafe MethodEventContext(MethodInfo method, object instance, object[] arguments)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, MethodEventContext, MethodInfo, object, object[], void>)getReplacementFallbackIsInvalidTime[num])(ref num, ref num2, ref num3, this, method, instance, arguments);
		}
		num2 = 3;
	}

	private static object[] LoopTimerNoFailureLog(ref int P_0, ref int P_1, ref int P_2, MethodEventContext P_3)
	{
		object[] result = P_3.endActiongetRights;
		P_1 = 0;
		return result;
	}

	private static MethodInfo getServicePackMinorsetNaNSymbol(ref int P_0, ref int P_1, ref int P_2, MethodEventContext P_3)
	{
		MethodInfo result = P_3.IContextPropertyIsJITOptimizerDisabled;
		P_1 = 1;
		return result;
	}

	private static void RoleIterableToEnumerableAdapter(ref int P_0, ref int P_1, ref int P_2, MethodEventContext P_3, MethodInfo P_4, object P_5, object[] P_6)
	{
		P_3._002Ector();
		P_3.IContextPropertyIsJITOptimizerDisabled = P_4;
		P_3.SetParametersVTI = P_5;
		P_3.endActiongetRights = P_6;
		P_1 = 0;
	}

	static MethodEventContext()
	{
		SaveCompletedISODecoder();
	}

	private unsafe static void SaveCompletedISODecoder()
	{
		getReplacementFallbackIsInvalidTime = new IntPtr[4];
		getReplacementFallbackIsInvalidTime[0] = (nint)(delegate*<ref int, ref int, ref int, MethodEventContext, MethodInfo>)(&getServicePackMinorsetNaNSymbol);
		getReplacementFallbackIsInvalidTime[1] = (nint)(delegate*<ref int, ref int, ref int, MethodEventContext, object>)(&getCurrentUICultureRecordDelayedFixup);
		getReplacementFallbackIsInvalidTime[2] = (nint)(delegate*<ref int, ref int, ref int, MethodEventContext, object[]>)(&LoopTimerNoFailureLog);
		getReplacementFallbackIsInvalidTime[3] = (nint)(delegate*<ref int, ref int, ref int, MethodEventContext, MethodInfo, object, object[], void>)(&RoleIterableToEnumerableAdapter);
	}
}
