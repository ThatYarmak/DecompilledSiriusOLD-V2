using System;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes;
using SiriusV2.Deobfuscator.Extensions.Other;
using SiriusV2.Deobfuscator.Extensions.Players;
using SiriusV2.Functions.World;
using SiriusV2.Imports;

namespace SiriusV2.Functions;

public class InMenu
{
	private static IntPtr[] getRevisionVersionFileDialogPermissionAccess;

	public unsafe static void OnGUI()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 4)
		{
			((delegate*<ref int, ref int, ref int, void>)getRevisionVersionFileDialogPermissionAccess[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	private static void LoaderTokenAppContainerSid(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsCustomWorldEnabled()) ? 1 : 0) * 1 + 2;
		P_0 = num;
	}

	private static void CreateGlobalFunctionsIsHideBySig(ref int P_0, ref int P_1, ref int P_2)
	{
		CustomWorld.ApplyOldValues();
		P_1 = 4;
	}

	private static void cFuncsPortablePdb(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4)
	{
		int num = ((!CGUI.IsNameChangePressed()) ? 1 : 0) * 3 + 5;
		P_0 = num;
	}

	private static void getWindowHeightbodyWithStateAndLocal(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4)
	{
		string nameForChange = CGUI.GetNameForChange();
		P_4 = nameForChange;
		ObjectPublicObStObLi1ObMaLi1BoUnique.Method_Public_Static_get_ObjectPublicObStObLi1ObMaLi1BoUnique_0().field_Public_ObjectPublicObInObBoPlObBoAc1StUnique_0.field_Public_ValueTypePublicSealedObBy_sVoStVoByVoUnique_2 = P_4.Encrypt();
		MenuScenery.Method_Public_Static_get_MenuScenery_PDM_0().lobbyPlayerCharacter.RefreshName();
		P_1 = 0;
	}

	public unsafe InMenu()
	{
		int num = 10;
		int num2 = 10;
		num2 = 10;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, InMenu, void>)getRevisionVersionFileDialogPermissionAccess[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 10;
	}

	private static void SecurityDocumentElementMuiResourceTypeIdStringIntegerIdsSize(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4)
	{
		P_1 = 0;
	}

	private static void getBackgroundColorArgumentAddingDuplicate(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsCustomWorldInLobby()) ? 1 : 0) * 2 + 1;
		P_0 = num;
	}

	public unsafe static void OnUpdate()
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		object obj = default;
		string text = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref string, void>)getRevisionVersionFileDialogPermissionAccess[num])(ref num, ref num2, ref num3, ref obj, ref text);
		}
		num2 = 4;
	}

	private unsafe static void KerbSULogonDES(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4)
	{
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = 78;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[1] ^ 0x98);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[2] ^ 0xA1);
		((short[])P_3)[3] = 76;
		((short[])P_3)[4] = 95;
		((short[])P_3)[5] = 79;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[6] ^ 0xDD);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[7] ^ 0xBA);
		((short[])P_3)[8] = 69;
		((short[])P_3)[9] = 77;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[10] ^ 0xF9);
		((short[])P_3)[11] = 84;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref getIsMetricManifestPath.GenericEqualityComparergetArgCount))[12] ^ 0);
		string text = new string((char[]?)value);
		P_4 = text;
		ObjectPublicObStObLi1ObMaLi1BoUnique.Method_Public_Static_get_ObjectPublicObStObLi1ObMaLi1BoUnique_0().field_Public_ObjectPublicObInObBoPlObBoAc1StUnique_0.field_Public_ValueTypePublicSealedObBy_sVoStVoByVoUnique_2 = P_4.Encrypt();
		MenuScenery.Method_Public_Static_get_MenuScenery_PDM_0().lobbyPlayerCharacter.RefreshName();
		P_1 = 0;
	}

	private static void CreateKeyExchangePercentGroupSeparator(ref int P_0, ref int P_1, ref int P_2)
	{
		CustomWorld.DoCustomWorld();
		P_1 = 4;
	}

	private static void CMSENTRYPOINTFLAGGetChars(ref int P_0, ref int P_1, ref int P_2, InMenu P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	public unsafe static void OnLateUpdate()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)getRevisionVersionFileDialogPermissionAccess[num])(ref num, ref num2, ref num3);
		}
		num2 = 9;
	}

	private static void getPMDesignatorGetLocalVarSigHelper(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4)
	{
		int num = (string.IsNullOrEmpty(CGUI.GetNameForChange()) ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	private static void RemoteOnlyAddHost(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	static InMenu()
	{
		PermissionSetICustomFactory();
	}

	private unsafe static void PermissionSetICustomFactory()
	{
		getRevisionVersionFileDialogPermissionAccess = new IntPtr[11];
		getRevisionVersionFileDialogPermissionAccess[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getBackgroundColorArgumentAddingDuplicate);
		getRevisionVersionFileDialogPermissionAccess[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&LoaderTokenAppContainerSid);
		getRevisionVersionFileDialogPermissionAccess[2] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CreateKeyExchangePercentGroupSeparator);
		getRevisionVersionFileDialogPermissionAccess[3] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CreateGlobalFunctionsIsHideBySig);
		getRevisionVersionFileDialogPermissionAccess[4] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, void>)(&cFuncsPortablePdb);
		getRevisionVersionFileDialogPermissionAccess[5] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, void>)(&getPMDesignatorGetLocalVarSigHelper);
		getRevisionVersionFileDialogPermissionAccess[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, void>)(&getWindowHeightbodyWithStateAndLocal);
		getRevisionVersionFileDialogPermissionAccess[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, void>)(&KerbSULogonDES);
		getRevisionVersionFileDialogPermissionAccess[8] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, void>)(&SecurityDocumentElementMuiResourceTypeIdStringIntegerIdsSize);
		getRevisionVersionFileDialogPermissionAccess[9] = (nint)(delegate*<ref int, ref int, ref int, void>)(&RemoteOnlyAddHost);
		getRevisionVersionFileDialogPermissionAccess[10] = (nint)(delegate*<ref int, ref int, ref int, InMenu, void>)(&CMSENTRYPOINTFLAGGetChars);
	}
}
