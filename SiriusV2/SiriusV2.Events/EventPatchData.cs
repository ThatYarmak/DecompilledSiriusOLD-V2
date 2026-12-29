using System;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class EventPatchData
{
	[CompilerGenerated]
	private readonly Func<MethodEventContext, Event> FieldNamesLastPrimitive;

	[CompilerGenerated]
	private readonly Action<Event> WindowsIdentityDecryptKeyExchange;

	[CompilerGenerated]
	private readonly Action<Event> getControlPrincipalgetRegistryKeySection;

	private static IntPtr[] NotifyEventCallbackUCOMIEnumMoniker;

	public unsafe Func<MethodEventContext, Event> Factory
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			Func<MethodEventContext, Event> result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, EventPatchData, Func<MethodEventContext, Event>>)NotifyEventCallbackUCOMIEnumMoniker[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe Action<Event> PreEvent
	{
		[CompilerGenerated]
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			Action<Event> result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, EventPatchData, Action<Event>>)NotifyEventCallbackUCOMIEnumMoniker[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
	}

	public unsafe Action<Event> PostEvent
	{
		[CompilerGenerated]
		get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			Action<Event> result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, EventPatchData, Action<Event>>)NotifyEventCallbackUCOMIEnumMoniker[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 2;
			return result;
		}
	}

	private static Action<Event> MarshalNativeToManagedGetChildren(ref int P_0, ref int P_1, ref int P_2, EventPatchData P_3)
	{
		Action<Event> result = P_3.WindowsIdentityDecryptKeyExchange;
		P_1 = 0;
		return result;
	}

	private static void FindAllsetAssemblyName(ref int P_0, ref int P_1, ref int P_2, EventPatchData P_3, Func<MethodEventContext, Event> P_4, Action<Event> P_5, Action<Event> P_6)
	{
		P_3._002Ector();
		P_3.FieldNamesLastPrimitive = P_4;
		P_3.WindowsIdentityDecryptKeyExchange = P_5;
		P_3.getControlPrincipalgetRegistryKeySection = P_6;
		P_1 = 0;
	}

	private static Func<MethodEventContext, Event> UnregisterDynamicPropertyBinary(ref int P_0, ref int P_1, ref int P_2, EventPatchData P_3)
	{
		Func<MethodEventContext, Event> result = P_3.FieldNamesLastPrimitive;
		P_1 = 2;
		return result;
	}

	public unsafe EventPatchData(Func<MethodEventContext, Event> factory, Action<Event> preEvent, Action<Event> postEvent)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EventPatchData, Func<MethodEventContext, Event>, Action<Event>, Action<Event>, void>)NotifyEventCallbackUCOMIEnumMoniker[num])(ref num, ref num2, ref num3, this, factory, preEvent, postEvent);
		}
		num2 = 3;
	}

	private static Action<Event> NativeRegisterRelativeAbbreviatedMonthGenitiveNames(ref int P_0, ref int P_1, ref int P_2, EventPatchData P_3)
	{
		Action<Event> result = P_3.getControlPrincipalgetRegistryKeySection;
		P_1 = 0;
		return result;
	}

	static EventPatchData()
	{
		ContainerInheritCast();
	}

	private unsafe static void ContainerInheritCast()
	{
		NotifyEventCallbackUCOMIEnumMoniker = new IntPtr[4];
		NotifyEventCallbackUCOMIEnumMoniker[0] = (nint)(delegate*<ref int, ref int, ref int, EventPatchData, Func<MethodEventContext, Event>>)(&UnregisterDynamicPropertyBinary);
		NotifyEventCallbackUCOMIEnumMoniker[1] = (nint)(delegate*<ref int, ref int, ref int, EventPatchData, Action<Event>>)(&MarshalNativeToManagedGetChildren);
		NotifyEventCallbackUCOMIEnumMoniker[2] = (nint)(delegate*<ref int, ref int, ref int, EventPatchData, Action<Event>>)(&NativeRegisterRelativeAbbreviatedMonthGenitiveNames);
		NotifyEventCallbackUCOMIEnumMoniker[3] = (nint)(delegate*<ref int, ref int, ref int, EventPatchData, Func<MethodEventContext, Event>, Action<Event>, Action<Event>, void>)(&FindAllsetAssemblyName);
	}
}
