using System;
using Il2CppGameModes.Shared.Models.Customization;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Information;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class PlayerInformation
{
	public static Tuple<CustomizationItemInfo, bool>[] Skins;

	public static Tuple<CustomizationEmotionsInfo, bool>[] Emotions;

	public static Tuple<CustomizationPerkInfo, bool>[] Perks;

	private static IntPtr[] GetPartitionsIdentityHolder;

	public unsafe static void GetInventoryItems()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, void>)GetPartitionsIdentityHolder[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	public unsafe PlayerInformation()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PlayerInformation, void>)GetPartitionsIdentityHolder[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 1;
	}

	private static void UIntArrayEtwSelfDescribingEventFormat(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 1;
	}

	private static void setTwoDigitYearMaxAudit(ref int P_0, ref int P_1, ref int P_2, PlayerInformation P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	static PlayerInformation()
	{
		ToDateTimeDeploymentMetadataEntry();
	}

	private unsafe static void ToDateTimeDeploymentMetadataEntry()
	{
		GetPartitionsIdentityHolder = new IntPtr[2];
		GetPartitionsIdentityHolder[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&UIntArrayEtwSelfDescribingEventFormat);
		GetPartitionsIdentityHolder[1] = (nint)(delegate*<ref int, ref int, ref int, PlayerInformation, void>)(&setTwoDigitYearMaxAudit);
	}
}
