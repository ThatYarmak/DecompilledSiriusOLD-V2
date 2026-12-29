using System;
using Il2Cpp;
using SiriusV2.Utils.Network;

namespace SiriusV2.Utils.Messages;

public class MessageUtils
{
	private static IntPtr[] MetadataSectionUsagePatternsgetEventTagSection;

	private static void GetFileDomainMask(ref int P_0, ref int P_1, ref int P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		HoloNetUtils.SendGlobalMessage((Object1PublicObVoObUnique)new Object2PublicObVoObObObObObObObOb4());
		P_1 = 2;
	}

	public unsafe MessageUtils()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, MessageUtils, void>)MetadataSectionUsagePatternsgetEventTagSection[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 2;
	}

	private static void EventDescriptorTS(ref int P_0, ref int P_1, ref int P_2, EnumPublicSealedvaALBATIQU5vUnique P_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		HoloNetUtils.SendGlobalMessage((Object1PublicObVoObUnique)new Object2Public47ObVo47Ob47Ob47Ob470
		{
			field_Public_EnumPublicSealedvaALBATIQU5vUnique_0 = P_3
		});
		P_1 = 0;
	}

	private static void EndDTDSubsetmetwSessionId(ref int P_0, ref int P_1, ref int P_2, MessageUtils P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	public unsafe static void CreateEndMatchMessage(EnumPublicSealedvaALBATIQU5vUnique endingType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, EnumPublicSealedvaALBATIQU5vUnique, void>)MetadataSectionUsagePatternsgetEventTagSection[num])(ref num, ref num2, ref num3, endingType);
		}
		num2 = 1;
	}

	public unsafe static void CreateStartMatchMessage()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, void>)MetadataSectionUsagePatternsgetEventTagSection[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	static MessageUtils()
	{
		CreatorOwnerSidLinkedSlot();
	}

	private unsafe static void CreatorOwnerSidLinkedSlot()
	{
		MetadataSectionUsagePatternsgetEventTagSection = new IntPtr[3];
		MetadataSectionUsagePatternsgetEventTagSection[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&GetFileDomainMask);
		MetadataSectionUsagePatternsgetEventTagSection[1] = (nint)(delegate*<ref int, ref int, ref int, EnumPublicSealedvaALBATIQU5vUnique, void>)(&EventDescriptorTS);
		MetadataSectionUsagePatternsgetEventTagSection[2] = (nint)(delegate*<ref int, ref int, ref int, MessageUtils, void>)(&EndDTDSubsetmetwSessionId);
	}
}
