using System;
using Il2Cpp;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Utils.Network;

public class HoloNetUtils
{
	private static IntPtr[] DictionaryEnumeratorMultipleUse;

	private static void NumberDecimalDigitsSessionInfo(ref int P_0, ref int P_1, ref int P_2, HoloNetUtils P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void SetLastWriteTimeUtcATTDef(ref int P_0, ref int P_1, ref int P_2, Object1PublicObVoObUnique P_3)
	{
		ObjectPublicDoBoObBoUnique.Method_Public_Static_Void_Object1PublicObVoObUnique_EnumPublicSealedva5v1_0(P_3, (EnumPublicSealedva5v1)1);
		P_1 = 2;
	}

	[getAccessEntriesRestore(1)]
	public unsafe static void SendGlobalMessage(Object1PublicObVoObUnique msg)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, Object1PublicObVoObUnique, void>)DictionaryEnumeratorMultipleUse[num])(ref num, ref num2, ref num3, msg);
		}
		num2 = 0;
	}

	public unsafe HoloNetUtils()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, HoloNetUtils, void>)DictionaryEnumeratorMultipleUse[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 1;
	}

	static HoloNetUtils()
	{
		RangeBgeS();
	}

	private unsafe static void RangeBgeS()
	{
		DictionaryEnumeratorMultipleUse = new IntPtr[2];
		DictionaryEnumeratorMultipleUse[0] = (nint)(delegate*<ref int, ref int, ref int, Object1PublicObVoObUnique, void>)(&SetLastWriteTimeUtcATTDef);
		DictionaryEnumeratorMultipleUse[1] = (nint)(delegate*<ref int, ref int, ref int, HoloNetUtils, void>)(&NumberDecimalDigitsSessionInfo);
	}
}
