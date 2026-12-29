using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Items.Rifle;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class RiflePickUpEvent : EventCancellable
{
	private static IntPtr[] AbandonedMutexExceptionThreadStartException;

	public unsafe RifleInventoryItem Rifle
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			RifleInventoryItem result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, RiflePickUpEvent, RifleInventoryItem>)AbandonedMutexExceptionThreadStartException[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	private static void setScopeWaitOrTimerCallback(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void NativeCalendarNameClientAsyncReplyTerminatorSink(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static RifleInventoryItem getInvariantInfoDangerousAddRef(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is RifleInventoryItem) ? instance : null);
		P_1 = 2;
		return (RifleInventoryItem)result;
	}

	private static void WriteThroughgetXML(ref int P_0, ref int P_1, ref int P_2, RiflePickUpEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe static void OnPreRiflePickUp(RiflePickUpEvent @event)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)AbandonedMutexExceptionThreadStartException[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 2;
	}

	public unsafe RiflePickUpEvent(MethodEventContext context)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RiflePickUpEvent, MethodEventContext, void>)AbandonedMutexExceptionThreadStartException[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 1;
	}

	public unsafe static void OnPostRiflePickUp(RiflePickUpEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)AbandonedMutexExceptionThreadStartException[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	static RiflePickUpEvent()
	{
		OpensmallResulteFixedBuffer();
	}

	private unsafe static void OpensmallResulteFixedBuffer()
	{
		AbandonedMutexExceptionThreadStartException = new IntPtr[4];
		AbandonedMutexExceptionThreadStartException[0] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, RifleInventoryItem>)(&getInvariantInfoDangerousAddRef);
		AbandonedMutexExceptionThreadStartException[1] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, MethodEventContext, void>)(&WriteThroughgetXML);
		AbandonedMutexExceptionThreadStartException[2] = (nint)(delegate*<ref int, ref int, ref int, RiflePickUpEvent, void>)(&NativeCalendarNameClientAsyncReplyTerminatorSink);
		AbandonedMutexExceptionThreadStartException[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&setScopeWaitOrTimerCallback);
	}
}
