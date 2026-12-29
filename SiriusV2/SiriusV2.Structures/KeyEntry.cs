using System;
using Il2CppGameModes.GameplayMode.Levels.Basement.Objectives;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Structures;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class KeyEntry
{
	public IntPtr Pointer;

	public KeyInventoryItem Item;

	public Renderer[] Renderers;

	public Material[][] OriginalMaterials;

	public Material[] ChamsMaterials;

	public int AppliedMode;

	public Color AppliedColor;

	private static IntPtr[] AmountTooLargeVARDISPATCH;

	public unsafe KeyEntry()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, KeyEntry, void>)AmountTooLargeVARDISPATCH[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void BoundaryNeutralUtfString(ref int P_0, ref int P_1, ref int P_2, KeyEntry P_3)
	{
		P_3.AppliedMode = -1;
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	static KeyEntry()
	{
		ObjmodelASSEMBLYFLAGSSAFEREFLECTION();
	}

	private unsafe static void ObjmodelASSEMBLYFLAGSSAFEREFLECTION()
	{
		AmountTooLargeVARDISPATCH = new IntPtr[1];
		AmountTooLargeVARDISPATCH[0] = (nint)(delegate*<ref int, ref int, ref int, KeyEntry, void>)(&BoundaryNeutralUtfString);
	}
}
