using System;
using Il2Cpp;
using Il2CppHoloNetwork.NetworkObjects;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Utils.Network;

namespace SiriusV2.Deobfuscator.Extensions.Network;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class HoloNetObjectExtension
{
	private static IntPtr[] IsVerifiedGetRandomizedEqualityComparer;

	public unsafe static void DestroyHolo(this HoloNetObject holo)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloNetObject, void>)IsVerifiedGetRandomizedEqualityComparer[num])(ref num, ref num2, ref num3, holo);
		}
		num2 = 1;
	}

	public unsafe static void SendHoloMessage(this HoloNetObject o, Object1PublicObBoObUnique msg)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, Object1PublicObBoObUnique, HoloNetObject, void>)IsVerifiedGetRandomizedEqualityComparer[num])(ref num, ref num2, ref num3, msg, o);
		}
		num2 = 0;
	}

	private static void PssSortedListDebugView(ref int P_0, ref int P_1, ref int P_2, Object1PublicObBoObUnique P_3, HoloNetObject P_4)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		P_3.field_Public_ValueTypePublicSealedObauUIobBoObBoObBoUnique_0 = P_4.oid;
		P_4.Method_Public_Void_Object1PublicObBoObUnique_EnumPublicSealedva5v1_0(P_3, (EnumPublicSealedva5v1)1);
		P_1 = 1;
	}

	private static void ExecutionEngineExceptionSZGenericArrayEnumerator(ref int P_0, ref int P_1, ref int P_2, HoloNetObject P_3)
	{
		P_3.SendHoloMessage((Object1PublicObBoObUnique)(object)Object2Public50ObVo50Ob50Ob50Ob50Unique.Method_Public_Static_Object2Public50ObVo50Ob50Ob50Ob50Unique_EnumPublicSealedvaNEKNBARE5vUnique_PDM_0((EnumPublicSealedvaNEKNBARE5vUnique)0));
		P_1 = 0;
	}

	private static void TaskSchedulerExceptionICustomProperty(ref int P_0, ref int P_1, ref int P_2, HoloNetObject P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		HoloNetUtils.SendGlobalMessage((Object1PublicObVoObUnique)(object)Object2Public31ObVo31Ob31Ob31Ob31Unique.Method_Public_Static_Object2Public31ObVo31Ob31Ob31Ob31Unique_ValueTypePublicSealedObauUIobBoObBoObBoUnique_PDM_0(P_3.oid));
		P_1 = 0;
	}

	public unsafe static void Kill(this HoloNetObject ob)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloNetObject, void>)IsVerifiedGetRandomizedEqualityComparer[num])(ref num, ref num2, ref num3, ob);
		}
		num2 = 2;
	}

	static HoloNetObjectExtension()
	{
		NonPublicReadBoolean();
	}

	private unsafe static void NonPublicReadBoolean()
	{
		IsVerifiedGetRandomizedEqualityComparer = new IntPtr[3];
		IsVerifiedGetRandomizedEqualityComparer[0] = (nint)(delegate*<ref int, ref int, ref int, Object1PublicObBoObUnique, HoloNetObject, void>)(&PssSortedListDebugView);
		IsVerifiedGetRandomizedEqualityComparer[1] = (nint)(delegate*<ref int, ref int, ref int, HoloNetObject, void>)(&TaskSchedulerExceptionICustomProperty);
		IsVerifiedGetRandomizedEqualityComparer[2] = (nint)(delegate*<ref int, ref int, ref int, HoloNetObject, void>)(&ExecutionEngineExceptionSZGenericArrayEnumerator);
	}
}
