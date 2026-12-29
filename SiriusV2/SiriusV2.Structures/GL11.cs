using System;

namespace SiriusV2.Structures;

public class GL11
{
	public static int GL_LINES;

	public static int GL_TRIANGLES;

	public static int GL_QUADS;

	private static IntPtr[] LUIDIsWindowsIdentityFlowSuppressed;

	private static void StartNewCultureAwareRandomizedComparer(ref int P_0, ref int P_1, ref int P_2, GL11 P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	unsafe static GL11()
	{
		getExcludegetIsIn();
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)LUIDIsWindowsIdentityFlowSuppressed[num])(ref num, ref num2, ref num3);
		}
		num2 = 1;
	}

	private static void ResolveTypegetHasProperties(ref int P_0, ref int P_1, ref int P_2)
	{
		GL_LINES = 1;
		GL_TRIANGLES = 4;
		GL_QUADS = 7;
		P_1 = 0;
	}

	public unsafe GL11()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, GL11, void>)LUIDIsWindowsIdentityFlowSuppressed[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private unsafe static void getExcludegetIsIn()
	{
		LUIDIsWindowsIdentityFlowSuppressed = new IntPtr[2];
		LUIDIsWindowsIdentityFlowSuppressed[0] = (nint)(delegate*<ref int, ref int, ref int, GL11, void>)(&StartNewCultureAwareRandomizedComparer);
		LUIDIsWindowsIdentityFlowSuppressed[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ResolveTypegetHasProperties);
	}
}
