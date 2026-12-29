using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Events.Impl.Game.Player.DictionaryKeyEnumeratorIsolatedStorage;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
internal readonly struct GetPropertiesForNewContextContinueWhenAny
{
	public readonly RifleInventoryItem GetFieldOffsetQUOTALIMITS;

	public readonly Vector3 DateTimeArrayEndfilter;

	public readonly Vector3 ParsingInfoWindowsUserClaim;

	public readonly Vector3 TimeoutgetCOMRedirectionSection;

	public readonly Vector3 EverythingGetILAsByteArray;

	public readonly float SerializationObjectManagerIsBrowserDisplay;

	public readonly string InlineTypeFUNCFLAGFSOURCE;

	public readonly int ISoapXsdNotify;

	public readonly float GetVariablesLocalizedResources;

	private static IntPtr[] MergeLogicLocalSid;

	public unsafe GetPropertiesForNewContextContinueWhenAny(RifleInventoryItem rifle, Vector3 origin, Vector3 direction, Vector3 rawVector1, Vector3 rawVector2, float rawFloat, string methodName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, ref GetPropertiesForNewContextContinueWhenAny, RifleInventoryItem, Vector3, Vector3, Vector3, Vector3, float, string, void>)MergeLogicLocalSid[num])(ref num, ref num2, ref num3, ref this, rifle, origin, direction, rawVector1, rawVector2, rawFloat, methodName);
		}
		num2 = 0;
	}

	private static void ObjectComparerCommonPrograms(ref int P_0, ref int P_1, ref int P_2, ref GetPropertiesForNewContextContinueWhenAny P_3, RifleInventoryItem P_4, Vector3 P_5, Vector3 P_6, Vector3 P_7, Vector3 P_8, float P_9, string P_10)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		P_3.GetFieldOffsetQUOTALIMITS = P_4;
		P_3.DateTimeArrayEndfilter = P_5;
		P_3.ParsingInfoWindowsUserClaim = P_6;
		P_3.TimeoutgetCOMRedirectionSection = P_7;
		P_3.EverythingGetILAsByteArray = P_8;
		P_3.SerializationObjectManagerIsBrowserDisplay = P_9;
		P_3.InlineTypeFUNCFLAGFSOURCE = P_10 ?? string.Empty;
		P_3.ISoapXsdNotify = Time.frameCount;
		P_3.GetVariablesLocalizedResources = Time.time;
		P_1 = 1;
	}

	static GetPropertiesForNewContextContinueWhenAny()
	{
		setXmlElementNameAllMembershipCondition();
	}

	private unsafe static void setXmlElementNameAllMembershipCondition()
	{
		MergeLogicLocalSid = new IntPtr[1];
		MergeLogicLocalSid[0] = (nint)(delegate*<ref int, ref int, ref int, ref GetPropertiesForNewContextContinueWhenAny, RifleInventoryItem, Vector3, Vector3, Vector3, Vector3, float, string, void>)(&ObjectComparerCommonPrograms);
	}
}
