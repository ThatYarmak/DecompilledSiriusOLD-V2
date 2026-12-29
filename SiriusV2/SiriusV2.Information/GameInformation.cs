using System;

namespace SiriusV2.Information;

public class GameInformation
{
	public static int NicknameMaxLength1;

	public static int NicknameMaxLength2;

	private static IntPtr[] AssemblyLoadEventHandlerXDistinguishedName;

	public unsafe GameInformation()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, GameInformation, void>)AssemblyLoadEventHandlerXDistinguishedName[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void InstancesInterfaceTypeAttribute(ref int P_0, ref int P_1, ref int P_2, GameInformation P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 1;
	}

	static GameInformation()
	{
		RecursiveSAKA();
	}

	private unsafe static void RecursiveSAKA()
	{
		AssemblyLoadEventHandlerXDistinguishedName = new IntPtr[1];
		AssemblyLoadEventHandlerXDistinguishedName[0] = (nint)(delegate*<ref int, ref int, ref int, GameInformation, void>)(&InstancesInterfaceTypeAttribute);
	}
}
