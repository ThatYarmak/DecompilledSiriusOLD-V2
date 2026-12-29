using System;
using Il2CppHoloNetwork.NetworkObjects;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Network;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class HoloPublishEvent : EventCancellable
{
	private static IntPtr[] LiteralStoreOperationSetDeploymentMetadata;

	public unsafe HoloNetObject HoloNetObject
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			HoloNetObject result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, HoloPublishEvent, HoloNetObject>)LiteralStoreOperationSetDeploymentMetadata[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
		set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, HoloPublishEvent, HoloNetObject, void>)LiteralStoreOperationSetDeploymentMetadata[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	private static void VARFLAGFDEFAULTBINDSparseArray(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void MSILMethodSignatureInArray(ref int P_0, ref int P_1, ref int P_2, HoloPublishEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	private static void RequiresStringComparisonManageVolume(ref int P_0, ref int P_1, ref int P_2, HoloPublishEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	public unsafe HoloPublishEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloPublishEvent, MethodEventContext, void>)LiteralStoreOperationSetDeploymentMetadata[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	public unsafe static void OnPostHoloPublish(HoloPublishEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)LiteralStoreOperationSetDeploymentMetadata[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	public unsafe static void OnPreHoloPublish(HoloPublishEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloPublishEvent, void>)LiteralStoreOperationSetDeploymentMetadata[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	private static HoloNetObject OpenBaseKeyMethodCodeType(ref int P_0, ref int P_1, ref int P_2, HoloPublishEvent P_3)
	{
		HoloNetObject argument = P_3.GetArgument<HoloNetObject>(0);
		P_1 = 1;
		return argument;
	}

	private static void SECURITYATTRIBUTESPrivateBinPathProbeValue(ref int P_0, ref int P_1, ref int P_2, HoloPublishEvent P_3, HoloNetObject P_4)
	{
		P_3.SetArgument<HoloNetObject>(0, P_4);
		P_1 = 0;
	}

	static HoloPublishEvent()
	{
		getCurrencyEnglishNameParallelLoopEnd();
	}

	private unsafe static void getCurrencyEnglishNameParallelLoopEnd()
	{
		LiteralStoreOperationSetDeploymentMetadata = new IntPtr[5];
		LiteralStoreOperationSetDeploymentMetadata[0] = (nint)(delegate*<ref int, ref int, ref int, HoloPublishEvent, HoloNetObject>)(&OpenBaseKeyMethodCodeType);
		LiteralStoreOperationSetDeploymentMetadata[1] = (nint)(delegate*<ref int, ref int, ref int, HoloPublishEvent, HoloNetObject, void>)(&SECURITYATTRIBUTESPrivateBinPathProbeValue);
		LiteralStoreOperationSetDeploymentMetadata[2] = (nint)(delegate*<ref int, ref int, ref int, HoloPublishEvent, MethodEventContext, void>)(&MSILMethodSignatureInArray);
		LiteralStoreOperationSetDeploymentMetadata[3] = (nint)(delegate*<ref int, ref int, ref int, HoloPublishEvent, void>)(&RequiresStringComparisonManageVolume);
		LiteralStoreOperationSetDeploymentMetadata[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&VARFLAGFDEFAULTBINDSparseArray);
	}
}
