using System;
using Il2Cpp;
using Il2CppAppControllers;

namespace SiriusV2.Functions.Menu.Unlocker;

public class UnlockTrophies
{
	public static bool IsEnabled;

	private static IntPtr[] AllWindowsAllowWhiteSpaces;

	private static void getNextActivatorGetBits(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		int num = ((!IsEnabled) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void opEqualityPfx(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		IsEnabled = true;
		P_1 = 6;
	}

	private static void GetDeclaredNestedTypeMaximumAge(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		EnumPublicSealedvaROMIMELUHABALUCOBAUnique val = P_3[P_4];
		P_5 = val;
		AppController.Method_Public_Static_get_AppController_PDM_0().field_Public_ObjectPublic56VoObVo93Ob93VoOb93Unique_0.Method_Public_Void_EnumPublicSealedvaROMIMELUHABALUCOBAUnique_0(P_5);
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -2 + 5;
		P_0 = num2;
	}

	private static void partitionerSourceExceptionType(ref int P_0, ref int P_1, ref int P_2, UnlockTrophies P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void AsyncResultPermissionSetEntryFieldId(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -2 + 5;
		P_0 = num;
	}

	public unsafe UnlockTrophies()
	{
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, UnlockTrophies, void>)AllWindowsAllowWhiteSpaces[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 6;
	}

	public unsafe static void Unlock()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] array = default;
		int num4 = default;
		EnumPublicSealedvaROMIMELUHABALUCOBAUnique val = default;
		while (num2 != 6)
		{
			((delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)AllWindowsAllowWhiteSpaces[num])(ref num, ref num2, ref num3, ref array, ref num4, ref val);
		}
		num2 = 0;
	}

	private static void WriteTimeoutNone(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		P_1 = 6;
	}

	private static void InternalEncoderBestFitFallbackFileLoadFrom(ref int P_0, ref int P_1, ref int P_2, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] P_3, ref int P_4, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique P_5)
	{
		EnumPublicSealedvaROMIMELUHABALUCOBAUnique[] values = Enum.GetValues<EnumPublicSealedvaROMIMELUHABALUCOBAUnique>();
		P_3 = values;
		int num = 0;
		P_4 = num;
		P_0 = 4;
	}

	static UnlockTrophies()
	{
		IidParameterIndexRenewal();
	}

	private unsafe static void IidParameterIndexRenewal()
	{
		AllWindowsAllowWhiteSpaces = new IntPtr[7];
		AllWindowsAllowWhiteSpaces[0] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&getNextActivatorGetBits);
		AllWindowsAllowWhiteSpaces[1] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&WriteTimeoutNone);
		AllWindowsAllowWhiteSpaces[2] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&InternalEncoderBestFitFallbackFileLoadFrom);
		AllWindowsAllowWhiteSpaces[3] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&GetDeclaredNestedTypeMaximumAge);
		AllWindowsAllowWhiteSpaces[4] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&AsyncResultPermissionSetEntryFieldId);
		AllWindowsAllowWhiteSpaces[5] = (nint)(delegate*<ref int, ref int, ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique[], ref int, ref EnumPublicSealedvaROMIMELUHABALUCOBAUnique, void>)(&opEqualityPfx);
		AllWindowsAllowWhiteSpaces[6] = (nint)(delegate*<ref int, ref int, ref int, UnlockTrophies, void>)(&partitionerSourceExceptionType);
	}
}
