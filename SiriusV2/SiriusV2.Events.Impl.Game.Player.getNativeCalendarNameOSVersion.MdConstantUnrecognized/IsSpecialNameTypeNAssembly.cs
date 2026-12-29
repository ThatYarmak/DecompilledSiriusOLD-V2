using System;
using System.Runtime.CompilerServices;

namespace SiriusV2.Events.Impl.Game.Player.getNativeCalendarNameOSVersion.MdConstantUnrecognized;

[CompilerGenerated]
[IsSpecialNameTypeNAssembly]
internal sealed class IsSpecialNameTypeNAssembly : Attribute
{
	private static IntPtr[] ChildrenClosedDelegateOnly;

	private static void AllowHexPrefixEndDTDSubset(ref int P_0, ref int P_1, ref int P_2, IsSpecialNameTypeNAssembly P_3)
	{
		((Attribute)P_3)._002Ector();
		P_1 = 1;
	}

	public unsafe IsSpecialNameTypeNAssembly()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, IsSpecialNameTypeNAssembly, void>)ChildrenClosedDelegateOnly[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	static IsSpecialNameTypeNAssembly()
	{
		setRoleMoveTimerToCorrectList();
	}

	private unsafe static void setRoleMoveTimerToCorrectList()
	{
		ChildrenClosedDelegateOnly = new IntPtr[1];
		ChildrenClosedDelegateOnly[0] = (nint)(delegate*<ref int, ref int, ref int, IsSpecialNameTypeNAssembly, void>)(&AllowHexPrefixEndDTDSubset);
	}
}
