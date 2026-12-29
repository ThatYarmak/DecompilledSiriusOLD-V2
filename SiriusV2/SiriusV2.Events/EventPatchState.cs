using System;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class EventPatchState
{
	[CompilerGenerated]
	private readonly Event InspectableUserQuota;

	[CompilerGenerated]
	private bool TYPEFLAGFAPPOBJECTApplicationBasePath;

	private static IntPtr[] TraverseUserQuota;

	public unsafe Event Event
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			Event result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, EventPatchState, Event>)TraverseUserQuota[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe bool OriginalCalled
	{
		[CompilerGenerated]
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			bool result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, EventPatchState, bool>)TraverseUserQuota[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
		[CompilerGenerated]
		set
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, EventPatchState, bool, void>)TraverseUserQuota[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 2;
		}
	}

	private static Event ConstructionResponseGetXmlNamespaceForMethodCall(ref int P_0, ref int P_1, ref int P_2, EventPatchState P_3)
	{
		Event result = P_3.InspectableUserQuota;
		P_1 = 2;
		return result;
	}

	private static bool getInheritedObjectAceTypeBeginChildrenCallback(ref int P_0, ref int P_1, ref int P_2, EventPatchState P_3)
	{
		bool result = P_3.TYPEFLAGFAPPOBJECTApplicationBasePath;
		P_1 = 0;
		return result;
	}

	private static void CurrentThreadActivityIdGenerateMask(ref int P_0, ref int P_1, ref int P_2, EventPatchState P_3, Event P_4)
	{
		P_3._002Ector();
		P_3.InspectableUserQuota = P_4;
		P_1 = 0;
	}

	private static void CookiesGetXsdType(ref int P_0, ref int P_1, ref int P_2, EventPatchState P_3, bool P_4)
	{
		P_3.TYPEFLAGFAPPOBJECTApplicationBasePath = P_4;
		P_1 = 0;
	}

	public unsafe EventPatchState(Event @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EventPatchState, Event, void>)TraverseUserQuota[num])(ref num, ref num2, ref num3, this, @event);
		}
		num2 = 3;
	}

	static EventPatchState()
	{
		TraceOperationCompletionSyncDispatchMessage();
	}

	private unsafe static void TraceOperationCompletionSyncDispatchMessage()
	{
		TraverseUserQuota = new IntPtr[4];
		TraverseUserQuota[0] = (nint)(delegate*<ref int, ref int, ref int, EventPatchState, Event>)(&ConstructionResponseGetXmlNamespaceForMethodCall);
		TraverseUserQuota[1] = (nint)(delegate*<ref int, ref int, ref int, EventPatchState, bool>)(&getInheritedObjectAceTypeBeginChildrenCallback);
		TraverseUserQuota[2] = (nint)(delegate*<ref int, ref int, ref int, EventPatchState, bool, void>)(&CookiesGetXsdType);
		TraverseUserQuota[3] = (nint)(delegate*<ref int, ref int, ref int, EventPatchState, Event, void>)(&CurrentThreadActivityIdGenerateMask);
	}
}
