using System;
using Il2Cpp;
using Il2CppGameModes.LobbyMode;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Utils.Other;

public class LobbyUtils
{
	private static IntPtr[] NativeCppClassAttributeMetadataImport;

	private static void ActivationDataAccessAllowedCallbackObject(ref int P_0, ref int P_1, ref int P_2, LobbyUtils P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void DefaultDecoderGetGenericParameterConstraints(ref int P_0, ref int P_1, ref int P_2, ObjectPublicStObInObBoBoInObBoObUnique P_3)
	{
		LobbyController.Method_Public_Static_get_LobbyController_PDM_0().Method_Public_Void_ObjectPublicStObInObBoBoInObBoObUnique_0(P_3);
		P_1 = 2;
	}

	public unsafe LobbyUtils()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyUtils, void>)NativeCppClassAttributeMetadataImport[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 1;
	}

	[getAccessEntriesRestore(1)]
	public unsafe static void JoinLobby(ObjectPublicStObInObBoBoInObBoObUnique lobby)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, ObjectPublicStObInObBoBoInObBoObUnique, void>)NativeCppClassAttributeMetadataImport[num])(ref num, ref num2, ref num3, lobby);
		}
		num2 = 0;
	}

	static LobbyUtils()
	{
		WaitAsyncBinaryArrayTypeEnum();
	}

	private unsafe static void WaitAsyncBinaryArrayTypeEnum()
	{
		NativeCppClassAttributeMetadataImport = new IntPtr[2];
		NativeCppClassAttributeMetadataImport[0] = (nint)(delegate*<ref int, ref int, ref int, ObjectPublicStObInObBoBoInObBoObUnique, void>)(&DefaultDecoderGetGenericParameterConstraints);
		NativeCppClassAttributeMetadataImport[1] = (nint)(delegate*<ref int, ref int, ref int, LobbyUtils, void>)(&ActivationDataAccessAllowedCallbackObject);
	}
}
