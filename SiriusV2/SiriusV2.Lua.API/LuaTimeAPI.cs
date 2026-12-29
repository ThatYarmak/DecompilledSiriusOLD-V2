using System;
using UnityEngine;

namespace SiriusV2.Lua.API;

public sealed class LuaTimeAPI
{
	private static IntPtr[] TypedReferenceMultiSeparate;

	private static float HashDefinitionByRef(ref int P_0, ref int P_1, ref int P_2)
	{
		float result = Time.time;
		P_1 = 1;
		return result;
	}

	private static float STORECATEGORYPermissionListSet(ref int P_0, ref int P_1, ref int P_2)
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		P_1 = 0;
		return unscaledDeltaTime;
	}

	private static float IsLiteralSafeWaitHandle(ref int P_0, ref int P_1, ref int P_2)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		P_1 = 0;
		return realtimeSinceStartup;
	}

	public unsafe float delta_time()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		float result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, float>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 2;
		return result;
	}

	public unsafe float unscaled_time()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		float result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, float>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 1;
		return result;
	}

	private static float ArgRegSetStrArrNullGetVarCustData(ref int P_0, ref int P_1, ref int P_2)
	{
		float deltaTime = Time.deltaTime;
		P_1 = 0;
		return deltaTime;
	}

	public unsafe int frame()
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, int>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
		return result;
	}

	public unsafe float time()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		float result = default;
		int num3 = default;
		while (num2 != 1)
		{
			result = ((delegate*<ref int, ref int, ref int, float>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
		return result;
	}

	public unsafe float unscaled_delta_time()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		float result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, float>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
		return result;
	}

	private static int SubArgumentCount(ref int P_0, ref int P_1, ref int P_2)
	{
		int frameCount = Time.frameCount;
		P_1 = 0;
		return frameCount;
	}

	public unsafe LuaTimeAPI()
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LuaTimeAPI, void>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 6;
	}

	private static float TransliteratedFrenchOutputEncoding(ref int P_0, ref int P_1, ref int P_2)
	{
		float unscaledTime = Time.unscaledTime;
		P_1 = 0;
		return unscaledTime;
	}

	private static void PureAttributeFileHashElements(ref int P_0, ref int P_1, ref int P_2, LuaTimeAPI P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	public unsafe float realtime()
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		float result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, float>)TypedReferenceMultiSeparate[num])(ref num, ref num2, ref num3);
		}
		num2 = 5;
		return result;
	}

	static LuaTimeAPI()
	{
		TypeLibExporterFlagsTYPEATTR();
	}

	private unsafe static void TypeLibExporterFlagsTYPEATTR()
	{
		TypedReferenceMultiSeparate = new IntPtr[7];
		TypedReferenceMultiSeparate[0] = (nint)(delegate*<ref int, ref int, ref int, float>)(&HashDefinitionByRef);
		TypedReferenceMultiSeparate[1] = (nint)(delegate*<ref int, ref int, ref int, float>)(&TransliteratedFrenchOutputEncoding);
		TypedReferenceMultiSeparate[2] = (nint)(delegate*<ref int, ref int, ref int, float>)(&ArgRegSetStrArrNullGetVarCustData);
		TypedReferenceMultiSeparate[3] = (nint)(delegate*<ref int, ref int, ref int, float>)(&STORECATEGORYPermissionListSet);
		TypedReferenceMultiSeparate[4] = (nint)(delegate*<ref int, ref int, ref int, int>)(&SubArgumentCount);
		TypedReferenceMultiSeparate[5] = (nint)(delegate*<ref int, ref int, ref int, float>)(&IsLiteralSafeWaitHandle);
		TypedReferenceMultiSeparate[6] = (nint)(delegate*<ref int, ref int, ref int, LuaTimeAPI, void>)(&PureAttributeFileHashElements);
	}
}
