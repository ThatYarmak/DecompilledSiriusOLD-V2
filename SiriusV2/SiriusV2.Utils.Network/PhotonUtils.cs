using System;
using Il2Cpp;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Utils.Network;

public class PhotonUtils
{
	private static IntPtr[] INVOCATIONFLAGSISCTORMCMkeys;

	public unsafe PhotonUtils()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PhotonUtils, void>)INVOCATIONFLAGSISCTORMCMkeys[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 2;
	}

	private static void PortableExecutableKindsISTOREBINDREFERENCETOASSEMBLYFLAGFORCELIBRARYSEMANTICS(ref int P_0, ref int P_1, ref int P_2)
	{
		SetHost(ObjectPublicAbstractSealedObInObSeBoObSiDoSiBoUnique.Method_Public_Static_get_ObjectPublicObInBoStBoHaStObInHaUnique_0());
		P_1 = 0;
	}

	public unsafe static void SetMeHost()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)INVOCATIONFLAGSISCTORMCMkeys[num])(ref num, ref num2, ref num3);
		}
		num2 = 1;
	}

	[getAccessEntriesRestore(1)]
	public unsafe static void SetHost(ObjectPublicObInBoStBoHaStObInHaUnique photonPlayer)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, ObjectPublicObInBoStBoHaStObInHaUnique, void>)INVOCATIONFLAGSISCTORMCMkeys[num])(ref num, ref num2, ref num3, photonPlayer);
		}
		num2 = 0;
	}

	private static void SkipSizeAssumeNegative(ref int P_0, ref int P_1, ref int P_2, ObjectPublicObInBoStBoHaStObInHaUnique P_3)
	{
		ObjectPublicAbstractSealedObInObSeBoObSiDoSiBoUnique.Method_Public_Static_Boolean_ObjectPublicObInBoStBoHaStObInHaUnique_PDM_1(P_3);
		P_1 = 2;
	}

	private static void GetIndexedPropertybodyWithState(ref int P_0, ref int P_1, ref int P_2, PhotonUtils P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	static PhotonUtils()
	{
		PrepareMethodsetXML();
	}

	private unsafe static void PrepareMethodsetXML()
	{
		INVOCATIONFLAGSISCTORMCMkeys = new IntPtr[3];
		INVOCATIONFLAGSISCTORMCMkeys[0] = (nint)(delegate*<ref int, ref int, ref int, ObjectPublicObInBoStBoHaStObInHaUnique, void>)(&SkipSizeAssumeNegative);
		INVOCATIONFLAGSISCTORMCMkeys[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&PortableExecutableKindsISTOREBINDREFERENCETOASSEMBLYFLAGFORCELIBRARYSEMANTICS);
		INVOCATIONFLAGSISCTORMCMkeys[2] = (nint)(delegate*<ref int, ref int, ref int, PhotonUtils, void>)(&GetIndexedPropertybodyWithState);
	}
}
