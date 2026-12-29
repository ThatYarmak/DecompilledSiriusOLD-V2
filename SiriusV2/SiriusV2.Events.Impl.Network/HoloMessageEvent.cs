using System;
using Il2Cpp;
using SiriusV2.Deobfuscator.Enums;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Network;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class HoloMessageEvent : EventCancellable
{
	private static IntPtr[] EnclosingMarkGetRegisteredActivatedServiceTypes;

	public unsafe Object1PublicObVoObUnique HoloNetMessage
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			Object1PublicObVoObUnique result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, HoloMessageEvent, Object1PublicObVoObUnique>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3, this);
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
				((delegate*<ref int, ref int, ref int, HoloMessageEvent, Object1PublicObVoObUnique, void>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	public unsafe HoloNetMessageType MessageType
	{
		get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			HoloNetMessageType result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, HoloMessageEvent, HoloNetMessageType>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 2;
			return result;
		}
	}

	private static void getParamNamesgetIsGenericParameter(ref int P_0, ref int P_1, ref int P_2, HoloMessageEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	private static HoloNetMessageType StandaloneDSA(ref int P_0, ref int P_1, ref int P_2, HoloMessageEvent P_3)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EnumPublicSealedva3v1 val = P_3.HoloNetMessage.Method_Public_Virtual_get_EnumPublicSealedva3v1_0();
		P_1 = 0;
		return (HoloNetMessageType)val;
	}

	public unsafe static void OnPreHoloMessage(HoloMessageEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloMessageEvent, void>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 4;
	}

	private static void getSubjectgetAsI(ref int P_0, ref int P_1, ref int P_2, HoloMessageEvent P_3, Object1PublicObVoObUnique P_4)
	{
		P_3.SetArgument<Object1PublicObVoObUnique>(0, P_4);
		P_1 = 0;
	}

	private static Object1PublicObVoObUnique DoNotVerifyInteropXmlTypeEntry(ref int P_0, ref int P_1, ref int P_2, HoloMessageEvent P_3)
	{
		Object1PublicObVoObUnique argument = P_3.GetArgument<Object1PublicObVoObUnique>(0);
		P_1 = 2;
		return argument;
	}

	private static void ExactBindinggetBufferWidth(ref int P_0, ref int P_1, ref int P_2, HoloMessageEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static void HelpLinkDateTimeOffsetTypeInfo(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	public unsafe static void OnPostHoloMessage(HoloMessageEvent @event)
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3);
		}
		num2 = 5;
	}

	public unsafe HoloMessageEvent(MethodEventContext context)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloMessageEvent, MethodEventContext, void>)EnclosingMarkGetRegisteredActivatedServiceTypes[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 3;
	}

	static HoloMessageEvent()
	{
		SelectPropertyCAPTCASearcher();
	}

	private unsafe static void SelectPropertyCAPTCASearcher()
	{
		EnclosingMarkGetRegisteredActivatedServiceTypes = new IntPtr[6];
		EnclosingMarkGetRegisteredActivatedServiceTypes[0] = (nint)(delegate*<ref int, ref int, ref int, HoloMessageEvent, Object1PublicObVoObUnique>)(&DoNotVerifyInteropXmlTypeEntry);
		EnclosingMarkGetRegisteredActivatedServiceTypes[1] = (nint)(delegate*<ref int, ref int, ref int, HoloMessageEvent, Object1PublicObVoObUnique, void>)(&getSubjectgetAsI);
		EnclosingMarkGetRegisteredActivatedServiceTypes[2] = (nint)(delegate*<ref int, ref int, ref int, HoloMessageEvent, HoloNetMessageType>)(&StandaloneDSA);
		EnclosingMarkGetRegisteredActivatedServiceTypes[3] = (nint)(delegate*<ref int, ref int, ref int, HoloMessageEvent, MethodEventContext, void>)(&getParamNamesgetIsGenericParameter);
		EnclosingMarkGetRegisteredActivatedServiceTypes[4] = (nint)(delegate*<ref int, ref int, ref int, HoloMessageEvent, void>)(&ExactBindinggetBufferWidth);
		EnclosingMarkGetRegisteredActivatedServiceTypes[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&HelpLinkDateTimeOffsetTypeInfo);
	}
}
