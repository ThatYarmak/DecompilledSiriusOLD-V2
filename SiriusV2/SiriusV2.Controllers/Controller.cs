using System;

namespace SiriusV2.Controllers;

public abstract class Controller
{
	protected bool Initialized;

	private static IntPtr[] AsyncRenewalAccountDomainGuestsSid;

	protected unsafe Controller()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, Controller, void>)AsyncRenewalAccountDomainGuestsSid[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void KeyFileSecurityRuntime(ref int P_0, ref int P_1, ref int P_2, Controller P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	public abstract void Initialize();

	static Controller()
	{
		BackgroundBlueKey();
	}

	private unsafe static void BackgroundBlueKey()
	{
		AsyncRenewalAccountDomainGuestsSid = new IntPtr[1];
		AsyncRenewalAccountDomainGuestsSid[0] = (nint)(delegate*<ref int, ref int, ref int, Controller, void>)(&KeyFileSecurityRuntime);
	}
}
