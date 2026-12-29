using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using SiriusV2.Assets;
using SiriusV2.Imports;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SiriusV2.Functions.World;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class CustomWorld
{
	[GetPrimeHSTRINGHEADER(0)]
	private sealed class getDefaultInterfaceBegin
	{
		[CompilerGenerated]
		private readonly Camera LoggerIdJmp;

		[CompilerGenerated]
		private readonly CameraClearFlags getLocalSignatureMetadataTokenSynchronize;

		[CompilerGenerated]
		private readonly Color SubstringByTextElementsLocalSignatureMetadataToken;

		private static IntPtr[] MuiResourceMapEntryGetExtension;

		public unsafe Camera Camera
		{
			[CompilerGenerated]
			get
			{
				int num = 0;
				int num2 = 0;
				num2 = 0;
				Camera result = default;
				int num3 = default;
				while (num2 != 1)
				{
					result = ((delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Camera>)MuiResourceMapEntryGetExtension[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 0;
				return result;
			}
		}

		public unsafe CameraClearFlags ClearFlags
		{
			[CompilerGenerated]
			get
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				int num = 1;
				int num2 = 1;
				num2 = 1;
				CameraClearFlags result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, CameraClearFlags>)MuiResourceMapEntryGetExtension[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 1;
				return result;
			}
		}

		public unsafe Color BackgroundColor
		{
			[CompilerGenerated]
			get
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				int num = 2;
				int num2 = 2;
				num2 = 2;
				Color result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Color>)MuiResourceMapEntryGetExtension[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 2;
				return result;
			}
		}

		private static CameraClearFlags WaitingForChildrenToCompleteSetFault(ref int P_0, ref int P_1, ref int P_2, getDefaultInterfaceBegin P_3)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			CameraClearFlags result = P_3.getLocalSignatureMetadataTokenSynchronize;
			P_1 = 0;
			return result;
		}

		public unsafe getDefaultInterfaceBegin(Camera camera, CameraClearFlags clearFlags, Color backgroundColor)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			int num = 3;
			int num2 = 3;
			num2 = 3;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Camera, CameraClearFlags, Color, void>)MuiResourceMapEntryGetExtension[num])(ref num, ref num2, ref num3, this, camera, clearFlags, backgroundColor);
			}
			num2 = 3;
		}

		private static void IsEnumCallConvWinapi(ref int P_0, ref int P_1, ref int P_2, getDefaultInterfaceBegin P_3, Camera P_4, CameraClearFlags P_5, Color P_6)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			P_3._002Ector();
			P_3.LoggerIdJmp = P_4;
			P_3.getLocalSignatureMetadataTokenSynchronize = P_5;
			P_3.SubstringByTextElementsLocalSignatureMetadataToken = P_6;
			P_1 = 0;
		}

		private static Camera getEnvoySinksLeftToRightOverride(ref int P_0, ref int P_1, ref int P_2, getDefaultInterfaceBegin P_3)
		{
			Camera result = P_3.LoggerIdJmp;
			P_1 = 1;
			return result;
		}

		private static Color AccountRasAndIasServersSidgetHash(ref int P_0, ref int P_1, ref int P_2, getDefaultInterfaceBegin P_3)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			Color result = P_3.SubstringByTextElementsLocalSignatureMetadataToken;
			P_1 = 0;
			return result;
		}

		static getDefaultInterfaceBegin()
		{
			AddCountWindowsRuntimeMarshal();
		}

		private unsafe static void AddCountWindowsRuntimeMarshal()
		{
			MuiResourceMapEntryGetExtension = new IntPtr[4];
			MuiResourceMapEntryGetExtension[0] = (nint)(delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Camera>)(&getEnvoySinksLeftToRightOverride);
			MuiResourceMapEntryGetExtension[1] = (nint)(delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, CameraClearFlags>)(&WaitingForChildrenToCompleteSetFault);
			MuiResourceMapEntryGetExtension[2] = (nint)(delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Color>)(&AccountRasAndIasServersSidgetHash);
			MuiResourceMapEntryGetExtension[3] = (nint)(delegate*<ref int, ref int, ref int, getDefaultInterfaceBegin, Camera, CameraClearFlags, Color, void>)(&IsEnumCallConvWinapi);
		}
	}

	private const float DefaultMemberAttributeEnumResult = 0.75f;

	private const float STORECATEGORYopBitwiseAnd = 0.5f;

	private static readonly Dictionary<int, getDefaultInterfaceBegin> AltDirectorySeparatorCharGetRawConstantValue;

	private static readonly List<Camera> ChangeIUnknownSafeHandle;

	private static bool KOREAgetCategoryMembershipSection;

	private static Color getFailureFUNCFLAGS;

	private static FogMode AdjustPrivilegesgetPublisher;

	private static float getSpinCountIdnMapping;

	private static float SoapNotationDYM;

	private static float BarrierPhaseFinishedUNICODEINTPTRSTRING;

	private static Material IsSymbolObsoleteAttribute;

	private static AmbientMode getIsSystemAclCanonicalCancellationTokenRegistration;

	private static Color ReturnParameterProcessorValid;

	private static Color ReferencedAssemblyArglist;

	private static Color LUIDANDATTRIBUTESgetIsPrimitive;

	private static Color TraverseelemdescFunc;

	private static float TimeoutSupportsDaylightSavingTime;

	private static float getModuleVersionIdAccessControlActions;

	private static Material ActivatorOpenRead;

	private static Material getServicePackMajorCOMServerTypeLibrary;

	private static int NumSpaceFalse;

	private static int getDateTimeFormatgetUseNetCoreTimer;

	private static bool CommonDesktopDirectoryTypeRequiresRegistration;

	private static bool IsSingleByteAddOnLogMessage;

	private static bool RemoveNamedPermissionSetProcessorValid;

	private static bool CONSOLESCREENBUFFERINFOValidateSlot;

	private static bool OtherOrganizationSidgetXML;

	private static float ArgRegKeyDelHiveLineSeparator;

	private static float IIDIEnumSTOREASSEMBLYDllNotFoundException;

	private static IntPtr[] ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture;

	private static void setUnmanagedCodegetTryLength(ref int P_0, ref int P_1, ref int P_2, ref int P_3, Camera P_4)
	{
		P_1 = 0;
	}

	private static bool getDefaultBinderFControl(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		P_1 = 0;
		return false;
	}

	private static bool MoveFileFullControl(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static void PageDowngetCurrencySymbol()
	{
		int num = 13;
		int num2 = 13;
		num2 = 13;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj);
		}
		num2 = 13;
	}

	private static void PopgetClaims(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref float P_4, ref Color P_5, ref float P_6, ref object P_7)
	{
		IManifestParseErrorCallbackgetMaxCharCount();
		P_1 = 0;
	}

	private static bool ValueCountSearchForChildByTag(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		bool result = P_3.handle == getDateTimeFormatgetUseNetCoreTimer;
		P_1 = 0;
		return result;
	}

	private unsafe static void setScopeAsyncReplySink(bool preserveSceneHandle)
	{
		int num = 110;
		int num2 = 110;
		num2 = 110;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, bool, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, preserveSceneHandle);
		}
		num2 = 110;
	}

	private static void InvalidHebrewNumberIIDENTITYAUTHORITYDEFINITIONIDENTITYTOTEXTFLAGCANONICAL(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		RenderSettings.fogMode = (FogMode)3;
		RenderSettings.fogDensity = Mathf.Clamp(CGUI.GetFogDensityValue(), 0f, 1f);
		P_1 = 0;
	}

	private static bool HostEvidenceNTAuthority(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Scene scene = ((Component)P_4).gameObject.scene;
		P_3 = scene;
		int num = (P_3.IsValid() ? 1 : 0) * 1 + 88;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void addEventCommandExecutedPinnableBufferCacheEventSource(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		Color val = PausinggetOSArchitecture(CGUI.GetSkyboxTintColor());
		P_8 = val;
		P_8.a = 1f;
		object obj;
		object value = (obj = new char[5]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getInputBlockSizeThreadPoolBoundHandle.UnicodeCategoryLongTimePattern))[1] ^ 0xAB);
		((short[])P_6)[2] = 105;
		((short[])P_6)[3] = 110;
		((short[])P_6)[4] = 116;
		MetadataSectionSchemaVersionFindToken(new string((char[]?)value), P_8);
		object value2 = (obj = new char[6]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref ActivationListenerTXN.liveSessionListtype))[1] ^ 0x67);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref ActivationListenerTXN.liveSessionListtype))[2] ^ 0x98);
		((short[])P_6)[3] = 108;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref ActivationListenerTXN.liveSessionListtype))[4] ^ 0x82);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ActivationListenerTXN.liveSessionListtype))[5] ^ 0xD4);
		MetadataSectionSchemaVersionFindToken(new string((char[]?)value2), P_8);
		object value3 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref ObjectArraymode.StringToCoTaskMemUniArchive))[1] ^ 0x2A);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref ObjectArraymode.StringToCoTaskMemUniArchive))[2] ^ 0x5D);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref ObjectArraymode.StringToCoTaskMemUniArchive))[3] ^ 0xAF);
		((short[])P_6)[4] = 84;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ObjectArraymode.StringToCoTaskMemUniArchive))[5] ^ 0xB9);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref ObjectArraymode.StringToCoTaskMemUniArchive))[6] ^ 0xBF);
		((short[])P_6)[7] = 116;
		MetadataSectionSchemaVersionFindToken(new string((char[]?)value3), P_8);
		object value4 = (obj = new char[10]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[0] ^ 0xAD);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[1] ^ 0xF);
		((short[])P_6)[2] = 105;
		((short[])P_6)[3] = 110;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[4] ^ 0xDC);
		((short[])P_6)[5] = 67;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[6] ^ 0x86);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[7] ^ 0x51);
		((short[])P_6)[8] = 111;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSFIELDSPECIALCASTEncodedArrayType.GetTimeSpanMB))[9] ^ 0xDC);
		MetadataSectionSchemaVersionFindToken(new string((char[]?)value4), P_8);
		int num = (CGUI.IsCustomWorldFogEnabled() ? 1 : 0) * 1 + 50;
		P_0 = num;
	}

	private unsafe static void TypeNameICustomProperty()
	{
		int num = 121;
		int num2 = 121;
		num2 = 121;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3);
		}
		num2 = 121;
	}

	private static Color CreateActContextParametersRijndaelManagedTransform(ref int P_0, ref int P_1, ref int P_2, ColorRGBA P_3)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Color result = new Color(Mathf.Clamp01(P_3.r), Mathf.Clamp01(P_3.g), Mathf.Clamp01(P_3.b), Mathf.Clamp01(P_3.a));
		P_1 = 0;
		return result;
	}

	private unsafe static void GetCustDataICspAsymmetricAlgorithm()
	{
		int num = 32;
		int num2 = 32;
		num2 = 32;
		int num3 = default;
		int num4 = default;
		Material val = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		Color val2 = default;
		float num5 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref num4, ref val, ref defaultInterpolatedStringHandler, ref obj, ref defaultInterpolatedStringHandler2, ref val2, ref num5, ref defaultInterpolatedStringHandler3);
		}
		num2 = 32;
	}

	private static void ReadLinesIteratorInternalHigh(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (((!(Time.unscaledTime >= ArgRegKeyDelHiveLineSeparator)) ? 1 : 0) + -1) * -1 * 1 + 108;
		P_0 = num;
	}

	private static void IsValidTargetTypecbSizeVft(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		Camera[] array = P_4;
		P_5 = array;
		int num = 0;
		P_6 = num;
		P_0 = 82;
	}

	private static void setKeyAlgorithmThaiBuddhistEra(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Camera val = P_5[P_6];
		P_7 = val;
		int num = ((!getFaultCodeAccountEnterpriseAdminsSid(P_7)) ? 1 : 0) * 2 + 79;
		P_0 = num;
	}

	private static void MaximumConcurrencyLevelIntegrityStream(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		P_1 = 0;
	}

	private static void memidConstructorgetHashAlgorithm(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		P_4 = flag;
		Color val = PausinggetOSArchitecture(CGUI.GetFogColorValue());
		P_5 = val;
		P_5.a = 1f;
		int num = ChangeIUnknownSafeHandle.Count - 1;
		P_6 = num;
		P_0 = 63;
	}

	private static void CompareInfoAppDomainInitializerInfo(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		P_1 = 0;
	}

	private static void BuiltinNetworkConfigurationOperatorsSidRuntimeCompatibilityAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		P_1 = 0;
	}

	private static void getSelfAffectingProcessMgmtgetHandled(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		int num = P_6 - 1;
		P_6 = num;
		int num2 = (((P_6 < 0) ? 1 : 0) + -1) * -1 * -6 + 64;
		P_0 = num2;
	}

	private unsafe static void PrimitiveValuegetDigestValue(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[35]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[0] ^ 0xAF);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[1] ^ 0xD6);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[3] ^ 0x5A);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[4] ^ 0x86);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[5] ^ 0x9D);
		((short[])P_3)[6] = 109;
		((short[])P_3)[7] = 87;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[8] ^ 0xC3);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[9] ^ 0x44);
		((short[])P_3)[10] = 108;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[11] ^ 0xE4);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[12] ^ 0x2B);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[13] ^ 0x33);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[14] ^ 0x59);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[15] ^ 0xBB);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[16] ^ 0xAD);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[17] ^ 0x30);
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[18] ^ 0xD7);
		((short[])P_3)[19] = 110;
		((short[])P_3)[20] = 103;
		((short[])P_3)[21] = 32;
		((short[])P_3)[22] = 102;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[23] ^ 0xF8);
		((short[])P_3)[24] = 114;
		((short[])P_3)[25] = 32;
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[26] ^ 0xD3);
		((short[])P_3)[27] = 115;
		((short[])P_3)[28] = 115;
		((short[])P_3)[29] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[29] ^ 0x43);
		((short[])P_3)[30] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[30] ^ 0x4D);
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[31] ^ 0x9E);
		((short[])P_3)[32] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[32] ^ 0xAA);
		((short[])P_3)[33] = 46;
		((short[])P_3)[34] = (short)(((byte*)Unsafe.AsPointer(ref GetAttributeRecycle.PtrToStringBSTRLegacyEvidenceList))[34] ^ 0xD0);
		logger.Msg(new string((char[]?)value));
		IsSingleByteAddOnLogMessage = true;
		ThreadStategetControlThread();
		P_1 = 5;
	}

	private static float TargetFrameworkNameRequireDashes(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5)
	{
		int num = (((P_3 == 2) ? 1 : 0) + -1) * -1 * 1 + 30;
		P_0 = num;
		float result = default;
		return result;
	}

	private static void bufferIContributeObjectSink(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		int num = (ChangeIUnknownSafeHandle.Contains(P_7) ? 1 : 0) * 1 + 80;
		P_0 = num;
	}

	private static void CreationTimeSkipSecurityChecks(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		P_1 = 0;
	}

	private static void RemELEMDESC(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		P_1 = 0;
	}

	private static void XMLUtilISCIIEncoder(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		P_1 = 0;
	}

	private unsafe static void DeploymentMetadataMaximumAgeConfig(string propertyName, float value)
	{
		int num = 113;
		int num2 = 113;
		num2 = 113;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, string, float, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, propertyName, value);
		}
		num2 = 113;
	}

	private unsafe static float GuidResultTrailingNewLine()
	{
		int num = 28;
		int num2 = 28;
		num2 = 28;
		float result = default;
		int num3 = default;
		int num4 = default;
		float num5 = default;
		float num6 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref int, ref float, ref float, float>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref num4, ref num5, ref num6);
		}
		num2 = 28;
		return result;
	}

	private static void CompatibleFrameworksMetadataEntryFieldIdsetDisallowBindingRedirects(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = (CommonDesktopDirectoryTypeRequiresRegistration ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	private static void getCanReadMRMDictionary(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private unsafe static void RuntimeTypeRemoveSpecific(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		Instance logger = Melon<Mod>.Logger;
		P_7 = new DefaultInterpolatedStringHandler(64, 2);
		object obj;
		object value = (obj = new char[51]);
		P_6 = obj;
		((short[])P_6)[0] = 91;
		((short[])P_6)[1] = 67;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[2] ^ 0x60);
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = 116;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[5] ^ 0xE6);
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[7] ^ 0x11);
		((short[])P_6)[8] = 111;
		((short[])P_6)[9] = 114;
		((short[])P_6)[10] = 108;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[11] ^ 0x31);
		((short[])P_6)[12] = 93;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[13] ^ 0xF8);
		((short[])P_6)[14] = 85;
		((short[])P_6)[15] = 110;
		((short[])P_6)[16] = 115;
		((short[])P_6)[17] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[17] ^ 0xAC);
		((short[])P_6)[18] = 112;
		((short[])P_6)[19] = 112;
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[20] ^ 0xE3);
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[21] ^ 0x8A);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[22] ^ 0xF5);
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[23] ^ 0x8A);
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[24] ^ 0x8D);
		((short[])P_6)[25] = 32;
		((short[])P_6)[26] = 115;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[27] ^ 0xA0);
		((short[])P_6)[28] = 121;
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[29] ^ 0x68);
		((short[])P_6)[30] = 111;
		((short[])P_6)[31] = 120;
		((short[])P_6)[32] = 32;
		((short[])P_6)[33] = 115;
		((short[])P_6)[34] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[34] ^ 0xC7);
		((short[])P_6)[35] = 97;
		((short[])P_6)[36] = 100;
		((short[])P_6)[37] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[37] ^ 0xB3);
		((short[])P_6)[38] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[38] ^ 0xA2);
		((short[])P_6)[39] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[39] ^ 0xD5);
		((short[])P_6)[40] = 32;
		((short[])P_6)[41] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[41] ^ 0xC1);
		((short[])P_6)[42] = 97;
		((short[])P_6)[43] = 116;
		((short[])P_6)[44] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[44] ^ 0xA7);
		((short[])P_6)[45] = 114;
		((short[])P_6)[46] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[46] ^ 0xF5);
		((short[])P_6)[47] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[47] ^ 0x97);
		((short[])P_6)[48] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[48] ^ 0x95);
		((short[])P_6)[49] = 61;
		((short[])P_6)[50] = (short)(((byte*)Unsafe.AsPointer(ref OpenBaseKeyGetArg.DirectorySectionAsyncCausalityOperation))[50] ^ 0xC1);
		P_7.AppendLiteral(new string((char[]?)value));
		P_7.AppendFormatted(((Object)P_4).name);
		object value2 = (obj = new char[11]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[0] ^ 0xF3);
		((short[])P_6)[1] = 44;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[2] ^ 0x2C);
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[4] ^ 0xFE);
		((short[])P_6)[5] = 97;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[6] ^ 0xB4);
		((short[])P_6)[7] = 101;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[8] ^ 0xA0);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref RefusedSetIsInvalidNumber.NoContextsetCurrentPrincipal))[9] ^ 0x80);
		((short[])P_6)[10] = 39;
		P_7.AppendLiteral(new string((char[]?)value2));
		string value4;
		if (!((Object)(object)P_4.shader != (Object)null))
		{
			object value3 = (obj = new char[4]);
			P_6 = obj;
			((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref getLCIDNoBuffering.getParamValuesDriveNotFoundException))[0] ^ 0xF2);
			((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getLCIDNoBuffering.getParamValuesDriveNotFoundException))[1] ^ 0xC);
			((short[])P_6)[2] = 108;
			((short[])P_6)[3] = 108;
			value4 = new string((char[]?)value3);
		}
		else
		{
			value4 = ((Object)P_4.shader).name;
		}
		P_7.AppendFormatted(value4);
		object value5 = (obj = new char[2]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getSHAReadAllLines.SetLastWriteTimeUtcForced))[1] ^ 0x1E);
		P_7.AppendLiteral(new string((char[]?)value5));
		logger.Error(P_7.ToStringAndClear());
		CONSOLESCREENBUFFERINFOValidateSlot = true;
		P_1 = 0;
	}

	private unsafe static void SetAccessRuleControl(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref float P_4, ref Color P_5, ref float P_6, ref object P_7)
	{
		float num = Mathf.Max(0f, CGUI.GetSkyboxExposure()) + Mathf.Lerp(0.05f, 0.35f, P_4);
		P_6 = num;
		object obj;
		object value = (obj = new char[9]);
		P_7 = obj;
		((short[])P_7)[0] = 95;
		((short[])P_7)[1] = 69;
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref AppendStringCallSiteActivationAttributes.GetNumberOfFramesTypeLibVersionAttribute))[2] ^ 0xE7);
		((short[])P_7)[3] = (short)(((byte*)Unsafe.AsPointer(ref AppendStringCallSiteActivationAttributes.GetNumberOfFramesTypeLibVersionAttribute))[3] ^ 0xF7);
		((short[])P_7)[4] = 111;
		((short[])P_7)[5] = (short)(((byte*)Unsafe.AsPointer(ref AppendStringCallSiteActivationAttributes.GetNumberOfFramesTypeLibVersionAttribute))[5] ^ 0x5A);
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref AppendStringCallSiteActivationAttributes.GetNumberOfFramesTypeLibVersionAttribute))[6] ^ 0xF);
		((short[])P_7)[7] = 114;
		((short[])P_7)[8] = 101;
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value), P_6);
		P_1 = 0;
	}

	private static void AsyncWorkItemgetSchemaVersion(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		CONSOLESCREENBUFFERINFOValidateSlot = false;
		int num = (((Object)(object)ActivatorOpenRead == (Object)null) ? 1 : 0) * 2 + 44;
		P_0 = num;
	}

	private static bool IsLowSurrogateDEFAULT(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		int num = (((Object)(object)P_4 == (Object)null) ? 1 : 0) * 1 + 85;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void GetYearNodeKeyValueEnumerator(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -5 + 83;
		P_0 = num;
	}

	private static void FReadOnlygetIsByRef(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		Material skyboxMaterialByMode = AssetsController.GetSkyboxMaterialByMode(P_3);
		P_4 = skyboxMaterialByMode;
		int num = ((!((Object)(object)P_4 == (Object)null)) ? 1 : 0) * 3 + 35;
		P_0 = num;
	}

	private static void getDeviceClaimsMissingFieldException(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		ThreadStategetControlThread();
		P_1 = 5;
	}

	private static void EnumSubcategoriesDiscardableAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3, Camera P_4)
	{
		int instanceID = ((Object)P_4).GetInstanceID();
		P_3 = instanceID;
		int num = ((!AltDirectorySeparatorCharGetRawConstantValue.ContainsKey(P_3)) ? 1 : 0) * 1 + 93;
		P_0 = num;
	}

	private static void AltgetStructuralComparer(ref int P_0, ref int P_1, ref int P_2, string P_3, float P_4)
	{
		P_1 = 0;
	}

	private unsafe static void GetByteMul(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(56, 2);
		object obj;
		object value = (obj = new char[26]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[0] ^ 0xB6);
		((short[])P_6)[1] = 67;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[2] ^ 0xAB);
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[4] ^ 0x91);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[5] ^ 0x8B);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[6] ^ 0xAC);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[7] ^ 0x50);
		((short[])P_6)[8] = 111;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[9] ^ 0x21);
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[10] ^ 0xC0);
		((short[])P_6)[11] = 100;
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[12] ^ 0xE4);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[13] ^ 0x46);
		((short[])P_6)[14] = 83;
		((short[])P_6)[15] = 107;
		((short[])P_6)[16] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[16] ^ 0x6F);
		((short[])P_6)[17] = 98;
		((short[])P_6)[18] = 111;
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[19] ^ 0x63);
		((short[])P_6)[20] = 32;
		((short[])P_6)[21] = 109;
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[22] ^ 0x41);
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[23] ^ 0x6E);
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref CreateWrapperOfTypeGetGenericMethodDefinition.IsAppEarlierThanSilverlightShouldOverrideFieldName))[24] ^ 0x64);
		((short[])P_6)[25] = 32;
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_3);
		object value2 = (obj = new char[29]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[0] ^ 0x72);
		((short[])P_6)[1] = 105;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[2] ^ 0xA5);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[3] ^ 0x7C);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[4] ^ 0xA0);
		((short[])P_6)[5] = 111;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[6] ^ 0x8F);
		((short[])P_6)[7] = 32;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[8] ^ 0xB7);
		((short[])P_6)[9] = 111;
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[10] ^ 0x9B);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[11] ^ 0x4D);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[12] ^ 0xD6);
		((short[])P_6)[13] = 100;
		((short[])P_6)[14] = 46;
		((short[])P_6)[15] = 32;
		((short[])P_6)[16] = 65;
		((short[])P_6)[17] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[17] ^ 0x94);
		((short[])P_6)[18] = 115;
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[19] ^ 0xF9);
		((short[])P_6)[20] = 116;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[21] ^ 0x64);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[22] ^ 0x60);
		((short[])P_6)[23] = 111;
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[24] ^ 0x9D);
		((short[])P_6)[25] = 100;
		((short[])P_6)[26] = 101;
		((short[])P_6)[27] = 100;
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref GetUIntKeyedHashAlgorithm.IChannelInfoOpCodes))[28] ^ 0x1A);
		P_5.AppendLiteral(new string((char[]?)value2));
		P_5.AppendFormatted(AssetsController.IsLoaded);
		object value3 = (obj = new char[1]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref ExceptionObjectSetSystemAclProtection.PoprefpopipoprgetTrademark))[0] ^ 0xAC);
		P_5.AppendLiteral(new string((char[]?)value3));
		logger.Error(P_5.ToStringAndClear());
		RemoveNamedPermissionSetProcessorValid = true;
		P_1 = 0;
	}

	private static void BitFieldEnumToStringDarkRed(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref int P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		P_1 = 0;
	}

	private static void cPropertiesToSetGenericTypeParameters(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref int P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		int num = getDateTimeFormatgetUseNetCoreTimer;
		P_4 = num;
		int num2 = ((!CommonDesktopDirectoryTypeRequiresRegistration) ? 1 : 0) * 1 + 11;
		P_0 = num2;
	}

	private static string setTagEnumUIntTypeInfo(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref object P_4)
	{
		string name = P_3.name;
		P_1 = 0;
		return name;
	}

	private static void DefineEventFilter(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		int num = (RemoveNamedPermissionSetProcessorValid ? 1 : 0) * 1 + 36;
		P_0 = num;
	}

	private static void RegisterObjectCreationCallbackAssemblyReferenceDependentAssemblyHashElements(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		P_0 = 100;
	}

	private static void getIdentityReferenceInverse(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		Camera[] array = Il2CppArrayBase<Camera>.op_Implicit(Object.FindObjectsOfType<Camera>());
		P_4 = array;
		P_1 = 4;
		P_2 = 75;
	}

	private static void PermissionSetXmlSegmentCancellationToken(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref float P_4, ref Color P_5, ref float P_6, ref object P_7)
	{
		P_1 = 0;
	}

	private unsafe static void RemoveAuditSpecificBaseUtcOffset()
	{
		int num = 107;
		int num2 = 107;
		num2 = 107;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3);
		}
		num2 = 107;
	}

	private unsafe static string IStackWalkgetSystemDirectory()
	{
		int num = 126;
		int num2 = 126;
		num2 = 126;
		string result = default;
		int num3 = default;
		Scene val = default;
		object obj = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Scene, ref object, string>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref val, ref obj);
		}
		num2 = 126;
		return result;
	}

	private static void AtNmTokenBool(ref int P_0, ref int P_1, ref int P_2)
	{
		ActivatorOpenRead = null;
		getServicePackMajorCOMServerTypeLibrary = null;
		P_1 = 0;
	}

	private static void InvalidPathCharsTwoLevelFileEnumerator(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		int num = (CONSOLESCREENBUFFERINFOValidateSlot ? 1 : 0) * 1 + 41;
		P_0 = num;
	}

	private static void EndDTDInterfaceIsIInspectable(ref int P_0, ref int P_1, ref int P_2, string P_3, float P_4)
	{
		ActivatorOpenRead.SetFloat(P_3, P_4);
		P_1 = 0;
	}

	private unsafe static void POLICYSERVERADMINgetTags(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4, ref DefaultInterpolatedStringHandler P_5, Material P_6, int P_7)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		TypeNameICustomProperty();
		getServicePackMajorCOMServerTypeLibrary = P_6;
		NumSpaceFalse = P_7;
		OtherOrganizationSidgetXML = false;
		Material val = new Material(P_6);
		P_3 = new DefaultInterpolatedStringHandler(21, 2);
		object obj;
		object value = (obj = new char[20]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[0] ^ 0xEF);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[1] ^ 0xA6);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[2] ^ 0xDD);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[3] ^ 0x33);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[4] ^ 0x14);
		((short[])P_4)[5] = 115;
		((short[])P_4)[6] = 82;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[7] ^ 0xDA);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[8] ^ 0x11);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[9] ^ 0xEF);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[10] ^ 0xAD);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[11] ^ 0x69);
		((short[])P_4)[12] = 101;
		((short[])P_4)[13] = 83;
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[14] ^ 0xB);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[15] ^ 0x65);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[16] ^ 0x65);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[17] ^ 0xEF);
		((short[])P_4)[18] = 120;
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref STATSTGIsJITTrackingEnabled.getMergeLogicLegacyBehavior))[19] ^ 0x77);
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(((Object)P_6).name);
		object value2 = (obj = new char[1]);
		P_4 = obj;
		((short[])P_4)[0] = 95;
		P_3.AppendLiteral(new string((char[]?)value2));
		P_3.AppendFormatted(getDateTimeFormatgetUseNetCoreTimer);
		((Object)val).name = P_3.ToStringAndClear();
		((Object)val).hideFlags = (HideFlags)61;
		ActivatorOpenRead = val;
		ActivatorOpenRead.enableInstancing = false;
		RenderSettings.skybox = ActivatorOpenRead;
		DynamicGI.UpdateEnvironment();
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(68, 4);
		object value3 = (obj = new char[37]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[0] ^ 0xC5);
		((short[])P_4)[1] = 67;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[2] ^ 0x1B);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[3] ^ 0xCB);
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = 111;
		((short[])P_4)[6] = 109;
		((short[])P_4)[7] = 87;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[8] ^ 0x81);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[9] ^ 0xA7);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[10] ^ 0xB4);
		((short[])P_4)[11] = 100;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[12] ^ 0x2A);
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[13] ^ 0xAA);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[14] ^ 0x61);
		((short[])P_4)[15] = 114;
		((short[])P_4)[16] = 101;
		((short[])P_4)[17] = 97;
		((short[])P_4)[18] = 116;
		((short[])P_4)[19] = 101;
		((short[])P_4)[20] = 100;
		((short[])P_4)[21] = 32;
		((short[])P_4)[22] = 115;
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[23] ^ 0xF2);
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[24] ^ 0xBA);
		((short[])P_4)[25] = 98;
		((short[])P_4)[26] = 111;
		((short[])P_4)[27] = 120;
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[28] ^ 0x8C);
		((short[])P_4)[29] = 32;
		((short[])P_4)[30] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[30] ^ 0x24);
		((short[])P_4)[31] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[31] ^ 0xF7);
		((short[])P_4)[32] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[32] ^ 0x63);
		((short[])P_4)[33] = 110;
		((short[])P_4)[34] = (short)(((byte*)Unsafe.AsPointer(ref IsResourcegetPayloadNames.SoapNonPositiveIntegerWinNative))[34] ^ 0xEE);
		((short[])P_4)[35] = 61;
		((short[])P_4)[36] = 39;
		P_5.AppendLiteral(new string((char[]?)value3));
		P_5.AppendFormatted(IStackWalkgetSystemDirectory());
		object value4 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ThrowExceptionForHRCheckSubKeyWritePermission.OtherLettergetControlThread))[0] ^ 0x86);
		((short[])P_4)[1] = 44;
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ThrowExceptionForHRCheckSubKeyWritePermission.OtherLettergetControlThread))[3] ^ 0x3F);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref ThrowExceptionForHRCheckSubKeyWritePermission.OtherLettergetControlThread))[4] ^ 0x9B);
		((short[])P_4)[5] = 100;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref ThrowExceptionForHRCheckSubKeyWritePermission.OtherLettergetControlThread))[6] ^ 0xF);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref ThrowExceptionForHRCheckSubKeyWritePermission.OtherLettergetControlThread))[7] ^ 0xFB);
		P_5.AppendLiteral(new string((char[]?)value4));
		P_5.AppendFormatted(P_7);
		object value5 = (obj = new char[10]);
		P_4 = obj;
		((short[])P_4)[0] = 44;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getNameGetDayName.setXMLSystemException))[1] ^ 0xE8);
		((short[])P_4)[2] = 115;
		((short[])P_4)[3] = 111;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getNameGetDayName.setXMLSystemException))[4] ^ 9);
		((short[])P_4)[5] = 114;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getNameGetDayName.setXMLSystemException))[6] ^ 0x22);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getNameGetDayName.setXMLSystemException))[7] ^ 0xC3);
		((short[])P_4)[8] = 61;
		((short[])P_4)[9] = 39;
		P_5.AppendLiteral(new string((char[]?)value5));
		P_5.AppendFormatted(((Object)P_6).name);
		object value6 = (obj = new char[11]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref IEnumVARIANTNoCustomMarshal.SetBaseTypeConstraintgetFilter))[0] ^ 0xAB);
		((short[])P_4)[1] = 44;
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref IEnumVARIANTNoCustomMarshal.SetBaseTypeConstraintgetFilter))[4] ^ 0xBF);
		((short[])P_4)[5] = 97;
		((short[])P_4)[6] = 100;
		((short[])P_4)[7] = 101;
		((short[])P_4)[8] = 114;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref IEnumVARIANTNoCustomMarshal.SetBaseTypeConstraintgetFilter))[9] ^ 0x1B);
		((short[])P_4)[10] = 39;
		P_5.AppendLiteral(new string((char[]?)value6));
		P_5.AppendFormatted(((Object)P_6.shader).name);
		object value7 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = 39;
		((short[])P_4)[1] = 46;
		P_5.AppendLiteral(new string((char[]?)value7));
		logger.Msg(P_5.ToStringAndClear());
		P_1 = 0;
	}

	private unsafe static void ApartmentStateAllowDecimalPoint(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		ChangeIUnknownSafeHandle.Add(P_7);
		SHACryptoServiceProvidergetIsNotPublic(P_7);
		Instance logger = Melon<Mod>.Logger;
		P_8 = new DefaultInterpolatedStringHandler(69, 4);
		object obj;
		object value = (obj = new char[40]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[0] ^ 0x29);
		((short[])P_9)[1] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[1] ^ 0x3F);
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[2] ^ 0xDD);
		((short[])P_9)[3] = 115;
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[4] ^ 0x7C);
		((short[])P_9)[5] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[5] ^ 0xA5);
		((short[])P_9)[6] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[6] ^ 0xD2);
		((short[])P_9)[7] = 87;
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[8] ^ 0xCA);
		((short[])P_9)[9] = 114;
		((short[])P_9)[10] = 108;
		((short[])P_9)[11] = 100;
		((short[])P_9)[12] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[12] ^ 7);
		((short[])P_9)[13] = 32;
		((short[])P_9)[14] = 82;
		((short[])P_9)[15] = 101;
		((short[])P_9)[16] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[16] ^ 0x84);
		((short[])P_9)[17] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[17] ^ 0xFA);
		((short[])P_9)[18] = 115;
		((short[])P_9)[19] = 116;
		((short[])P_9)[20] = 101;
		((short[])P_9)[21] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[21] ^ 0x34);
		((short[])P_9)[22] = 101;
		((short[])P_9)[23] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[23] ^ 0xB7);
		((short[])P_9)[24] = 32;
		((short[])P_9)[25] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[25] ^ 0x8B);
		((short[])P_9)[26] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[26] ^ 0xA5);
		((short[])P_9)[27] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[27] ^ 0xF1);
		((short[])P_9)[28] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[28] ^ 6);
		((short[])P_9)[29] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[29] ^ 0x4D);
		((short[])P_9)[30] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[30] ^ 0xAD);
		((short[])P_9)[31] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[31] ^ 0xCB);
		((short[])P_9)[32] = 32;
		((short[])P_9)[33] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[33] ^ 0x53);
		((short[])P_9)[34] = 99;
		((short[])P_9)[35] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[35] ^ 0x39);
		((short[])P_9)[36] = 110;
		((short[])P_9)[37] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[37] ^ 0xD8);
		((short[])P_9)[38] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[38] ^ 0xBF);
		((short[])P_9)[39] = (short)(((byte*)Unsafe.AsPointer(ref SimpleXmlFormatWriteIntPtr.TypeNAssemblyIsFamilyOrAssembly))[39] ^ 0x32);
		P_8.AppendLiteral(new string((char[]?)value));
		P_8.AppendFormatted(IStackWalkgetSystemDirectory());
		object value2 = (obj = new char[9]);
		P_9 = obj;
		((short[])P_9)[0] = 39;
		((short[])P_9)[1] = 44;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref StringComparisonAcos.IsReadOnlyAttributeUTFMarshaler))[2] ^ 0x56);
		((short[])P_9)[3] = 110;
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref StringComparisonAcos.IsReadOnlyAttributeUTFMarshaler))[4] ^ 0xF9);
		((short[])P_9)[5] = 109;
		((short[])P_9)[6] = 101;
		((short[])P_9)[7] = 61;
		((short[])P_9)[8] = 39;
		P_8.AppendLiteral(new string((char[]?)value2));
		P_8.AppendFormatted(((Object)P_7).name);
		object value3 = (obj = new char[9]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref CopyToAsyncInternaldEnableDelegation.addAssemblyLoadCreateDelegate))[0] ^ 0xE6);
		((short[])P_9)[1] = 44;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref CopyToAsyncInternaldEnableDelegation.addAssemblyLoadCreateDelegate))[2] ^ 0x9C);
		((short[])P_9)[3] = (short)(((byte*)Unsafe.AsPointer(ref CopyToAsyncInternaldEnableDelegation.addAssemblyLoadCreateDelegate))[3] ^ 0xD0);
		((short[])P_9)[4] = 108;
		((short[])P_9)[5] = (short)(((byte*)Unsafe.AsPointer(ref CopyToAsyncInternaldEnableDelegation.addAssemblyLoadCreateDelegate))[5] ^ 0x1E);
		((short[])P_9)[6] = (short)(((byte*)Unsafe.AsPointer(ref CopyToAsyncInternaldEnableDelegation.addAssemblyLoadCreateDelegate))[6] ^ 0x6B);
		((short[])P_9)[7] = 115;
		((short[])P_9)[8] = 61;
		P_8.AppendLiteral(new string((char[]?)value3));
		P_8.AppendFormatted<CameraClearFlags>(P_7.clearFlags);
		object value4 = (obj = new char[10]);
		P_9 = obj;
		((short[])P_9)[0] = 44;
		((short[])P_9)[1] = 32;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[2] ^ 0x12);
		((short[])P_9)[3] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[3] ^ 0xA7);
		((short[])P_9)[4] = 97;
		((short[])P_9)[5] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[5] ^ 0x4F);
		((short[])P_9)[6] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[6] ^ 0x4D);
		((short[])P_9)[7] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[7] ^ 0x30);
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[8] ^ 0x86);
		((short[])P_9)[9] = (short)(((byte*)Unsafe.AsPointer(ref MakeTypedReferenceIProgIdRedirectionEntry.AbstractModeIncompleteEscape))[9] ^ 0xC7);
		P_8.AppendLiteral(new string((char[]?)value4));
		P_8.AppendFormatted(((Behaviour)P_7).enabled);
		object value5 = (obj = new char[1]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref HashReferenceDeclaredOnly.DSASignatureDescriptionEncoderFallbackException))[0] ^ 0x25);
		P_8.AppendLiteral(new string((char[]?)value5));
		logger.Msg(P_8.ToStringAndClear());
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -5 + 83;
		P_0 = num2;
	}

	private unsafe static void MetadataSectionSchemaVersionFindToken(string propertyName, Color value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = 117;
		int num2 = 117;
		num2 = 117;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, string, Color, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, propertyName, value);
		}
		num2 = 117;
	}

	private static void RuntimeVersionWriteTo(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		int num = (ChangeIUnknownSafeHandle.Contains(P_8) ? 1 : 0) * 2 + 66;
		P_0 = num;
	}

	private static void PinnableBufferCacheEventSourceDefineLPArray(ref int P_0, ref int P_1, ref int P_2)
	{
		Object.Destroy((Object)(object)ActivatorOpenRead);
		ActivatorOpenRead = null;
		getServicePackMajorCOMServerTypeLibrary = null;
		P_1 = 0;
	}

	private static void IStructuralEquatableTaiwanCalendar(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		int num = (P_10 ? 1 : 0) * 2 + 70;
		P_0 = num;
	}

	private static void getArrayValueBufferHeight(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4)
	{
		int num = ((!CommonDesktopDirectoryTypeRequiresRegistration) ? 1 : 0) * 1 + 14;
		P_0 = num;
	}

	private static void GetTypeInfoCountGetRequiredCustomModifiers(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		bool flag = P_3 <= 0;
		P_4 = flag;
		Color val = PausinggetOSArchitecture(CGUI.GetFogColorValue());
		P_5 = val;
		P_5.a = 1f;
		int num = ChangeIUnknownSafeHandle.Count - 1;
		P_6 = num;
		P_0 = 63;
	}

	private static void IdOpsICustomPropertyProviderImpl(ref int P_0, ref int P_1, ref int P_2)
	{
		AltDirectorySeparatorCharGetRawConstantValue = new Dictionary<int, getDefaultInterfaceBegin>();
		ChangeIUnknownSafeHandle = new List<Camera>();
		NumSpaceFalse = -1;
		getDateTimeFormatgetUseNetCoreTimer = int.MinValue;
		P_1 = 0;
	}

	private static void ThrowOnUnmappableCharMaskCModOpt(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		int num = ((P_4 != null) ? 1 : 0) * 1 + 76;
		P_0 = num;
	}

	private unsafe static void PropertyAttributesTimeZoneInfo(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		Instance logger = Melon<Mod>.Logger;
		P_10 = new DefaultInterpolatedStringHandler(70, 4);
		object obj;
		object value = (obj = new char[37]);
		P_6 = obj;
		((short[])P_6)[0] = 91;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[1] ^ 0xEB);
		((short[])P_6)[2] = 117;
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[4] ^ 0x4B);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[5] ^ 0xFE);
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = 87;
		((short[])P_6)[8] = 111;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[9] ^ 0x54);
		((short[])P_6)[10] = 108;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[11] ^ 0x5D);
		((short[])P_6)[12] = 93;
		((short[])P_6)[13] = 32;
		((short[])P_6)[14] = 65;
		((short[])P_6)[15] = 112;
		((short[])P_6)[16] = 112;
		((short[])P_6)[17] = 108;
		((short[])P_6)[18] = 105;
		((short[])P_6)[19] = 101;
		((short[])P_6)[20] = 100;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[21] ^ 0xA1);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[22] ^ 0xC5);
		((short[])P_6)[23] = 107;
		((short[])P_6)[24] = 121;
		((short[])P_6)[25] = 98;
		((short[])P_6)[26] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[26] ^ 0xCF);
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[27] ^ 0x65);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[28] ^ 0x30);
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[29] ^ 0xC9);
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[30] ^ 0x57);
		((short[])P_6)[31] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[31] ^ 0x9A);
		((short[])P_6)[32] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[32] ^ 0x82);
		((short[])P_6)[33] = 110;
		((short[])P_6)[34] = 101;
		((short[])P_6)[35] = 61;
		((short[])P_6)[36] = (short)(((byte*)Unsafe.AsPointer(ref getBufferHeightGetSignatureToken.setHostCanGenerateMuiResourceTypeIdIntIntegerIdsSize))[36] ^ 0x32);
		P_10.AppendLiteral(new string((char[]?)value));
		P_10.AppendFormatted(IStackWalkgetSystemDirectory());
		object value2 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref UCOMIConnectionPointContainersetPermitOnlySetInstance.ConstructorCallDisallowCodeDownload))[1] ^ 0x95);
		((short[])P_6)[2] = 32;
		((short[])P_6)[3] = 109;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref UCOMIConnectionPointContainersetPermitOnlySetInstance.ConstructorCallDisallowCodeDownload))[4] ^ 0xB8);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref UCOMIConnectionPointContainersetPermitOnlySetInstance.ConstructorCallDisallowCodeDownload))[5] ^ 0x97);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref UCOMIConnectionPointContainersetPermitOnlySetInstance.ConstructorCallDisallowCodeDownload))[6] ^ 0x4E);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref UCOMIConnectionPointContainersetPermitOnlySetInstance.ConstructorCallDisallowCodeDownload))[7] ^ 0x60);
		P_10.AppendLiteral(new string((char[]?)value2));
		P_10.AppendFormatted(P_3);
		object value3 = (obj = new char[12]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetUnmanagedThunkForManagedMethodPtrReadIntPtr.EventWaitHandleAuditRuleDirectoryName))[0] ^ 0x90);
		((short[])P_6)[1] = 32;
		((short[])P_6)[2] = 109;
		((short[])P_6)[3] = 97;
		((short[])P_6)[4] = 116;
		((short[])P_6)[5] = 101;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetUnmanagedThunkForManagedMethodPtrReadIntPtr.EventWaitHandleAuditRuleDirectoryName))[6] ^ 0x78);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetUnmanagedThunkForManagedMethodPtrReadIntPtr.EventWaitHandleAuditRuleDirectoryName))[7] ^ 0xA4);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetUnmanagedThunkForManagedMethodPtrReadIntPtr.EventWaitHandleAuditRuleDirectoryName))[8] ^ 0xF8);
		((short[])P_6)[9] = 108;
		((short[])P_6)[10] = 61;
		((short[])P_6)[11] = 39;
		P_10.AppendLiteral(new string((char[]?)value3));
		P_10.AppendFormatted(((Object)ActivatorOpenRead).name);
		object value4 = (obj = new char[11]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref GCNotificationStatusPreferFairness.StartNoGCRegionStatusGetHRForException))[0] ^ 0x6B);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref GCNotificationStatusPreferFairness.StartNoGCRegionStatusGetHRForException))[1] ^ 0x74);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref GCNotificationStatusPreferFairness.StartNoGCRegionStatusGetHRForException))[2] ^ 0x16);
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref GCNotificationStatusPreferFairness.StartNoGCRegionStatusGetHRForException))[4] ^ 0x4A);
		((short[])P_6)[5] = 97;
		((short[])P_6)[6] = 100;
		((short[])P_6)[7] = 101;
		((short[])P_6)[8] = 114;
		((short[])P_6)[9] = 61;
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref GCNotificationStatusPreferFairness.StartNoGCRegionStatusGetHRForException))[10] ^ 0x5C);
		P_10.AppendLiteral(new string((char[]?)value4));
		P_10.AppendFormatted(((Object)ActivatorOpenRead.shader).name);
		object value5 = (obj = new char[2]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetEventTokenBinaryObjectWithMapTyped.SerializationBindergetServicePack))[0] ^ 0x87);
		((short[])P_6)[1] = 46;
		P_10.AppendLiteral(new string((char[]?)value5));
		logger.Msg(P_10.ToStringAndClear());
		OtherOrganizationSidgetXML = true;
		P_1 = 0;
	}

	private unsafe static void IManifestParseErrorCallbackgetMaxCharCount()
	{
		int num = 104;
		int num2 = 104;
		num2 = 104;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3);
		}
		num2 = 104;
	}

	private static void SystemDefaultCharSizeVar(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		int num = ((RenderSettings.fog = CGUI.IsCustomWorldFogEnabled()) ? 1 : 0) * 1 + 17;
		P_0 = num;
	}

	private unsafe static void setShadowCopyFilesTrySetException()
	{
		int num = 23;
		int num2 = 23;
		num2 = 23;
		int num3 = default;
		Color val = default;
		float num4 = default;
		Color val2 = default;
		float num5 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref val, ref num4, ref val2, ref num5, ref obj);
		}
		num2 = 23;
	}

	private static void getKeyFileIObjectHandle(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		P_7.backgroundColor = P_5;
		int num = P_6 - 1;
		P_6 = num;
		int num2 = (((P_6 < 0) ? 1 : 0) + -1) * -1 * -6 + 64;
		P_0 = num2;
	}

	private static bool getASCIIControl(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, Camera P_4)
	{
		int num = ((!((Object)(object)((Component)P_4).gameObject == (Object)null)) ? 1 : 0) * 1 + 86;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void cbStructFileHashElements()
	{
		int num = 8;
		int num2 = 8;
		num2 = 8;
		int num3 = default;
		Scene val = default;
		int num4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref val, ref num4, ref defaultInterpolatedStringHandler, ref obj);
		}
		num2 = 8;
	}

	private static void CompilerMarshalOverrideExecutionContext(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		int num = (((Object)(object)getServicePackMajorCOMServerTypeLibrary != (Object)(object)P_4) ? 1 : 0) * 1 + 45;
		P_0 = num;
	}

	private static void GetPropertiesProviderDefined(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		int num = ((NumSpaceFalse == P_3) ? 1 : 0) * 1 + 46;
		P_0 = num;
	}

	private static void SetAttributeShortDatePattern(ref int P_0, ref int P_1, ref int P_2, bool P_3)
	{
		TypeNameICustomProperty();
		AltDirectorySeparatorCharGetRawConstantValue.Clear();
		ChangeIUnknownSafeHandle.Clear();
		NumSpaceFalse = -1;
		CommonDesktopDirectoryTypeRequiresRegistration = false;
		IsSingleByteAddOnLogMessage = false;
		RemoveNamedPermissionSetProcessorValid = false;
		CONSOLESCREENBUFFERINFOValidateSlot = false;
		OtherOrganizationSidgetXML = false;
		ArgRegKeyDelHiveLineSeparator = 0f;
		IIDIEnumSTOREASSEMBLYDllNotFoundException = 0f;
		int num = (P_3 ? 1 : 0) * 1 + 111;
		P_0 = num;
	}

	private static void SubstringByTextElementsStringToHGlobalUni(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (CommonDesktopDirectoryTypeRequiresRegistration ? 1 : 0) * 1 + 105;
		P_0 = num;
	}

	private static void BaseChannelWithPropertiessetLevel(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		IIDIEnumSTOREASSEMBLYDllNotFoundException = Time.unscaledTime + 0.5f;
		P_0 = 73;
	}

	private static void NotEnoughMemoryAsDispatch(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		int num = (((!(Time.unscaledTime >= IIDIEnumSTOREASSEMBLYDllNotFoundException)) ? 1 : 0) + -1) * -1 * 1 + 71;
		P_0 = num;
	}

	private static void AllInternalsVisibleResourceLocation(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		P_1 = 0;
	}

	private static void getCompilationRelaxationsRegisterWellKnownClientType(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4)
	{
		P_1 = 0;
	}

	private static void getIsAutoLayoutAllFlags(ref int P_0, ref int P_1, ref int P_2, string P_3, Color P_4)
	{
		int num = ((!ActivatorOpenRead.HasProperty(P_3)) ? 1 : 0) * 1 + 119;
		P_0 = num;
	}

	private unsafe static void ThreadStategetControlThread()
	{
		int num = 55;
		int num2 = 55;
		num2 = 55;
		int num3 = default;
		int num4 = default;
		bool flag = default;
		Color val = default;
		int num5 = default;
		Camera val2 = default;
		Camera val3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref num4, ref flag, ref val, ref num5, ref val2, ref val3);
		}
		num2 = 55;
	}

	private unsafe static void AllClipboardNumUTCTimeMark(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref int P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		setScopeAsyncReplySink(preserveSceneHandle: true);
		getDateTimeFormatgetUseNetCoreTimer = P_3.handle;
		ArgRegKeyDelHiveLineSeparator = 0f;
		IIDIEnumSTOREASSEMBLYDllNotFoundException = 0f;
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(43, 3);
		object obj;
		object value = (obj = new char[29]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[0] ^ 0x62);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[1] ^ 0xF);
		((short[])P_6)[2] = 117;
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[4] ^ 0xA2);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[5] ^ 0x40);
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = 87;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[8] ^ 0x63);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[9] ^ 0x7B);
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[10] ^ 0x63);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[11] ^ 0x3E);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[12] ^ 0x2E);
		((short[])P_6)[13] = 32;
		((short[])P_6)[14] = 83;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[15] ^ 0x83);
		((short[])P_6)[16] = 101;
		((short[])P_6)[17] = 110;
		((short[])P_6)[18] = 101;
		((short[])P_6)[19] = 32;
		((short[])P_6)[20] = 99;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[21] ^ 0x60);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[22] ^ 0x7C);
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[23] ^ 0xA1);
		((short[])P_6)[24] = 103;
		((short[])P_6)[25] = 101;
		((short[])P_6)[26] = 100;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[27] ^ 0xF3);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[28] ^ 0x81);
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_4);
		object value2 = (obj = new char[4]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[0] ^ 0xF9);
		((short[])P_6)[1] = 45;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[2] ^ 0xAD);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[3] ^ 0xF4);
		P_5.AppendLiteral(new string((char[]?)value2));
		P_5.AppendFormatted(getDateTimeFormatgetUseNetCoreTimer);
		object value3 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[0] ^ 0x69);
		((short[])P_6)[1] = 32;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[2] ^ 0x21);
		((short[])P_6)[3] = 97;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[4] ^ 0x7D);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[5] ^ 0xAC);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[6] ^ 0xF);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[7] ^ 0x80);
		P_5.AppendLiteral(new string((char[]?)value3));
		P_5.AppendFormatted(P_3.name);
		object value4 = (obj = new char[2]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 46;
		P_5.AppendLiteral(new string((char[]?)value4));
		logger.Msg(P_5.ToStringAndClear());
		P_1 = 0;
	}

	private static void SetCreationTimeUtcToOffset(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref float P_4, ref Color P_5, ref float P_6, ref object P_7)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Color val = PausinggetOSArchitecture(CGUI.GetFogColorValue());
		P_3 = val;
		P_3.a = 1f;
		float num = GuidResultTrailingNewLine();
		P_4 = num;
		Color val2 = KoreanLunisolarCalendarCMSFILEFLAG(P_3, 0.2f + P_4 * 0.12f);
		P_5 = val2;
		Color val3 = KoreanLunisolarCalendarCMSFILEFLAG(P_3, 0.34f + P_4 * 0.18f);
		Color ambientSkyColor = KoreanLunisolarCalendarCMSFILEFLAG(P_3, 0.52f + P_4 * 0.24f);
		RenderSettings.ambientMode = (AmbientMode)1;
		RenderSettings.ambientSkyColor = ambientSkyColor;
		RenderSettings.ambientEquatorColor = val3;
		RenderSettings.ambientGroundColor = P_5;
		RenderSettings.ambientLight = val3;
		RenderSettings.ambientIntensity = Mathf.Lerp(0.85f, 1.35f, P_4);
		RenderSettings.reflectionIntensity = Mathf.Lerp(0.7f, 1.1f, P_4);
		int num2 = ((!((Object)(object)ActivatorOpenRead != (Object)null)) ? 1 : 0) * 1 + 26;
		P_0 = num2;
	}

	private static void getOffsetLowDashPunctuation(ref int P_0, ref int P_1, ref int P_2, string P_3, Color P_4)
	{
		int num = ((!((Object)(object)ActivatorOpenRead != (Object)null)) ? 1 : 0) * 2 + 118;
		P_0 = num;
	}

	private static void AcquireWriterLockIsolationDllName(ref int P_0, ref int P_1, ref int P_2, string P_3, float P_4)
	{
		int num = ((!((Object)(object)ActivatorOpenRead != (Object)null)) ? 1 : 0) * 2 + 114;
		P_0 = num;
	}

	private unsafe static void SHACryptoServiceProvidergetIsNotPublic(Camera camera)
	{
		int num = 90;
		int num2 = 90;
		num2 = 90;
		int num3 = default;
		int num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, Camera, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref num4, camera);
		}
		num2 = 90;
	}

	private static string DateMappingDBNull(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref object P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Scene activeScene = SceneManager.GetActiveScene();
		P_3 = activeScene;
		int num = (string.IsNullOrWhiteSpace(P_3.name) ? 1 : 0) * 1 + 127;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void getControlEvidenceDss(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		int num = (((P_4 == 2) ? 1 : 0) + -1) * -1 * 1 + 21;
		P_0 = num;
	}

	private static float TokenizerShortBlockDirectory(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5)
	{
		int customWorldFogMode = CGUI.GetCustomWorldFogMode();
		P_3 = customWorldFogMode;
		int num = ((P_3 == 1) ? 1 : 0) * 1 + 29;
		P_0 = num;
		float result = default;
		return result;
	}

	private static void setMonitoringIsEnabledgetInitLocals(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		int customSkyboxMode = CGUI.GetCustomSkyboxMode();
		P_3 = customSkyboxMode;
		int num = ((P_3 > 0) ? 1 : 0) * 1 + 33;
		P_0 = num;
	}

	private unsafe static void GetCurrentIndexgetErrorReportUrl(Material source, int mode)
	{
		int num = 54;
		int num2 = 54;
		num2 = 54;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, Material, int, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref defaultInterpolatedStringHandler, ref obj, ref defaultInterpolatedStringHandler2, source, mode);
		}
		num2 = 54;
	}

	unsafe static CustomWorld()
	{
		getHourLoadDriver();
		int num = 129;
		int num2 = 129;
		num2 = 129;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3);
		}
		num2 = 129;
	}

	public unsafe static void DoCustomWorld()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		object obj = default;
		while (num2 != 5)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 0;
	}

	private static void BitArrayMapType(ref int P_0, ref int P_1, ref int P_2, ref int P_3, Camera P_4)
	{
		int num = ((!((Object)(object)P_4 == (Object)null)) ? 1 : 0) * 1 + 91;
		P_0 = num;
	}

	private static void SizedReferenceCategoryMembershipDataEntryFieldId(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		int num = (P_4.MoveNext() ? 1 : 0) * -4 + 101;
		P_0 = num;
	}

	private static void TKINDCOCLASSReadFromUnderlyingStreamAsyncd(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ChangeIUnknownSafeHandle.Add(P_8);
		SHACryptoServiceProvidergetIsNotPublic(P_8);
		P_8.clearFlags = (CameraClearFlags)((!P_4) ? 1 : 2);
		int num = ((!P_4) ? 1 : 0) * 1 + 67;
		P_0 = num;
	}

	public unsafe static void ApplyOldValues()
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 5;
	}

	private static void RuntimeVersionSetBufferSize(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		int num = (((P_6 < 0) ? 1 : 0) + -1) * -1 * -6 + 64;
		P_0 = num;
	}

	private static void setAllNameNotFound(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Color val = PausinggetOSArchitecture(CGUI.GetFogColorValue());
		P_3 = val;
		P_3.a = 1f;
		RenderSettings.fogColor = P_3;
		int customWorldFogMode = CGUI.GetCustomWorldFogMode();
		P_4 = customWorldFogMode;
		int num = (((P_4 == 1) ? 1 : 0) + -1) * -1 * 1 + 19;
		P_0 = num;
	}

	private static void getOutArgCountCurrentThreadRequiresSecurityContextCapture(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		cbStructFileHashElements();
		PageDowngetCurrencySymbol();
		MarshalCookiegetCertificate();
		ZeroFreeBSTRWorkItem();
		setShadowCopyFilesTrySetException();
		int num = (AssetsController.IsLoaded ? 1 : 0) * 3 + 1;
		P_0 = num;
	}

	private unsafe static void ZeroFreeBSTRWorkItem()
	{
		int num = 16;
		int num2 = 16;
		num2 = 16;
		int num3 = default;
		Color val = default;
		int num4 = default;
		float num5 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref val, ref num4, ref num5);
		}
		num2 = 16;
	}

	private unsafe static void UCOMITypeInfoDescriptionMetadataEntryFieldId(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		object obj;
		object value = (obj = new char[6]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref SpinWaitNextSpinWillYieldgetNow.CompatibleFrameworksMetadataEntryFieldIdGenerateIV))[0] ^ 0x18);
		((short[])P_6)[1] = 83;
		((short[])P_6)[2] = 112;
		((short[])P_6)[3] = 101;
		((short[])P_6)[4] = 101;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref SpinWaitNextSpinWillYieldgetNow.CompatibleFrameworksMetadataEntryFieldIdGenerateIV))[5] ^ 0x90);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value), CGUI.GetSkyboxAnimationSpeed());
		object value2 = (obj = new char[15]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[0] ^ 0x31);
		((short[])P_6)[1] = 65;
		((short[])P_6)[2] = 110;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[3] ^ 0xE);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[4] ^ 0x43);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[5] ^ 0x5E);
		((short[])P_6)[6] = 116;
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[7] ^ 0xC3);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[8] ^ 0x1E);
		((short[])P_6)[9] = 110;
		((short[])P_6)[10] = 83;
		((short[])P_6)[11] = 112;
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[12] ^ 0x4C);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[13] ^ 0x7E);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[14] ^ 0xE1);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value2), CGUI.GetSkyboxAnimationSpeed());
		float num = Mathf.Repeat(Time.unscaledTime * CGUI.GetSkyboxRotationSpeed(), 360f);
		P_9 = num;
		object value3 = (obj = new char[9]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[1] ^ 0x5A);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[2] ^ 0xBC);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[3] ^ 0x3E);
		((short[])P_6)[4] = 97;
		((short[])P_6)[5] = 116;
		((short[])P_6)[6] = 105;
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[8] ^ 0x5A);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value3), P_9);
		RenderSettings.skybox = ActivatorOpenRead;
		int num2 = (OtherOrganizationSidgetXML ? 1 : 0) * 1 + 52;
		P_0 = num2;
	}

	private static void getParamValuesgetKeyPair(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		Camera main = Camera.main;
		P_8 = main;
		int num = ((!getFaultCodeAccountEnterpriseAdminsSid(P_8)) ? 1 : 0) * 3 + 65;
		P_0 = num;
	}

	private unsafe static void DeclaredConstructorsMetadataSectionRequestedExecutionLevelUIAccess()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref StaticMethodOnlyIsOut.IsPinnedProcessID);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 95;
		int num4 = 95;
		num4 = 95;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator enumerator = default;
		getDefaultInterfaceBegin getDefaultInterfaceBegin2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 1046:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 2;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 120 + num9 * 64 + 8 + num2);
							num11 = *(int*)(ptr + 120 + num9 * 64 + num2);
							if (num6 < num10 + num11)
							{
								if (num10 <= num6)
								{
									break;
								}
								num8 = num9 - 1;
							}
							else
							{
								num7 = num9 + 1;
							}
						}
						int num12 = num9;
						int num13 = *(int*)(ptr + 120 + num12 * 64 + 40 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[1] == 0)
								{
									int num16 = (int)array[5];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 24 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 312 + num9 * 56 + 8 + num2);
											num7 = *(int*)(ptr + 312 + num9 * 56 + num2);
											if (num18 < num8 + num7)
											{
												if (num8 <= num18)
												{
													break;
												}
												num10 = num9 - 1;
											}
											else
											{
												num11 = num9 + 1;
											}
										}
										num13 = num9;
										num12 = *(int*)(ptr + 312 + num13 * 56 + 40 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[0];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[4];
									if (num19 != 2 && num19 != 0 && num19 == 1)
									{
										break;
									}
									int num20 = (int)array[5];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 24 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 312 + num9 * 56 + 8 + num2);
											num11 = *(int*)(ptr + 312 + num9 * 56 + num2);
											if (num6 < num10 + num11)
											{
												if (num10 <= num6)
												{
													break;
												}
												num8 = num9 - 1;
											}
											else
											{
												num7 = num9 + 1;
											}
										}
										num12 = num9;
										num13 = *(int*)(ptr + 312 + num12 * 56 + 40 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[0];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + num2);
									if (0 != num8)
									{
										goto IL_06f5;
									}
									num7 = *(int*)(ptr + num6 + 40 + num2);
									if (num7 != -1)
									{
										object obj = array2[num7];
										if (obj == null)
										{
											array2[num7] = Type.GetTypeFromHandle(array3[num7]);
											obj = array2[num7];
										}
										if (!((Type)obj).IsInstanceOfType((object?)ex))
										{
											num6 = *(int*)(ptr + num6 + 48 + num2);
											continue;
										}
									}
									goto IL_075c;
								}
								num14 = *(int*)(ptr + num14 + 8 + num2);
								continue;
							}
							goto IL_0628;
							IL_06f5:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 8 + num2);
								continue;
							}
							goto IL_0878;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[5] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + num2);
							if (0 != num22)
							{
								goto IL_01e2;
							}
							num14 = *(int*)(ptr + num5 + 40 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[3]))
								{
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_023d;
						}
						goto IL_03f7;
						IL_03f7:
						array = (object[])array[0];
						ex = (Exception)array4[3];
						num23 = (int)array4[6];
						continue;
						IL_075c:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 8 + num2) + 8 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 32 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[1] = 1;
								array4[0] = array;
								array4[3] = ex;
								array4[6] = num15;
								array4[5] = num18;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 32 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 40 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 32 + num2);
								array4 = new object[8];
								array4[1] = 1;
								array4[0] = array;
								array4[3] = ex;
								array4[6] = num15;
								array4[5] = num9;
								array4[2] = num18;
								array4[4] = 0;
								array = array4;
								num3 = *(int*)(ptr + num9 + 32 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 8 + num2);
						}
						break;
						IL_023d:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 8 + num2) + 8 + num2);
						num15 = (int)array4[6];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 32 + num2);
								ex2 = (Exception)array4[3];
								array = (object[])array[0];
								array5 = new object[8];
								array5[1] = 1;
								array5[0] = array;
								array5[3] = array4[3];
								array5[6] = (int)array4[6];
								array5[5] = num13;
								array5[4] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 32 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 40 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 32 + num2);
								array = (object[])array[0];
								array5 = new object[8];
								array5[1] = 1;
								array5[0] = array;
								array5[3] = array4[3];
								array5[6] = (int)array4[6];
								array5[5] = num19;
								array5[2] = num13;
								array5[4] = 0;
								array = array5;
								num3 = *(int*)(ptr + num19 + 32 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 8 + num2);
						}
						break;
						IL_0878:
						num24 = *(int*)(ptr + num6 + 24 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[1] = 1;
						array4[0] = array;
						array4[3] = ex;
						array4[6] = num15;
						array4[5] = num6;
						array4[4] = 1;
						array = array4;
						num3 = *(int*)(ptr + num6 + 24 + num2);
						break;
						IL_0628:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 40 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 8 + num2);
						}
						num18 = *(int*)(ptr + num12 + 32 + num2);
						array4 = new object[8];
						array4[1] = 1;
						array4[0] = array;
						array4[3] = ex;
						array4[6] = num15;
						array4[5] = -1;
						array4[2] = -1;
						array4[4] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 32 + num2);
						break;
						IL_01e2:
						if (1 != num22)
						{
							goto IL_03f7;
						}
						num6 = *(int*)(ptr + num5 + 24 + num2);
						ex2 = (Exception)array4[3];
						array = (object[])array[0];
						array5 = new object[8];
						array5[1] = 1;
						array5[0] = array;
						array5[3] = array4[3];
						array5[6] = (int)array4[6];
						array5[5] = num5;
						array5[4] = 1;
						array = array5;
						num3 = *(int*)(ptr + num5 + 24 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					int num27;
					int num19;
					int num9;
					int num15;
					int num10;
					int num22;
					int num14;
					switch (num4)
					{
					case 0:
						num4 = 95;
						return;
					case 4:
						num4 = 95;
						if ((int)array[1] != 0)
						{
							num10 = (int)array[2];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 8 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[5] + 8 + num2) + 8 + num2);
							}
							while (true)
							{
								if (num15 == num22)
								{
									if (num10 == -1)
									{
										num25 = 1;
										throw ex;
									}
									Exception ex3 = (Exception)array[3];
									num19 = *(int*)(ptr + num10 + 32 + num2);
									ex2 = ex3;
									array = (object[])array[0];
									object[] array4 = new object[8];
									array4[1] = 1;
									array4[0] = array;
									array4[3] = ex3;
									array4[5] = num10;
									array4[4] = 2;
									array = array4;
									num3 = *(int*)(ptr + num10 + 32 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 40 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 32 + num2);
									array[5] = num9;
									array[4] = 0;
									num3 = *(int*)(ptr + num9 + 32 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 8 + num2);
							}
							continue;
						}
						num14 = (int)array[7];
						array = (object[])array[0];
						num27 = num14;
						break;
					case 3:
						num4 = 95;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num3])(ref num3, ref num4, ref num26, ex2, ref enumerator, ref getDefaultInterfaceBegin2);
						continue;
					}
					int num12 = num3;
					num22 = num12;
					num14 = 0;
					int num5 = 2;
					int num8;
					int num7;
					int num6;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 120 + num6 * 64 + 8 + num2);
						num8 = *(int*)(ptr + 120 + num6 * 64 + num2);
						if (num22 < num7 + num8)
						{
							if (num7 <= num22)
							{
								break;
							}
							num5 = num6 - 1;
						}
						else
						{
							num14 = num6 + 1;
						}
					}
					num15 = num6;
					num19 = *(int*)(ptr + 120 + num15 * 64 + 40 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 120 + num5 * 64 + 8 + num2);
						num22 = *(int*)(ptr + 120 + num5 * 64 + num2);
						if (num8 < num14 + num22)
						{
							if (num14 <= num8)
							{
								break;
							}
							num6 = num5 - 1;
						}
						else
						{
							num7 = num5 + 1;
						}
					}
					num15 = num5;
					num9 = *(int*)(ptr + 120 + num15 * 64 + 40 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 312 + num6 * 56 + 8 + num2);
						num8 = *(int*)(ptr + 312 + num6 * 56 + num2);
						if (num22 < num7 + num8)
						{
							if (num7 <= num22)
							{
								break;
							}
							num5 = num6 - 1;
						}
						else
						{
							num14 = num6 + 1;
						}
					}
					num15 = num6;
					num10 = *(int*)(ptr + 312 + num15 * 56 + 40 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[1] != 0)
						{
							int num28 = (int)array[5];
							int num29;
							if (num13 == -1)
							{
								num29 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 24 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 312 + num6 * 56 + 8 + num2);
									num14 = *(int*)(ptr + 312 + num6 * 56 + num2);
									if (num11 < num5 + num14)
									{
										if (num5 <= num11)
										{
											break;
										}
										num7 = num6 - 1;
									}
									else
									{
										num8 = num6 + 1;
									}
								}
								num10 = num6;
								num15 = *(int*)(ptr + 312 + num10 * 56 + 40 + num2);
								num29 = num15;
							}
							if (num28 == num29)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 8 + num2);
										continue;
									}
									goto IL_0b0c;
								}
								num3 = num27;
								break;
							}
							if ((int)array[5] == num9)
							{
								num3 = num27;
								break;
							}
							array = (object[])array[0];
							continue;
						}
						num22 = num19;
						while (num22 != num13)
						{
							if (num22 != -1)
							{
								num22 = *(int*)(ptr + num22 + 8 + num2);
								continue;
							}
							goto IL_0bd5;
						}
						num3 = num27;
						break;
						IL_0b0c:
						num10 = *(int*)(ptr + num13 + 40 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 32 + num2);
							object[] array4 = new object[8];
							array4[1] = 0;
							array4[0] = array;
							array4[7] = num27;
							array4[5] = num10;
							array4[4] = 0;
							array = array4;
							num3 = *(int*)(ptr + num10 + 32 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 8 + num2);
						continue;
						IL_0bd5:
						num14 = *(int*)(ptr + num13 + 40 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 32 + num2);
							object[] array4 = new object[8];
							array4[1] = 0;
							array4[0] = array;
							array4[7] = num27;
							array4[5] = num14;
							array4[4] = 0;
							array = array4;
							num3 = *(int*)(ptr + num14 + 32 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 8 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try001a_dispatch = 1046;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void SECURITYATTRIBUTESGetNativeOverlappedState(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RenderSettings.fog = KOREAgetCategoryMembershipSection;
		RenderSettings.fogColor = getFailureFUNCFLAGS;
		RenderSettings.fogMode = AdjustPrivilegesgetPublisher;
		RenderSettings.fogStartDistance = getSpinCountIdnMapping;
		RenderSettings.fogEndDistance = SoapNotationDYM;
		RenderSettings.fogDensity = BarrierPhaseFinishedUNICODEINTPTRSTRING;
		RenderSettings.skybox = IsSymbolObsoleteAttribute;
		IManifestParseErrorCallbackgetMaxCharCount();
		Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator enumerator = AltDirectorySeparatorCharGetRawConstantValue.Values.GetEnumerator();
		P_4 = enumerator;
		P_0 = 96;
	}

	private static void SetBindOptionsgetCreate(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		RemoveNamedPermissionSetProcessorValid = false;
		int num = (((Object)(object)P_4.shader == (Object)null) ? 1 : 0) * 1 + 39;
		P_0 = num;
	}

	private unsafe static Color PausinggetOSArchitecture(ColorRGBA value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int num = 125;
		int num2 = 125;
		num2 = 125;
		Color result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ColorRGBA, Color>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, value);
		}
		num2 = 125;
		return result;
	}

	private static void ProviderNameCopy(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		GetCurrentIndexgetErrorReportUrl(P_4, P_3);
		int num = ((!((Object)(object)ActivatorOpenRead == (Object)null)) ? 1 : 0) * 1 + 48;
		P_0 = num;
	}

	private static void ManagedEventRegistrationImplStreamWriter(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		P_1 = 0;
	}

	private static float getResolverKeyValuePair(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5)
	{
		float result = Mathf.Clamp01(CGUI.GetFogDensityValue() * 8f);
		P_1 = 0;
		return result;
	}

	private static void getEntryPointgetIllogicalCallContext(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		P_1 = 0;
	}

	private static void SpacebarcontinuationId(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (P_4.shader.isSupported ? 1 : 0) * 3 + 40;
		P_0 = num;
	}

	private static void FullTrustAllIntPtr(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		Camera[] array = Il2CppArrayBase<Camera>.op_Implicit(Resources.FindObjectsOfTypeAll<Camera>());
		P_4 = array;
		P_1 = 4;
		P_2 = 75;
	}

	private static void fullPathScheme(ref int P_0, ref int P_1, ref int P_2)
	{
		ArgRegKeyDelHiveLineSeparator = Time.unscaledTime + 0.75f;
		DynamicGI.UpdateEnvironment();
		P_1 = 0;
	}

	private static void getIsCompliantSecurityException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		((IDisposable)P_4/*cast due to constrained. prefix*/).Dispose();
		P_1 = 4;
	}

	private unsafe static void ReadCacheParamArrayAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		object obj;
		object value = (obj = new char[9]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[1] ^ 0x62);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[2] ^ 0xE);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[3] ^ 0x18);
		((short[])P_6)[4] = 111;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[5] ^ 0xC8);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[6] ^ 0x88);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[7] ^ 0x5F);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetByIndexaddProgressChanged.IsValueFaultedLocalSignatureMetadataToken))[8] ^ 0xCD);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value), Mathf.Max(0f, CGUI.GetSkyboxExposure()));
		object value2 = (obj = new char[6]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref SpinWaitNextSpinWillYieldgetNow.CompatibleFrameworksMetadataEntryFieldIdGenerateIV))[0] ^ 0x18);
		((short[])P_6)[1] = 83;
		((short[])P_6)[2] = 112;
		((short[])P_6)[3] = 101;
		((short[])P_6)[4] = 101;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref SpinWaitNextSpinWillYieldgetNow.CompatibleFrameworksMetadataEntryFieldIdGenerateIV))[5] ^ 0x90);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value2), CGUI.GetSkyboxAnimationSpeed());
		object value3 = (obj = new char[15]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[0] ^ 0x31);
		((short[])P_6)[1] = 65;
		((short[])P_6)[2] = 110;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[3] ^ 0xE);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[4] ^ 0x43);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[5] ^ 0x5E);
		((short[])P_6)[6] = 116;
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[7] ^ 0xC3);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[8] ^ 0x1E);
		((short[])P_6)[9] = 110;
		((short[])P_6)[10] = 83;
		((short[])P_6)[11] = 112;
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[12] ^ 0x4C);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[13] ^ 0x7E);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref RenewalSequentialScan.cVarsTokenSource))[14] ^ 0xE1);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value3), CGUI.GetSkyboxAnimationSpeed());
		float num = Mathf.Repeat(Time.unscaledTime * CGUI.GetSkyboxRotationSpeed(), 360f);
		P_9 = num;
		object value4 = (obj = new char[9]);
		P_6 = obj;
		((short[])P_6)[0] = 95;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[1] ^ 0x5A);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[2] ^ 0xBC);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[3] ^ 0x3E);
		((short[])P_6)[4] = 97;
		((short[])P_6)[5] = 116;
		((short[])P_6)[6] = 105;
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref getAsDispatchEncodingInfo.OpenWaitHandleExtensions))[8] ^ 0x5A);
		DeploymentMetadataMaximumAgeConfig(new string((char[]?)value4), P_9);
		RenderSettings.skybox = ActivatorOpenRead;
		int num2 = (OtherOrganizationSidgetXML ? 1 : 0) * 1 + 52;
		P_0 = num2;
	}

	private unsafe static void ShortInlineBrTargetInternalParseStateE(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref int P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		DeclaredConstructorsMetadataSectionRequestedExecutionLevelUIAccess();
		setScopeAsyncReplySink(preserveSceneHandle: true);
		getDateTimeFormatgetUseNetCoreTimer = P_3.handle;
		ArgRegKeyDelHiveLineSeparator = 0f;
		IIDIEnumSTOREASSEMBLYDllNotFoundException = 0f;
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(43, 3);
		object obj;
		object value = (obj = new char[29]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[0] ^ 0x62);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[1] ^ 0xF);
		((short[])P_6)[2] = 117;
		((short[])P_6)[3] = 115;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[4] ^ 0xA2);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[5] ^ 0x40);
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = 87;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[8] ^ 0x63);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[9] ^ 0x7B);
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[10] ^ 0x63);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[11] ^ 0x3E);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[12] ^ 0x2E);
		((short[])P_6)[13] = 32;
		((short[])P_6)[14] = 83;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[15] ^ 0x83);
		((short[])P_6)[16] = 101;
		((short[])P_6)[17] = 110;
		((short[])P_6)[18] = 101;
		((short[])P_6)[19] = 32;
		((short[])P_6)[20] = 99;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[21] ^ 0x60);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[22] ^ 0x7C);
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[23] ^ 0xA1);
		((short[])P_6)[24] = 103;
		((short[])P_6)[25] = 101;
		((short[])P_6)[26] = 100;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[27] ^ 0xF3);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref ExpandEnvironmentVariablesDXNNY.RequestedExecutionLevelUIAccessgetOperations))[28] ^ 0x81);
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_4);
		object value2 = (obj = new char[4]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[0] ^ 0xF9);
		((short[])P_6)[1] = 45;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[2] ^ 0xAD);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref NullableComparergetPropertyType.BrowserRefreshAtId))[3] ^ 0xF4);
		P_5.AppendLiteral(new string((char[]?)value2));
		P_5.AppendFormatted(getDateTimeFormatgetUseNetCoreTimer);
		object value3 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[0] ^ 0x69);
		((short[])P_6)[1] = 32;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[2] ^ 0x21);
		((short[])P_6)[3] = 97;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[4] ^ 0x7D);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[5] ^ 0xAC);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[6] ^ 0xF);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultGrantSetExclude.ObjectComposedOfNoStaticMembers))[7] ^ 0x80);
		P_5.AppendLiteral(new string((char[]?)value3));
		P_5.AppendFormatted(P_3.name);
		object value4 = (obj = new char[2]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 46;
		P_5.AppendLiteral(new string((char[]?)value4));
		logger.Msg(P_5.ToStringAndClear());
		P_1 = 0;
	}

	private static void MemberInfoSerializationHolderAddClaims(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref int P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Scene activeScene = SceneManager.GetActiveScene();
		P_3 = activeScene;
		int num = (((P_3.handle == getDateTimeFormatgetUseNetCoreTimer) ? 1 : 0) + -1) * -1 * 1 + 9;
		P_0 = num;
	}

	private static void XMLCurrentConfig(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		P_8.backgroundColor = P_5;
		P_1 = 0;
	}

	private static void getPositiveSignServerIdentityObject(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		getDefaultInterfaceBegin current = P_4.Current;
		P_5 = current;
		int num = ((P_5 == null) ? 1 : 0) * 2 + 98;
		P_0 = num;
	}

	private static float CriticalFinalizerObjectPrinter(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5)
	{
		float num = CGUI.GetFogStartValue();
		P_4 = num;
		float num2 = Mathf.Max(P_4 + 0.1f, (float)CGUI.GetFogEndValue()) - P_4;
		P_5 = num2;
		float result = Mathf.Clamp01(1f - P_5 / 150f);
		P_1 = 0;
		return result;
	}

	private static void GetPrimaryInteropAssemblyBelowNormal(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		int num = (((Object)(object)P_5.Camera == (Object)null) ? 1 : 0) * 1 + 99;
		P_0 = num;
	}

	private unsafe static Color KoreanLunisolarCalendarCMSFILEFLAG(Color color, float multiplier)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int num = 124;
		int num2 = 124;
		num2 = 124;
		Color result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Color, float, Color>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, color, multiplier);
		}
		num2 = 124;
		return result;
	}

	private static void PurgeAccessControlReadOnlyDictionaryKeyCollection(ref int P_0, ref int P_1, ref int P_2, ref int P_3, Camera P_4)
	{
		P_1 = 0;
	}

	private static void TryTakeGetTypedObjectForIUnknown(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		P_1 = 3;
		P_2 = 103;
	}

	private static void GetParamCustDataAsyncLocal(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		float num = CGUI.GetFogStartValue();
		P_5 = num;
		float fogEndDistance = Mathf.Max(P_5 + 0.1f, (float)CGUI.GetFogEndValue());
		RenderSettings.fogMode = (FogMode)1;
		RenderSettings.fogStartDistance = P_5;
		RenderSettings.fogEndDistance = fogEndDistance;
		P_1 = 0;
	}

	private static void TraceSynchronousWorkGetTypeInfoName(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		P_1 = 0;
	}

	private unsafe static void MarshalCookiegetCertificate(bool force = false)
	{
		RuntimeTypeHandle[] array = new RuntimeTypeHandle[1];
		Type[] array2 = new Type[1];
		array[0] = typeof(object).TypeHandle;
		byte* ptr = (byte*)Unsafe.AsPointer(ref SafeCertStoreHandlesetRenewalTime.FormatterAssemblyStyleBytesUnknown);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 69;
		int num4 = 69;
		num4 = 69;
		int try0036_dispatch = -1;
		object[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		Camera[] array6 = default;
		Camera[] array7 = default;
		int num27 = default;
		Camera val = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0036_dispatch)
				{
				case 758:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 2;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 136 + num9 * 40 + 16 + num2);
							num11 = *(int*)(ptr + 136 + num9 * 40 + num2);
							if (num6 < num10 + num11)
							{
								if (num10 <= num6)
								{
									break;
								}
								num8 = num9 - 1;
							}
							else
							{
								num7 = num9 + 1;
							}
						}
						int num12 = num9;
						int num13 = *(int*)(ptr + 136 + num12 * 40 + 8 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array3 != null)
							{
								if ((int)array3[3] == 0)
								{
									int num16 = (int)array3[0];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 56 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 256 + num9 * 72 + 24 + num2);
											num7 = *(int*)(ptr + 256 + num9 * 72 + 8 + num2);
											if (num18 < num8 + num7)
											{
												if (num8 <= num18)
												{
													break;
												}
												num10 = num9 - 1;
											}
											else
											{
												num11 = num9 + 1;
											}
										}
										num13 = num9;
										num12 = *(int*)(ptr + 256 + num13 * 72 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array3 = (object[])array3[1];
										continue;
									}
								}
								else
								{
									int num19 = (int)array3[7];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array3[0];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 56 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 256 + num9 * 72 + 24 + num2);
											num11 = *(int*)(ptr + 256 + num9 * 72 + 8 + num2);
											if (num6 < num10 + num11)
											{
												if (num10 <= num6)
												{
													break;
												}
												num8 = num9 - 1;
											}
											else
											{
												num7 = num9 + 1;
											}
										}
										num12 = num9;
										num13 = *(int*)(ptr + 256 + num12 * 72 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array3 = (object[])array3[1];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 8 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 8 + num2);
									if (2 != num8)
									{
										goto IL_05f5;
									}
									num7 = *(int*)(ptr + num6 + num2);
									if (num7 != -1)
									{
										object obj = array2[num7];
										if (obj == null)
										{
											array2[num7] = Type.GetTypeFromHandle(array[num7]);
											obj = array2[num7];
										}
										if (!((Type)obj).IsInstanceOfType((object?)ex))
										{
											num6 = *(int*)(ptr + num6 + 40 + num2);
											continue;
										}
									}
									goto IL_0659;
								}
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_051d;
							IL_05f5:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_077f;
						}
						object[] array4 = array3;
						num5 = *(int*)(ptr + (int)array4[0] + 40 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 8 + num2);
							if (2 != num22)
							{
								goto IL_00b7;
							}
							num14 = *(int*)(ptr + num5 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[2]))
								{
									num5 = *(int*)(ptr + num5 + 40 + num2);
									continue;
								}
							}
							goto IL_010d;
						}
						goto IL_02d7;
						IL_02d7:
						array3 = (object[])array3[1];
						ex = (Exception)array4[2];
						num23 = (int)array4[5];
						continue;
						IL_0659:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 24 + num2) + 24 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 56 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[3] = 1;
								array4[1] = array3;
								array4[2] = ex;
								array4[5] = num15;
								array4[0] = num18;
								array4[7] = 2;
								array3 = array4;
								num3 = *(int*)(ptr + num18 + 56 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 56 + num2);
								array4 = new object[8];
								array4[3] = 1;
								array4[1] = array3;
								array4[2] = ex;
								array4[5] = num15;
								array4[0] = num9;
								array4[4] = num18;
								array4[7] = 1;
								array3 = array4;
								num3 = *(int*)(ptr + num9 + 56 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 24 + num2);
						}
						break;
						IL_010d:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 24 + num2) + 24 + num2);
						num15 = (int)array4[5];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 56 + num2);
								ex2 = (Exception)array4[2];
								array3 = (object[])array3[1];
								array5 = new object[8];
								array5[3] = 1;
								array5[1] = array3;
								array5[2] = array4[2];
								array5[5] = (int)array4[5];
								array5[0] = num13;
								array5[7] = 2;
								array3 = array5;
								num3 = *(int*)(ptr + num13 + 56 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 56 + num2);
								array3 = (object[])array3[1];
								array5 = new object[8];
								array5[3] = 1;
								array5[1] = array3;
								array5[2] = array4[2];
								array5[5] = (int)array4[5];
								array5[0] = num19;
								array5[4] = num13;
								array5[7] = 1;
								array3 = array5;
								num3 = *(int*)(ptr + num19 + 56 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 24 + num2);
						}
						break;
						IL_077f:
						num24 = *(int*)(ptr + num6 + 16 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[3] = 1;
						array4[1] = array3;
						array4[2] = ex;
						array4[5] = num15;
						array4[0] = num6;
						array4[7] = 0;
						array3 = array4;
						num3 = *(int*)(ptr + num6 + 16 + num2);
						break;
						IL_051d:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
						}
						num18 = *(int*)(ptr + num12 + 56 + num2);
						array4 = new object[8];
						array4[3] = 1;
						array4[1] = array3;
						array4[2] = ex;
						array4[5] = num15;
						array4[0] = -1;
						array4[4] = -1;
						array4[7] = 2;
						array3 = array4;
						num3 = *(int*)(ptr + num12 + 56 + num2);
						break;
						IL_00b7:
						if (0 != num22)
						{
							goto IL_02d7;
						}
						num6 = *(int*)(ptr + num5 + 16 + num2);
						ex2 = (Exception)array4[2];
						array3 = (object[])array3[1];
						array5 = new object[8];
						array5[3] = 1;
						array5[1] = array3;
						array5[2] = array4[2];
						array5[5] = (int)array4[5];
						array5[0] = num5;
						array5[7] = 0;
						array3 = array5;
						num3 = *(int*)(ptr + num5 + 16 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 69;
						return;
					case 4:
					{
						num4 = 69;
						int num14 = num26;
						int num28 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 2;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 136 + num6 * 40 + 16 + num2);
							num8 = *(int*)(ptr + 136 + num6 * 40 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						int num15 = num6;
						int num19 = *(int*)(ptr + 136 + num15 * 40 + 8 + num2);
						int num13 = num19;
						num8 = num28;
						num7 = 0;
						num6 = 2;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 136 + num5 * 40 + 16 + num2);
							num22 = *(int*)(ptr + 136 + num5 * 40 + num2);
							if (num8 < num14 + num22)
							{
								if (num14 <= num8)
								{
									break;
								}
								num6 = num5 - 1;
							}
							else
							{
								num7 = num5 + 1;
							}
						}
						num15 = num5;
						int num9 = *(int*)(ptr + 136 + num15 * 40 + 8 + num2);
						num19 = num9;
						num22 = num28;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 256 + num6 * 72 + 24 + num2);
							num8 = *(int*)(ptr + 256 + num6 * 72 + 8 + num2);
							if (num22 < num7 + num8)
							{
								if (num7 <= num22)
								{
									break;
								}
								num5 = num6 - 1;
							}
							else
							{
								num14 = num6 + 1;
							}
						}
						num15 = num6;
						int num10 = *(int*)(ptr + 256 + num15 * 72 + num2);
						num9 = num10;
						while (true)
						{
							if (array3 != null && (int)array3[3] != 0)
							{
								int num29 = (int)array3[0];
								int num30;
								if (num13 == -1)
								{
									num30 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 56 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 256 + num6 * 72 + 24 + num2);
										num14 = *(int*)(ptr + 256 + num6 * 72 + 8 + num2);
										if (num11 < num5 + num14)
										{
											if (num5 <= num11)
											{
												break;
											}
											num7 = num6 - 1;
										}
										else
										{
											num8 = num6 + 1;
										}
									}
									num10 = num6;
									num15 = *(int*)(ptr + 256 + num10 * 72 + num2);
									num30 = num15;
								}
								if (num29 == num30)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 24 + num2);
											continue;
										}
										goto IL_0a39;
									}
									num3 = num28;
									break;
								}
								if ((int)array3[0] == num9)
								{
									num3 = num28;
									break;
								}
								array3 = (object[])array3[1];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 24 + num2);
									continue;
								}
								goto IL_0b09;
							}
							num3 = num28;
							break;
							IL_0a39:
							num10 = *(int*)(ptr + num13 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 56 + num2);
								object[] array4 = new object[8];
								array4[3] = 0;
								array4[1] = array3;
								array4[6] = num28;
								array4[0] = num10;
								array4[7] = 1;
								array3 = array4;
								num3 = *(int*)(ptr + num10 + 56 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
							continue;
							IL_0b09:
							num14 = *(int*)(ptr + num13 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 56 + num2);
								object[] array4 = new object[8];
								array4[3] = 0;
								array4[1] = array3;
								array4[6] = num28;
								array4[0] = num14;
								array4[7] = 1;
								array3 = array4;
								num3 = *(int*)(ptr + num14 + 56 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num3])(ref num3, ref num4, ref num26, ex2, ref array6, ref array7, ref num27, ref val, ref defaultInterpolatedStringHandler, ref obj3, force);
						break;
					}
				}
			}
			catch (Exception ex3)
			{
				if (num25 != 1)
				{
					ex = ex3;
					num23 = -1;
					try0036_dispatch = 758;
					continue;
				}
				throw ex3;
			}
		}
	}

	private static void GCSettingsGenericIdentity(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		IsSingleByteAddOnLogMessage = false;
		GetCustDataICspAsymmetricAlgorithm();
		ThreadStategetControlThread();
		RemoveAuditSpecificBaseUtcOffset();
		P_1 = 5;
	}

	private static void ThreadPoolGlobalsBeginEndAwaitableAdapter(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref float P_4, ref Color P_5, ref float P_6, ref object P_7)
	{
		int num = (CGUI.IsCustomWorldFogEnabled() ? 1 : 0) * 1 + 24;
		P_0 = num;
	}

	private static void SynchronizationContextNoFlowDelay(ref int P_0, ref int P_1, ref int P_2, string P_3, float P_4)
	{
		int num = ((!ActivatorOpenRead.HasProperty(P_3)) ? 1 : 0) * 1 + 115;
		P_0 = num;
	}

	private static Color setTypeInformationNonUniqueAuthority(ref int P_0, ref int P_1, ref int P_2, Color P_3, float P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Color result = new Color(Mathf.Clamp01(P_3.r * P_4), Mathf.Clamp01(P_3.g * P_4), Mathf.Clamp01(P_3.b * P_4), 1f);
		P_1 = 0;
		return result;
	}

	private static void PublicValueCount(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!((Object)(object)ActivatorOpenRead != (Object)null)) ? 1 : 0) * 1 + 122;
		P_0 = num;
	}

	private unsafe static string getIsCompatibilityBehaviorDefinedappendNewLine(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref object P_4)
	{
		object obj;
		object value = (obj = new char[9]);
		P_4 = obj;
		((short[])P_4)[0] = 60;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref setCustomErrorsModeUserInteractive.WriteByteRequestedExecutionLevel))[1] ^ 0xFF);
		((short[])P_4)[2] = 110;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref setCustomErrorsModeUserInteractive.WriteByteRequestedExecutionLevel))[3] ^ 0x94);
		((short[])P_4)[4] = 97;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref setCustomErrorsModeUserInteractive.WriteByteRequestedExecutionLevel))[5] ^ 0x2F);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref setCustomErrorsModeUserInteractive.WriteByteRequestedExecutionLevel))[6] ^ 0x79);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref setCustomErrorsModeUserInteractive.WriteByteRequestedExecutionLevel))[7] ^ 0x99);
		((short[])P_4)[8] = 62;
		string result = new string((char[]?)value);
		P_1 = 0;
		return result;
	}

	private static void ArrayListEnumeratorObjectWithMapTypedAssemId(ref int P_0, ref int P_1, ref int P_2, ref int P_3, Camera P_4)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AltDirectorySeparatorCharGetRawConstantValue.Add(P_3, new getDefaultInterfaceBegin(P_4, P_4.clearFlags, P_4.backgroundColor));
		P_1 = 0;
	}

	private static void getCurrentRegionIsAnonymous(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SHACryptoServiceProvidergetIsNotPublic(P_7);
		P_7.clearFlags = (CameraClearFlags)((!P_4) ? 1 : 2);
		int num = ((!P_4) ? 1 : 0) * 1 + 61;
		P_0 = num;
	}

	private static void ArgumentOutOfRangeIndexCMSUSAGEPATTERNSCOPEAPPLICATION(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera[] P_4, ref Camera[] P_5, ref int P_6, ref Camera P_7, ref DefaultInterpolatedStringHandler P_8, ref object P_9, bool P_10)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -5 + 83;
		P_0 = num2;
	}

	private static void IsSystemgetMemberName(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5)
	{
		RenderSettings.fogMode = (FogMode)2;
		RenderSettings.fogDensity = Mathf.Clamp(CGUI.GetFogDensityValue(), 0f, 1f);
		P_1 = 0;
	}

	private static void getFilterLevelNotImplementedException(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		int num = ((!((Object)(object)ActivatorOpenRead == (Object)null)) ? 1 : 0) * 1 + 48;
		P_0 = num;
	}

	private static void DSASignatureFormatterCompletedTask(ref int P_0, ref int P_1, ref int P_2, bool P_3)
	{
		getDateTimeFormatgetUseNetCoreTimer = int.MinValue;
		P_1 = 0;
	}

	private static void GetApplicationStateFilesystemLocationRevertDeny(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		int customSkyboxMode = CGUI.GetCustomSkyboxMode();
		P_3 = customSkyboxMode;
		int num = ((!CGUI.IsBlendCameraBackgroundEnabled()) ? 1 : 0) * 1 + 56;
		P_0 = num;
	}

	private static void IEnumSTORECATEGORYIndexOfAny(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		TypeNameICustomProperty();
		DynamicGI.UpdateEnvironment();
		P_1 = 0;
	}

	private static void grfModeprimes(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator P_4, ref getDefaultInterfaceBegin P_5)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		P_5.Camera.clearFlags = P_5.ClearFlags;
		P_5.Camera.backgroundColor = P_5.BackgroundColor;
		int num = (P_4.MoveNext() ? 1 : 0) * -4 + 101;
		P_0 = num;
	}

	private static void GetLastWinErrorGetConnectAccessRules(ref int P_0, ref int P_1, ref int P_2, string P_3, Color P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ActivatorOpenRead.SetColor(P_3, P_4);
		P_1 = 0;
	}

	private static void ThreadPoolBoundHandleSafeArrayRankMismatchException(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void TBStrsetPrimaryIdentitySelector(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		ChangeIUnknownSafeHandle.RemoveAt(P_6);
		P_0 = 62;
	}

	private static void MaxGenerationGetBuffer(ref int P_0, ref int P_1, ref int P_2, string P_3, Color P_4)
	{
		P_1 = 0;
	}

	private static void DynamicScopeFromXml(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref DefaultInterpolatedStringHandler P_7, ref Color P_8, ref float P_9, ref DefaultInterpolatedStringHandler P_10)
	{
		TypeNameICustomProperty();
		RenderSettings.skybox = IsSymbolObsoleteAttribute;
		NumSpaceFalse = 0;
		OtherOrganizationSidgetXML = false;
		P_1 = 0;
	}

	private static void SerObjectInfoCacheDequeue(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		AssetsController.Initialize();
		int num = (IsSingleByteAddOnLogMessage ? 1 : 0) * 1 + 2;
		P_0 = num;
	}

	private unsafe static bool getFaultCodeAccountEnterpriseAdminsSid(Camera camera)
	{
		int num = 84;
		int num2 = 84;
		num2 = 84;
		bool result = default;
		int num3 = default;
		Scene val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[num])(ref num, ref num2, ref num3, ref val, camera);
		}
		num2 = 84;
		return result;
	}

	private static void SystemDefaultCharSizeGetPInvokeMap(ref int P_0, ref int P_1, ref int P_2, bool P_3)
	{
		P_1 = 0;
	}

	private unsafe static void getDigestMethodTopDirectoryOnly(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		DeclaredConstructorsMetadataSectionRequestedExecutionLevelUIAccess();
		setScopeAsyncReplySink(preserveSceneHandle: false);
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[30]);
		P_3 = obj;
		((short[])P_3)[0] = 91;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[1] ^ 0x40);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[3] ^ 0xE3);
		((short[])P_3)[4] = 116;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[5] ^ 0xD);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[6] ^ 0xD9);
		((short[])P_3)[7] = 87;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[8] ^ 0x49);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[9] ^ 0x3D);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[10] ^ 0xD);
		((short[])P_3)[11] = 100;
		((short[])P_3)[12] = 93;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[13] ^ 0x14);
		((short[])P_3)[14] = 82;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[15] ^ 0xDA);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[16] ^ 0x64);
		((short[])P_3)[17] = 116;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[18] ^ 0xD5);
		((short[])P_3)[19] = 114;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[20] ^ 0x94);
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[21] ^ 5);
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[22] ^ 0xD9);
		((short[])P_3)[23] = 115;
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[24] ^ 0xC1);
		((short[])P_3)[25] = 101;
		((short[])P_3)[26] = 110;
		((short[])P_3)[27] = 101;
		((short[])P_3)[28] = 32;
		((short[])P_3)[29] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTableMappingEntrygetObjectType.DividegetHostExecutionContextManager))[29] ^ 7);
		string text = new string((char[]?)value);
		string text2 = IStackWalkgetSystemDirectory();
		object value2 = (obj = new char[2]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref IsValueTypeGetChar.CharEnumeratorInitializeLifetimeService))[1] ^ 0x57);
		logger.Msg(text + text2 + new string((char[]?)value2));
		P_1 = 0;
	}

	private unsafe static void getSupportsDynamicPartitionssetQuota(ref int P_0, ref int P_1, ref int P_2, ref DefaultInterpolatedStringHandler P_3, ref object P_4)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		KOREAgetCategoryMembershipSection = RenderSettings.fog;
		getFailureFUNCFLAGS = RenderSettings.fogColor;
		AdjustPrivilegesgetPublisher = RenderSettings.fogMode;
		getSpinCountIdnMapping = RenderSettings.fogStartDistance;
		SoapNotationDYM = RenderSettings.fogEndDistance;
		BarrierPhaseFinishedUNICODEINTPTRSTRING = RenderSettings.fogDensity;
		IsSymbolObsoleteAttribute = RenderSettings.skybox;
		getIsSystemAclCanonicalCancellationTokenRegistration = RenderSettings.ambientMode;
		ReturnParameterProcessorValid = RenderSettings.ambientLight;
		ReferencedAssemblyArglist = RenderSettings.ambientSkyColor;
		LUIDANDATTRIBUTESgetIsPrimitive = RenderSettings.ambientEquatorColor;
		TraverseelemdescFunc = RenderSettings.ambientGroundColor;
		TimeoutSupportsDaylightSavingTime = RenderSettings.ambientIntensity;
		getModuleVersionIdAccessControlActions = RenderSettings.reflectionIntensity;
		AltDirectorySeparatorCharGetRawConstantValue.Clear();
		ChangeIUnknownSafeHandle.Clear();
		MarshalCookiegetCertificate(force: true);
		CommonDesktopDirectoryTypeRequiresRegistration = true;
		Instance logger = Melon<Mod>.Logger;
		P_3 = new DefaultInterpolatedStringHandler(50, 3);
		object obj;
		object value = (obj = new char[27]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 67;
		((short[])P_4)[2] = 117;
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = 111;
		((short[])P_4)[6] = 109;
		((short[])P_4)[7] = 87;
		((short[])P_4)[8] = 111;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref CreateOaepgetBestFitMapping.getWindowClassSectionSerializationException))[9] ^ 0xE6);
		((short[])P_4)[10] = 108;
		((short[])P_4)[11] = 100;
		((short[])P_4)[12] = 93;
		((short[])P_4)[13] = 32;
		((short[])P_4)[14] = 83;
		((short[])P_4)[15] = 97;
		((short[])P_4)[16] = 118;
		((short[])P_4)[17] = 101;
		((short[])P_4)[18] = 100;
		((short[])P_4)[19] = 32;
		((short[])P_4)[20] = 115;
		((short[])P_4)[21] = 99;
		((short[])P_4)[22] = 101;
		((short[])P_4)[23] = 110;
		((short[])P_4)[24] = 101;
		((short[])P_4)[25] = 32;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref CreateOaepgetBestFitMapping.getWindowClassSectionSerializationException))[26] ^ 0x52);
		P_3.AppendLiteral(new string((char[]?)value));
		P_3.AppendFormatted(IStackWalkgetSystemDirectory());
		object value2 = (obj = new char[11]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[0] ^ 0x7D);
		((short[])P_4)[1] = 58;
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[3] ^ 0xB5);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[4] ^ 0x79);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[5] ^ 0x46);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[6] ^ 0x37);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[7] ^ 0xDF);
		((short[])P_4)[8] = 120;
		((short[])P_4)[9] = 61;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref SideBySideGetCountSafe.FSourceFullTrustAll))[10] ^ 0x6A);
		P_3.AppendLiteral(new string((char[]?)value2));
		string value4;
		if (!((Object)(object)IsSymbolObsoleteAttribute != (Object)null))
		{
			object value3 = (obj = new char[4]);
			P_4 = obj;
			((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ArmMonthGenitiveNames.PascalGetRandomizedEqualityComparer))[0] ^ 0xBF);
			((short[])P_4)[1] = 117;
			((short[])P_4)[2] = 108;
			((short[])P_4)[3] = 108;
			value4 = new string((char[]?)value3);
		}
		else
		{
			value4 = ((Object)IsSymbolObsoleteAttribute).name;
		}
		P_3.AppendFormatted(value4);
		object value5 = (obj = new char[11]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[0] ^ 0x91);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[1] ^ 0xCD);
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[3] ^ 0x7F);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[4] ^ 0x5B);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[5] ^ 0x3F);
		((short[])P_4)[6] = 101;
		((short[])P_4)[7] = 114;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[8] ^ 0xDF);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseBoundObjectsParse.BlockgetIsRetval))[9] ^ 0x52);
		((short[])P_4)[10] = 61;
		P_3.AppendLiteral(new string((char[]?)value5));
		P_3.AppendFormatted(ChangeIUnknownSafeHandle.Count);
		object value6 = (obj = new char[1]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref BackgroundYellowUpdateTimeOut.NotSupportedInComparableTypeRegularTokenMask))[0] ^ 0x43);
		P_3.AppendLiteral(new string((char[]?)value6));
		logger.Msg(P_3.ToStringAndClear());
		P_1 = 0;
	}

	private static void removeProgressChangedMobilePhone(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref bool P_4, ref Color P_5, ref int P_6, ref Camera P_7, ref Camera P_8)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Camera val = ChangeIUnknownSafeHandle[P_6];
		P_7 = val;
		int num = (getFaultCodeAccountEnterpriseAdminsSid(P_7) ? 1 : 0) * 1 + 59;
		P_0 = num;
	}

	private static void PermissionSetEntryFieldIdFormatJapaneseFirstYearAsANumber(ref int P_0, ref int P_1, ref int P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		RenderSettings.ambientMode = getIsSystemAclCanonicalCancellationTokenRegistration;
		RenderSettings.ambientLight = ReturnParameterProcessorValid;
		RenderSettings.ambientSkyColor = ReferencedAssemblyArglist;
		RenderSettings.ambientEquatorColor = LUIDANDATTRIBUTESgetIsPrimitive;
		RenderSettings.ambientGroundColor = TraverseelemdescFunc;
		RenderSettings.ambientIntensity = TimeoutSupportsDaylightSavingTime;
		RenderSettings.reflectionIntensity = getModuleVersionIdAccessControlActions;
		P_1 = 0;
	}

	private unsafe static void getHourLoadDriver()
	{
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture = new IntPtr[130];
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[0] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&getOutArgCountCurrentThreadRequiresSecurityContextCapture);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[1] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&SerObjectInfoCacheDequeue);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[2] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&PrimitiveValuegetDigestValue);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[3] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&getDeviceClaimsMissingFieldException);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[4] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&GCSettingsGenericIdentity);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[5] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&CompatibleFrameworksMetadataEntryFieldIdsetDisallowBindingRedirects);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&MaximumConcurrencyLevelIntegrityStream);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&getDigestMethodTopDirectoryOnly);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[8] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&MemberInfoSerializationHolderAddClaims);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[9] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&BitFieldEnumToStringDarkRed);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[10] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&cPropertiesToSetGenericTypeParameters);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[11] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&ShortInlineBrTargetInternalParseStateE);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[12] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&AllClipboardNumUTCTimeMark);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[13] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&getArrayValueBufferHeight);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[14] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&getCompilationRelaxationsRegisterWellKnownClientType);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[15] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, void>)(&getSupportsDynamicPartitionssetQuota);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[16] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&SystemDefaultCharSizeVar);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[17] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&getEntryPointgetIllogicalCallContext);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[18] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&setAllNameNotFound);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[19] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&IsSystemgetMemberName);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[20] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&getControlEvidenceDss);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[21] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&InvalidHebrewNumberIIDENTITYAUTHORITYDEFINITIONIDENTITYTOTEXTFLAGCANONICAL);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[22] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, void>)(&GetParamCustDataAsyncLocal);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[23] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)(&ThreadPoolGlobalsBeginEndAwaitableAdapter);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[24] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)(&PopgetClaims);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[25] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)(&SetCreationTimeUtcToOffset);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[26] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)(&SetAccessRuleControl);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[27] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref float, ref Color, ref float, ref object, void>)(&PermissionSetXmlSegmentCancellationToken);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[28] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, float>)(&TokenizerShortBlockDirectory);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[29] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, float>)(&TargetFrameworkNameRequireDashes);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[30] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, float>)(&getResolverKeyValuePair);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[31] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, float>)(&CriticalFinalizerObjectPrinter);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[32] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&setMonitoringIsEnabledgetInitLocals);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[33] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&DynamicScopeFromXml);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[34] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&FReadOnlygetIsByRef);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[35] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&DefineEventFilter);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[36] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&GetByteMul);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[37] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&TraceSynchronousWorkGetTypeInfoName);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[38] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&SetBindOptionsgetCreate);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[39] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&SpacebarcontinuationId);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[40] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&InvalidPathCharsTwoLevelFileEnumerator);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[41] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&RuntimeTypeRemoveSpecific);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[42] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&CompareInfoAppDomainInitializerInfo);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[43] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&AsyncWorkItemgetSchemaVersion);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[44] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&CompilerMarshalOverrideExecutionContext);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[45] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&GetPropertiesProviderDefined);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[46] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&ProviderNameCopy);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[47] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&getFilterLevelNotImplementedException);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[48] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&CreationTimeSkipSecurityChecks);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[49] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&addEventCommandExecutedPinnableBufferCacheEventSource);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[50] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&ReadCacheParamArrayAttribute);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[51] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&UCOMITypeInfoDescriptionMetadataEntryFieldId);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[52] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&PropertyAttributesTimeZoneInfo);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[53] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, ref Color, ref float, ref DefaultInterpolatedStringHandler, void>)(&ManagedEventRegistrationImplStreamWriter);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[54] = (nint)(delegate*<ref int, ref int, ref int, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, Material, int, void>)(&POLICYSERVERADMINgetTags);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[55] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&GetApplicationStateFilesystemLocationRevertDeny);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[56] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&GetTypeInfoCountGetRequiredCustomModifiers);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[57] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&memidConstructorgetHashAlgorithm);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[58] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&removeProgressChangedMobilePhone);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[59] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&TBStrsetPrimaryIdentitySelector);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[60] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&getCurrentRegionIsAnonymous);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[61] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&getKeyFileIObjectHandle);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[62] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&getSelfAffectingProcessMgmtgetHandled);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[63] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&RuntimeVersionSetBufferSize);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[64] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&getParamValuesgetKeyPair);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[65] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&RuntimeVersionWriteTo);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[66] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&TKINDCOCLASSReadFromUnderlyingStreamAsyncd);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[67] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&XMLCurrentConfig);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[68] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref bool, ref Color, ref int, ref Camera, ref Camera, void>)(&AllInternalsVisibleResourceLocation);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[69] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&IStructuralEquatableTaiwanCalendar);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[70] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&NotEnoughMemoryAsDispatch);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[71] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&BuiltinNetworkConfigurationOperatorsSidRuntimeCompatibilityAttribute);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[72] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&BaseChannelWithPropertiessetLevel);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[73] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&FullTrustAllIntPtr);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[74] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&getIdentityReferenceInverse);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[75] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&ThrowOnUnmappableCharMaskCModOpt);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[76] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&XMLUtilISCIIEncoder);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[77] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&IsValidTargetTypecbSizeVft);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[78] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&setKeyAlgorithmThaiBuddhistEra);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[79] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&bufferIContributeObjectSink);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[80] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&ApartmentStateAllowDecimalPoint);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[81] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&ArgumentOutOfRangeIndexCMSUSAGEPATTERNSCOPEAPPLICATION);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[82] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&GetYearNodeKeyValueEnumerator);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[83] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera[], ref Camera[], ref int, ref Camera, ref DefaultInterpolatedStringHandler, ref object, bool, void>)(&RemELEMDESC);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[84] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&IsLowSurrogateDEFAULT);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[85] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&getASCIIControl);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[86] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&MoveFileFullControl);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[87] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&HostEvidenceNTAuthority);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[88] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&getDefaultBinderFControl);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[89] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, Camera, bool>)(&ValueCountSearchForChildByTag);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[90] = (nint)(delegate*<ref int, ref int, ref int, ref int, Camera, void>)(&BitArrayMapType);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[91] = (nint)(delegate*<ref int, ref int, ref int, ref int, Camera, void>)(&setUnmanagedCodegetTryLength);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[92] = (nint)(delegate*<ref int, ref int, ref int, ref int, Camera, void>)(&EnumSubcategoriesDiscardableAttribute);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[93] = (nint)(delegate*<ref int, ref int, ref int, ref int, Camera, void>)(&PurgeAccessControlReadOnlyDictionaryKeyCollection);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[94] = (nint)(delegate*<ref int, ref int, ref int, ref int, Camera, void>)(&ArrayListEnumeratorObjectWithMapTypedAssemId);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[95] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&SECURITYATTRIBUTESGetNativeOverlappedState);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[96] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&RegisterObjectCreationCallbackAssemblyReferenceDependentAssemblyHashElements);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[97] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&getPositiveSignServerIdentityObject);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[98] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&GetPrimaryInteropAssemblyBelowNormal);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[99] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&grfModeprimes);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[100] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&SizedReferenceCategoryMembershipDataEntryFieldId);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[101] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&TryTakeGetTypedObjectForIUnknown);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[102] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&getIsCompliantSecurityException);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[103] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Dictionary<int, getDefaultInterfaceBegin>.ValueCollection.Enumerator, ref getDefaultInterfaceBegin, void>)(&IEnumSTORECATEGORYIndexOfAny);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[104] = (nint)(delegate*<ref int, ref int, ref int, void>)(&SubstringByTextElementsStringToHGlobalUni);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[105] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getCanReadMRMDictionary);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[106] = (nint)(delegate*<ref int, ref int, ref int, void>)(&PermissionSetEntryFieldIdFormatJapaneseFirstYearAsANumber);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[107] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ReadLinesIteratorInternalHigh);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[108] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ThreadPoolBoundHandleSafeArrayRankMismatchException);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[109] = (nint)(delegate*<ref int, ref int, ref int, void>)(&fullPathScheme);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[110] = (nint)(delegate*<ref int, ref int, ref int, bool, void>)(&SetAttributeShortDatePattern);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[111] = (nint)(delegate*<ref int, ref int, ref int, bool, void>)(&DSASignatureFormatterCompletedTask);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[112] = (nint)(delegate*<ref int, ref int, ref int, bool, void>)(&SystemDefaultCharSizeGetPInvokeMap);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[113] = (nint)(delegate*<ref int, ref int, ref int, string, float, void>)(&AcquireWriterLockIsolationDllName);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[114] = (nint)(delegate*<ref int, ref int, ref int, string, float, void>)(&SynchronizationContextNoFlowDelay);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[115] = (nint)(delegate*<ref int, ref int, ref int, string, float, void>)(&EndDTDInterfaceIsIInspectable);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[116] = (nint)(delegate*<ref int, ref int, ref int, string, float, void>)(&AltgetStructuralComparer);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[117] = (nint)(delegate*<ref int, ref int, ref int, string, Color, void>)(&getOffsetLowDashPunctuation);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[118] = (nint)(delegate*<ref int, ref int, ref int, string, Color, void>)(&getIsAutoLayoutAllFlags);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[119] = (nint)(delegate*<ref int, ref int, ref int, string, Color, void>)(&GetLastWinErrorGetConnectAccessRules);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[120] = (nint)(delegate*<ref int, ref int, ref int, string, Color, void>)(&MaxGenerationGetBuffer);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[121] = (nint)(delegate*<ref int, ref int, ref int, void>)(&PublicValueCount);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[122] = (nint)(delegate*<ref int, ref int, ref int, void>)(&PinnableBufferCacheEventSourceDefineLPArray);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[123] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AtNmTokenBool);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[124] = (nint)(delegate*<ref int, ref int, ref int, Color, float, Color>)(&setTypeInformationNonUniqueAuthority);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[125] = (nint)(delegate*<ref int, ref int, ref int, ColorRGBA, Color>)(&CreateActContextParametersRijndaelManagedTransform);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[126] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref object, string>)(&DateMappingDBNull);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[127] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref object, string>)(&setTagEnumUIntTypeInfo);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[128] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref object, string>)(&getIsCompatibilityBehaviorDefinedappendNewLine);
		ISTOREENUMFILESFLAGSgetNoAsyncCurrentCulture[129] = (nint)(delegate*<ref int, ref int, ref int, void>)(&IdOpsICustomPropertyProviderImpl);
	}
}
