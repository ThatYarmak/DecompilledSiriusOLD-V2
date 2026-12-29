using System;
using System.Runtime.InteropServices;

namespace SiriusV2.Imports;

public class NtDll
{
	private static IntPtr[] RegionInfoMarshalByRefObject;

	public unsafe NtDll()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, NtDll, void>)RegionInfoMarshalByRefObject[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	[DllImport("ntdll.dll")]
	public static extern int NtTerminateProcess(IntPtr processHandle, int exitStatus);

	private static void QueueSegmentGetPrimaryInteropAssembly(ref int P_0, ref int P_1, ref int P_2, NtDll P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 2;
	}

	static NtDll()
	{
		DefineMethodOverrideIVector();
	}

	private unsafe static void DefineMethodOverrideIVector()
	{
		RegionInfoMarshalByRefObject = new IntPtr[1];
		RegionInfoMarshalByRefObject[0] = (nint)(delegate*<ref int, ref int, ref int, NtDll, void>)(&QueueSegmentGetPrimaryInteropAssembly);
	}
}
