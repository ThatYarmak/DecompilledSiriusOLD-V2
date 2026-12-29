using System;
using System.Runtime.InteropServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Imports;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class User32
{
	private static IntPtr[] VisualizerTypeNameRawDefaultValue;

	private static void RuntimeTypeHandleGetGenericMethodDefinition(ref int P_0, ref int P_1, ref int P_2, string P_3, string P_4)
	{
		MessageBoxA(IntPtr.Zero, P_3, P_4, 0u);
		P_1 = 1;
	}

	public unsafe User32()
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, User32, void>)VisualizerTypeNameRawDefaultValue[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 1;
	}

	private static void AmbiguousMatchExceptiongetIsNetFxLegacyManagedDeflateStream(ref int P_0, ref int P_1, ref int P_2, User32 P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	[DllImport("user32.dll")]
	public static extern int MessageBoxA(IntPtr hWnd, [MarshalAs(UnmanagedType.LPStr)] string text, [MarshalAs(UnmanagedType.LPStr)] string title, uint flags);

	public unsafe static void MessageBoxA(string text, string title)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, string, string, void>)VisualizerTypeNameRawDefaultValue[num])(ref num, ref num2, ref num3, text, title);
		}
		num2 = 0;
	}

	static User32()
	{
		RegistryHivegetPrincipal();
	}

	private unsafe static void RegistryHivegetPrincipal()
	{
		VisualizerTypeNameRawDefaultValue = new IntPtr[2];
		VisualizerTypeNameRawDefaultValue[0] = (nint)(delegate*<ref int, ref int, ref int, string, string, void>)(&RuntimeTypeHandleGetGenericMethodDefinition);
		VisualizerTypeNameRawDefaultValue[1] = (nint)(delegate*<ref int, ref int, ref int, User32, void>)(&AmbiguousMatchExceptiongetIsNetFxLegacyManagedDeflateStream);
	}
}
