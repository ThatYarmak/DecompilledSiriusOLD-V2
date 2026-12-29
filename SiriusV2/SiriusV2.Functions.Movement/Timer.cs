using System;
using SiriusV2.Imports;
using UnityEngine;

namespace SiriusV2.Functions.Movement;

public class Timer
{
	private static bool getAbbreviatedMonthNamesSecuritySerialization;

	private static IntPtr[] PrincipalReadSubTree;

	private static void FormatStubInfoMscorlibDictionaryKeyCollectionDebugView(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 3;
	}

	public unsafe static void DisableTimer()
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)PrincipalReadSubTree[num])(ref num, ref num2, ref num3);
		}
		num2 = 3;
	}

	private static void FindSystemTimeZoneByIdGeoId(ref int P_0, ref int P_1, ref int P_2)
	{
		Time.timeScale = CGUI.GetTimerValue();
		getAbbreviatedMonthNamesSecuritySerialization = true;
		P_1 = 3;
	}

	private static void GetAssemblyNameInstalledUICulture(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!getAbbreviatedMonthNamesSecuritySerialization) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void SerializedStreamHeaderEndGetModules(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (getAbbreviatedMonthNamesSecuritySerialization ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	public unsafe Timer()
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Timer, void>)PrincipalReadSubTree[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 6;
	}

	private static void InternalArrayTypeECreate(ref int P_0, ref int P_1, ref int P_2)
	{
		Time.timeScale = 1f;
		getAbbreviatedMonthNamesSecuritySerialization = false;
		P_1 = 0;
	}

	public unsafe static void EnableTimer()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 3)
		{
			((delegate*<ref int, ref int, ref int, void>)PrincipalReadSubTree[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void AppDomainEvidenceFactoryTYPEFLAGFAGGREGATABLE(ref int P_0, ref int P_1, ref int P_2, Timer P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void AssemblyReferenceSectionGetTerrestrialBranch(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	static Timer()
	{
		KeyDataRangeWorker();
	}

	private unsafe static void KeyDataRangeWorker()
	{
		PrincipalReadSubTree = new IntPtr[7];
		PrincipalReadSubTree[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&GetAssemblyNameInstalledUICulture);
		PrincipalReadSubTree[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&FormatStubInfoMscorlibDictionaryKeyCollectionDebugView);
		PrincipalReadSubTree[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&FindSystemTimeZoneByIdGeoId);
		PrincipalReadSubTree[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SerializedStreamHeaderEndGetModules);
		PrincipalReadSubTree[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AssemblyReferenceSectionGetTerrestrialBranch);
		PrincipalReadSubTree[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&InternalArrayTypeECreate);
		PrincipalReadSubTree[6] = (nint)(delegate*<ref int, ref int, ref int, Timer, void>)(&AppDomainEvidenceFactoryTYPEFLAGFAGGREGATABLE);
	}
}
