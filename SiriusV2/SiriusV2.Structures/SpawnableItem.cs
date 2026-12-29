using System;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Structures;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public readonly struct SpawnableItem
{
	[CompilerGenerated]
	private readonly string CMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode;

	[CompilerGenerated]
	private readonly int GenericEqualityComparerSafeTypeNameParserHandle;

	private static IntPtr[] BiasReturnValueInline;

	public unsafe string Name
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			string result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, ref SpawnableItem, string>)BiasReturnValueInline[num])(ref num, ref num2, ref num3, ref this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe int Index
	{
		[CompilerGenerated]
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, ref SpawnableItem, int>)BiasReturnValueInline[num])(ref num, ref num2, ref num3, ref this);
			}
			num2 = 1;
			return result;
		}
	}

	public unsafe SpawnableItem(string name, int index)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref SpawnableItem, string, int, void>)BiasReturnValueInline[num])(ref num, ref num2, ref num3, ref obj, ref this, name, index);
		}
		num2 = 2;
	}

	private unsafe static void ReflectionPermissionCMSUSAGEPATTERNSCOPEMASK(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref SpawnableItem P_4, string P_5, int P_6)
	{
		string cMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode;
		if (!string.IsNullOrWhiteSpace(P_5))
		{
			cMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode = P_5;
		}
		else
		{
			object obj;
			object value = (obj = new char[7]);
			P_3 = obj;
			((short[])P_3)[0] = 85;
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref EventLogClassicgetDynamicDirectory.FindIndexgetInfrastructure))[1] ^ 0xCC);
			((short[])P_3)[2] = 107;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref EventLogClassicgetDynamicDirectory.FindIndexgetInfrastructure))[3] ^ 0xB1);
			((short[])P_3)[4] = 111;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref EventLogClassicgetDynamicDirectory.FindIndexgetInfrastructure))[5] ^ 0xBB);
			((short[])P_3)[6] = 110;
			cMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode = new string((char[]?)value);
		}
		P_4.CMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode = cMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode;
		P_4.GenericEqualityComparerSafeTypeNameParserHandle = P_6;
		P_1 = 0;
	}

	private static string FUNCFLAGFREQUESTEDITSafeHashHandle(ref int P_0, ref int P_1, ref int P_2, ref SpawnableItem P_3)
	{
		string result = P_3.CMSSECTIONIDASSEMBLYREQUESTSECTIONgetMode;
		P_1 = 2;
		return result;
	}

	private static int IAPPIDAUTHORITYAREREFERENCESEQUALFLAGIGNOREVERSIONAddXmlAttribute(ref int P_0, ref int P_1, ref int P_2, ref SpawnableItem P_3)
	{
		int result = P_3.GenericEqualityComparerSafeTypeNameParserHandle;
		P_1 = 0;
		return result;
	}

	static SpawnableItem()
	{
		getRequiredContractObjectDisposedRegKeyClosed();
	}

	private unsafe static void getRequiredContractObjectDisposedRegKeyClosed()
	{
		BiasReturnValueInline = new IntPtr[3];
		BiasReturnValueInline[0] = (nint)(delegate*<ref int, ref int, ref int, ref SpawnableItem, string>)(&FUNCFLAGFREQUESTEDITSafeHashHandle);
		BiasReturnValueInline[1] = (nint)(delegate*<ref int, ref int, ref int, ref SpawnableItem, int>)(&IAPPIDAUTHORITYAREREFERENCESEQUALFLAGIGNOREVERSIONAddXmlAttribute);
		BiasReturnValueInline[2] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref SpawnableItem, string, int, void>)(&ReflectionPermissionCMSUSAGEPATTERNSCOPEMASK);
	}
}
