using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public abstract class Event
{
	[CompilerGenerated]
	private MethodInfo SubjectDriveFormat;

	[CompilerGenerated]
	private object NoContextDefineUnmanagedResource;

	[CompilerGenerated]
	private object[] IsAmbiguousTimeRegisterWellKnownServiceType;

	[CompilerGenerated]
	private bool WriteArraysetBinder;

	[CompilerGenerated]
	private EventPhase ImpersonationQueryResultGenerateGuidForType;

	private static IntPtr[] GetMethodFromDocumentPositionGetDocuments;

	public unsafe MethodInfo Method
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			MethodInfo result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, MethodInfo>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
		[CompilerGenerated]
		internal set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, Event, MethodInfo, void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	public unsafe object Instance
	{
		[CompilerGenerated]
		get
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			object result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, object>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 2;
			return result;
		}
		[CompilerGenerated]
		internal set
		{
			int num = 3;
			int num2 = 3;
			num2 = 3;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, Event, object, void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 3;
		}
	}

	public unsafe object[] Arguments
	{
		[CompilerGenerated]
		get
		{
			int num = 4;
			int num2 = 4;
			num2 = 4;
			object[] result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, object[]>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 4;
			return result;
		}
		[CompilerGenerated]
		internal set
		{
			int num = 5;
			int num2 = 5;
			num2 = 5;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, Event, object[], void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 5;
		}
	}

	public unsafe bool OriginalCalled
	{
		[CompilerGenerated]
		get
		{
			int num = 6;
			int num2 = 6;
			num2 = 6;
			bool result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, bool>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 6;
			return result;
		}
		[CompilerGenerated]
		internal set
		{
			int num = 7;
			int num2 = 7;
			num2 = 7;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, Event, bool, void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 7;
		}
	}

	public unsafe EventPhase Phase
	{
		[CompilerGenerated]
		get
		{
			int num = 8;
			int num2 = 8;
			num2 = 8;
			EventPhase result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, EventPhase>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 8;
			return result;
		}
		[CompilerGenerated]
		internal set
		{
			int num = 9;
			int num2 = 9;
			num2 = 9;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, Event, EventPhase, void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 9;
		}
	}

	public unsafe bool IsPre
	{
		get
		{
			int num = 10;
			int num2 = 10;
			num2 = 10;
			bool result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, bool>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 10;
			return result;
		}
	}

	public unsafe bool IsPost
	{
		get
		{
			int num = 11;
			int num2 = 11;
			num2 = 11;
			bool result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, Event, bool>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 11;
			return result;
		}
	}

	public unsafe void SetArgument<[GetPrimeHSTRINGHEADER(2)] T>(int index, T value)
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int[] array = new int[14];
		array[7] = 1;
		array[3] = 2;
		array[8] = 3;
		array[9] = 4;
		array[11] = 5;
		array[13] = 6;
		while (num2 != 0)
		{
			switch (array[num + 0])
			{
			default:
			{
				int num3 = ((Arguments != null) ? 1 : 0) * 5 + 3;
				num = num3;
				break;
			}
			case 2:
			{
				object obj;
				object value3 = (obj = new char[28]);
				((short[])obj)[0] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[0] ^ 0xC0);
				((short[])obj)[1] = 114;
				((short[])obj)[2] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[2] ^ 0xA);
				((short[])obj)[3] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[3] ^ 0xA6);
				((short[])obj)[4] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[4] ^ 0x41);
				((short[])obj)[5] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[5] ^ 0x73);
				((short[])obj)[6] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[6] ^ 0x2E);
				((short[])obj)[7] = 116;
				((short[])obj)[8] = 115;
				((short[])obj)[9] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[9] ^ 0xF1);
				((short[])obj)[10] = 97;
				((short[])obj)[11] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[11] ^ 0x94);
				((short[])obj)[12] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[12] ^ 0x8B);
				((short[])obj)[13] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[13] ^ 0xAB);
				((short[])obj)[14] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[14] ^ 0x9A);
				((short[])obj)[15] = 111;
				((short[])obj)[16] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[16] ^ 0xAB);
				((short[])obj)[17] = 32;
				((short[])obj)[18] = 97;
				((short[])obj)[19] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[19] ^ 0xF3);
				((short[])obj)[20] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[20] ^ 0xC8);
				((short[])obj)[21] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[21] ^ 0x7B);
				((short[])obj)[22] = 108;
				((short[])obj)[23] = 97;
				((short[])obj)[24] = 98;
				((short[])obj)[25] = 108;
				((short[])obj)[26] = 101;
				((short[])obj)[27] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitcherChannelURI.KoreanCalendargetPermissionSetName))[27] ^ 0xC);
				throw new InvalidOperationException(new string((char[]?)value3));
			}
			case 3:
			{
				int num3 = ((index < 0) ? 1 : 0) * 2 + 9;
				num = num3;
				break;
			}
			case 4:
			{
				int num3 = ((index < Arguments.Length) ? 1 : 0) * 2 + 11;
				num = num3;
				break;
			}
			case 5:
			{
				object obj;
				object value2 = (obj = new char[5]);
				((short[])obj)[0] = 105;
				((short[])obj)[1] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFormat.getIsNotSerializedDefineLPArray))[1] ^ 0xAE);
				((short[])obj)[2] = 100;
				((short[])obj)[3] = 101;
				((short[])obj)[4] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFormat.getIsNotSerializedDefineLPArray))[4] ^ 0x26);
				throw new ArgumentOutOfRangeException(new string((char[]?)value2));
			}
			case 6:
				Arguments[index] = value;
				num2 = 0;
				break;
			case 0:
				return;
			}
		}
		num2 = 7;
	}

	private static void ArraySortHelperEmptyStruct(ref int P_0, ref int P_1, ref int P_2, Event P_3, bool P_4)
	{
		P_3.WriteArraysetBinder = P_4;
		P_1 = 0;
	}

	private static void EndInvokegetIsInherited(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void AccessControlActionsOpCodeType(ref int P_0, ref int P_1, ref int P_2, Event P_3, object[] P_4)
	{
		P_3.IsAmbiguousTimeRegisterWellKnownServiceType = P_4;
		P_1 = 0;
	}

	private static bool ExportedTypesTokenIsAppContainer(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		bool result = P_3.WriteArraysetBinder;
		P_1 = 0;
		return result;
	}

	protected unsafe Event()
	{
		int num = 12;
		int num2 = 12;
		num2 = 12;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Event, void>)GetMethodFromDocumentPositionGetDocuments[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 12;
	}

	private static bool ToBooleanMCMkeys(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		bool result = P_3.Phase == EventPhase.Pre;
		P_1 = 0;
		return result;
	}

	public unsafe T GetArgument<[GetPrimeHSTRINGHEADER(2)] T>(int index)
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int[] array = new int[14];
		array[7] = 1;
		array[3] = 2;
		array[8] = 3;
		array[9] = 4;
		array[11] = 5;
		array[13] = 6;
		T result = default;
		while (true)
		{
			if (num2 == 0)
			{
				num2 = 7;
				break;
			}
			switch (array[num + 0])
			{
			default:
			{
				int num3 = ((Arguments != null) ? 1 : 0) * 5 + 3;
				num = num3;
				continue;
			}
			case 2:
			{
				object obj;
				object value2 = (obj = new char[28]);
				((short[])obj)[0] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[0] ^ 0x88);
				((short[])obj)[1] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[1] ^ 0);
				((short[])obj)[2] = 103;
				((short[])obj)[3] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[3] ^ 0x6E);
				((short[])obj)[4] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[4] ^ 0xCB);
				((short[])obj)[5] = 101;
				((short[])obj)[6] = 110;
				((short[])obj)[7] = 116;
				((short[])obj)[8] = 115;
				((short[])obj)[9] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[9] ^ 0xA1);
				((short[])obj)[10] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[10] ^ 0xDB);
				((short[])obj)[11] = 114;
				((short[])obj)[12] = 101;
				((short[])obj)[13] = 32;
				((short[])obj)[14] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[14] ^ 0x75);
				((short[])obj)[15] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[15] ^ 0xC6);
				((short[])obj)[16] = 116;
				((short[])obj)[17] = 32;
				((short[])obj)[18] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[18] ^ 0xC5);
				((short[])obj)[19] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[19] ^ 0xE4);
				((short[])obj)[20] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[20] ^ 0xA9);
				((short[])obj)[21] = 105;
				((short[])obj)[22] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[22] ^ 0x77);
				((short[])obj)[23] = 97;
				((short[])obj)[24] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[24] ^ 0x15);
				((short[])obj)[25] = 108;
				((short[])obj)[26] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[26] ^ 0x71);
				((short[])obj)[27] = (short)(((byte*)Unsafe.AsPointer(ref ERRORREFTOINVALIDASSEMBLYgetProgId.SymmetricAlgorithmJmp))[27] ^ 0x56);
				throw new InvalidOperationException(new string((char[]?)value2));
			}
			case 3:
			{
				int num3 = ((index < 0) ? 1 : 0) * 2 + 9;
				num = num3;
				continue;
			}
			case 4:
			{
				int num3 = ((index < Arguments.Length) ? 1 : 0) * 2 + 11;
				num = num3;
				continue;
			}
			case 5:
			{
				object obj;
				object value = (obj = new char[5]);
				((short[])obj)[0] = 105;
				((short[])obj)[1] = (short)(((byte*)Unsafe.AsPointer(ref ArraygetTimeSeparator.removeAssemblyLoadNoFlags))[1] ^ 0xB7);
				((short[])obj)[2] = 100;
				((short[])obj)[3] = (short)(((byte*)Unsafe.AsPointer(ref ArraygetTimeSeparator.removeAssemblyLoadNoFlags))[3] ^ 0x93);
				((short[])obj)[4] = 120;
				throw new ArgumentOutOfRangeException(new string((char[]?)value));
			}
			case 6:
			{
				T val = (T)Arguments[index];
				num2 = 0;
				result = val;
				continue;
			}
			case 0:
				break;
			}
			break;
		}
		return result;
	}

	private static object SubstringEqualsgetLength(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		object result = P_3.NoContextDefineUnmanagedResource;
		P_1 = 0;
		return result;
	}

	private static bool PaddingHelpersInsertAce(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		bool result = P_3.Phase == EventPhase.Post;
		P_1 = 0;
		return result;
	}

	private static object[] IIDENTITYAUTHORITYDOESDEFINITIONMATCHREFERENCEFLAGEXACTMATCHREQUIREDReadDouble(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		object[] result = P_3.IsAmbiguousTimeRegisterWellKnownServiceType;
		P_1 = 0;
		return result;
	}

	private static void IsDynamicGetDirectoryRoot(ref int P_0, ref int P_1, ref int P_2, Event P_3, MethodInfo P_4)
	{
		P_3.SubjectDriveFormat = P_4;
		P_1 = 0;
	}

	private static void ISTOREENUMASSEMBLIESFLAGMATCHSERVICINGRsaKeyExchange(ref int P_0, ref int P_1, ref int P_2, Event P_3, EventPhase P_4)
	{
		P_3.ImpersonationQueryResultGenerateGuidForType = P_4;
		P_1 = 0;
	}

	private static MethodInfo getMaxDegreeOfParallelismDXDSN(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		MethodInfo result = P_3.SubjectDriveFormat;
		P_1 = 2;
		return result;
	}

	private static EventPhase getCategoryMembershipDataWindowsUserClaim(ref int P_0, ref int P_1, ref int P_2, Event P_3)
	{
		EventPhase result = P_3.ImpersonationQueryResultGenerateGuidForType;
		P_1 = 0;
		return result;
	}

	private static void CreateDefaultTypeInfoCLRIReferenceImpl(ref int P_0, ref int P_1, ref int P_2, Event P_3, object P_4)
	{
		P_3.NoContextDefineUnmanagedResource = P_4;
		P_1 = 0;
	}

	static Event()
	{
		CompatibilityFlagEncodedStringSize();
	}

	private unsafe static void CompatibilityFlagEncodedStringSize()
	{
		GetMethodFromDocumentPositionGetDocuments = new IntPtr[13];
		GetMethodFromDocumentPositionGetDocuments[0] = (nint)(delegate*<ref int, ref int, ref int, Event, MethodInfo>)(&getMaxDegreeOfParallelismDXDSN);
		GetMethodFromDocumentPositionGetDocuments[1] = (nint)(delegate*<ref int, ref int, ref int, Event, MethodInfo, void>)(&IsDynamicGetDirectoryRoot);
		GetMethodFromDocumentPositionGetDocuments[2] = (nint)(delegate*<ref int, ref int, ref int, Event, object>)(&SubstringEqualsgetLength);
		GetMethodFromDocumentPositionGetDocuments[3] = (nint)(delegate*<ref int, ref int, ref int, Event, object, void>)(&CreateDefaultTypeInfoCLRIReferenceImpl);
		GetMethodFromDocumentPositionGetDocuments[4] = (nint)(delegate*<ref int, ref int, ref int, Event, object[]>)(&IIDENTITYAUTHORITYDOESDEFINITIONMATCHREFERENCEFLAGEXACTMATCHREQUIREDReadDouble);
		GetMethodFromDocumentPositionGetDocuments[5] = (nint)(delegate*<ref int, ref int, ref int, Event, object[], void>)(&AccessControlActionsOpCodeType);
		GetMethodFromDocumentPositionGetDocuments[6] = (nint)(delegate*<ref int, ref int, ref int, Event, bool>)(&ExportedTypesTokenIsAppContainer);
		GetMethodFromDocumentPositionGetDocuments[7] = (nint)(delegate*<ref int, ref int, ref int, Event, bool, void>)(&ArraySortHelperEmptyStruct);
		GetMethodFromDocumentPositionGetDocuments[8] = (nint)(delegate*<ref int, ref int, ref int, Event, EventPhase>)(&getCategoryMembershipDataWindowsUserClaim);
		GetMethodFromDocumentPositionGetDocuments[9] = (nint)(delegate*<ref int, ref int, ref int, Event, EventPhase, void>)(&ISTOREENUMASSEMBLIESFLAGMATCHSERVICINGRsaKeyExchange);
		GetMethodFromDocumentPositionGetDocuments[10] = (nint)(delegate*<ref int, ref int, ref int, Event, bool>)(&ToBooleanMCMkeys);
		GetMethodFromDocumentPositionGetDocuments[11] = (nint)(delegate*<ref int, ref int, ref int, Event, bool>)(&PaddingHelpersInsertAce);
		GetMethodFromDocumentPositionGetDocuments[12] = (nint)(delegate*<ref int, ref int, ref int, Event, void>)(&EndInvokegetIsInherited);
	}
}
