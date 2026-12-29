using System;
using System.Runtime.CompilerServices;

namespace SiriusV2.Events;

public abstract class EventCancellable : Event
{
	[CompilerGenerated]
	private bool getHasShutdownStartedIDisposable;

	private static IntPtr[] ComInterfaceTypeEndOffset;

	public unsafe bool Cancelled
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			bool result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, EventCancellable, bool>)ComInterfaceTypeEndOffset[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
		[CompilerGenerated]
		private set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, EventCancellable, bool, void>)ComInterfaceTypeEndOffset[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	private static void GetLengthGetPropertyProps(ref int P_0, ref int P_1, ref int P_2, EventCancellable P_3)
	{
		((Event)P_3)._002Ector();
		P_1 = 0;
	}

	private static void NextDoubleSoapDuration(ref int P_0, ref int P_1, ref int P_2, EventCancellable P_3, bool P_4)
	{
		P_3.Cancelled = P_4;
		P_1 = 0;
	}

	public unsafe void SetCancelled(bool cancelled)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EventCancellable, bool, void>)ComInterfaceTypeEndOffset[num])(ref num, ref num2, ref num3, this, cancelled);
		}
		num2 = 3;
	}

	public unsafe void Cancel()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EventCancellable, void>)ComInterfaceTypeEndOffset[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 2;
	}

	private static void GetRuntimeInterfaceAsObjectUniqueKeyContainerName(ref int P_0, ref int P_1, ref int P_2, EventCancellable P_3)
	{
		P_3.Cancelled = true;
		P_1 = 0;
	}

	protected unsafe EventCancellable()
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EventCancellable, void>)ComInterfaceTypeEndOffset[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 4;
	}

	private static bool tailgetLargestWindowWidth(ref int P_0, ref int P_1, ref int P_2, EventCancellable P_3)
	{
		bool result = P_3.getHasShutdownStartedIDisposable;
		P_1 = 2;
		return result;
	}

	private static void StoreTransactionDataGetMethodSignature(ref int P_0, ref int P_1, ref int P_2, EventCancellable P_3, bool P_4)
	{
		P_3.getHasShutdownStartedIDisposable = P_4;
		P_1 = 0;
	}

	static EventCancellable()
	{
		NegativeSignAssemblyTitleAttribute();
	}

	private unsafe static void NegativeSignAssemblyTitleAttribute()
	{
		ComInterfaceTypeEndOffset = new IntPtr[5];
		ComInterfaceTypeEndOffset[0] = (nint)(delegate*<ref int, ref int, ref int, EventCancellable, bool>)(&tailgetLargestWindowWidth);
		ComInterfaceTypeEndOffset[1] = (nint)(delegate*<ref int, ref int, ref int, EventCancellable, bool, void>)(&StoreTransactionDataGetMethodSignature);
		ComInterfaceTypeEndOffset[2] = (nint)(delegate*<ref int, ref int, ref int, EventCancellable, void>)(&GetRuntimeInterfaceAsObjectUniqueKeyContainerName);
		ComInterfaceTypeEndOffset[3] = (nint)(delegate*<ref int, ref int, ref int, EventCancellable, bool, void>)(&NextDoubleSoapDuration);
		ComInterfaceTypeEndOffset[4] = (nint)(delegate*<ref int, ref int, ref int, EventCancellable, void>)(&GetLengthGetPropertyProps);
	}
}
