using System;
using System.Runtime.CompilerServices;
using SiriusV2.Events.Impl.Game.Player.getNativeCalendarNameOSVersion.MdConstantUnrecognized;

namespace SiriusV2.Information.ContainsKeygetMajor;

[CompilerGenerated]
[IsSpecialNameTypeNAssembly]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
internal sealed class GetPrimeHSTRINGHEADER : Attribute
{
	public readonly byte[] TokenMandatoryPolicyGetKey;

	private static IntPtr[] EventRegistrationTokenVTCARRAY;

	public unsafe GetPrimeHSTRINGHEADER(byte P_0)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, GetPrimeHSTRINGHEADER, byte, void>)EventRegistrationTokenVTCARRAY[num])(ref num, ref num2, ref num3, this, P_0);
		}
		num2 = 0;
	}

	public unsafe GetPrimeHSTRINGHEADER(byte[] P_0)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, GetPrimeHSTRINGHEADER, byte[], void>)EventRegistrationTokenVTCARRAY[num])(ref num, ref num2, ref num3, this, P_0);
		}
		num2 = 1;
	}

	private static void GetCharArrayPageDown(ref int P_0, ref int P_1, ref int P_2, GetPrimeHSTRINGHEADER P_3, byte[] P_4)
	{
		P_3._002Ector();
		P_3.TokenMandatoryPolicyGetKey = P_4;
		P_1 = 0;
	}

	private static void InvalidOperationEnumFailedVersionAttribs(ref int P_0, ref int P_1, ref int P_2, GetPrimeHSTRINGHEADER P_3, byte P_4)
	{
		P_3._002Ector();
		P_3.TokenMandatoryPolicyGetKey = new byte[1] { P_4 };
		P_1 = 1;
	}

	static GetPrimeHSTRINGHEADER()
	{
		AdmingetDeviceClaims();
	}

	private unsafe static void AdmingetDeviceClaims()
	{
		EventRegistrationTokenVTCARRAY = new IntPtr[2];
		EventRegistrationTokenVTCARRAY[0] = (nint)(delegate*<ref int, ref int, ref int, GetPrimeHSTRINGHEADER, byte, void>)(&InvalidOperationEnumFailedVersionAttribs);
		EventRegistrationTokenVTCARRAY[1] = (nint)(delegate*<ref int, ref int, ref int, GetPrimeHSTRINGHEADER, byte[], void>)(&GetCharArrayPageDown);
	}
}
