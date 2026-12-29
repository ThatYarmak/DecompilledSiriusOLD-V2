using System;
using System.Runtime.InteropServices;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Imports;

public class Kernel32
{
	public const uint PROCESS_TERMINATE = 1u;

	private static IntPtr[] RemoveChildCRYPTOIDINFO;

	[DllImport("kernel32.dll")]
	public static extern bool CloseHandle(IntPtr handle);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
	[getAccessEntriesRestore(1)]
	public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	public unsafe Kernel32()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, Kernel32, void>)RemoveChildCRYPTOIDINFO[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void getResourceTypeResourcesDependencyType(ref int P_0, ref int P_1, ref int P_2, Kernel32 P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 1;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, int processId);

	static Kernel32()
	{
		StaticIndexRangePartitionerForIListDispatchException();
	}

	private unsafe static void StaticIndexRangePartitionerForIListDispatchException()
	{
		RemoveChildCRYPTOIDINFO = new IntPtr[1];
		RemoveChildCRYPTOIDINFO[0] = (nint)(delegate*<ref int, ref int, ref int, Kernel32, void>)(&getResourceTypeResourcesDependencyType);
	}
}
