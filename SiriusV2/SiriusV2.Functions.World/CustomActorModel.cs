using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using SiriusV2.Assets;
using SiriusV2.Imports;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Utils.Visual;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SiriusV2.Functions.World;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class CustomActorModel
{
	[GetPrimeHSTRINGHEADER(0)]
	private sealed class STOREASSEMBLYFILEGF
	{
		[CompilerGenerated]
		private readonly int ISectionWithReferenceIdentityKeyEndInvoke;

		[CompilerGenerated]
		private readonly string GetTokensetDayNames;

		[CompilerGenerated]
		private readonly string setLabelThreadPoolBoundHandleOverlapped;

		[CompilerGenerated]
		private readonly string LoaderInformationProfileSingleProcess;

		[CompilerGenerated]
		private readonly float AssemblyRefFileWritableType;

		[CompilerGenerated]
		private readonly Vector3 NewIDCharSize;

		[CompilerGenerated]
		private readonly Vector3 cbSizeRange;

		private static IntPtr[] nextStore;

		public unsafe int Id
		{
			[CompilerGenerated]
			get
			{
				int num = 0;
				int num2 = 0;
				num2 = 0;
				int result = default;
				int num3 = default;
				while (num2 != 2)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, int>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 0;
				return result;
			}
		}

		public unsafe string DisplayName
		{
			[CompilerGenerated]
			get
			{
				int num = 1;
				int num2 = 1;
				num2 = 1;
				string result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 1;
				return result;
			}
		}

		public unsafe string PrefabName
		{
			[CompilerGenerated]
			get
			{
				int num = 2;
				int num2 = 2;
				num2 = 2;
				string result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 2;
				return result;
			}
		}

		public unsafe string MaterialFolder
		{
			[CompilerGenerated]
			get
			{
				int num = 3;
				int num2 = 3;
				num2 = 3;
				string result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 3;
				return result;
			}
		}

		public unsafe float ScaleMultiplier
		{
			[CompilerGenerated]
			get
			{
				int num = 4;
				int num2 = 4;
				num2 = 4;
				float result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, float>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 4;
				return result;
			}
		}

		public unsafe Vector3 PositionOffset
		{
			[CompilerGenerated]
			get
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				int num = 5;
				int num2 = 5;
				num2 = 5;
				Vector3 result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, Vector3>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 5;
				return result;
			}
		}

		public unsafe Vector3 RotationOffset
		{
			[CompilerGenerated]
			get
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				int num = 6;
				int num2 = 6;
				num2 = 6;
				Vector3 result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, Vector3>)nextStore[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 6;
				return result;
			}
		}

		private static string NotInitializedDNNd(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			string result = P_3.GetTokensetDayNames;
			P_1 = 0;
			return result;
		}

		private static int ResourceManagerStreamNotFoundBgeUnS(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			int result = P_3.ISectionWithReferenceIdentityKeyEndInvoke;
			P_1 = 2;
			return result;
		}

		public unsafe STOREASSEMBLYFILEGF(int id, string displayName, string prefabName, string materialFolder, float scaleMultiplier, Vector3 positionOffset, Vector3 rotationOffset)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			int num = 7;
			int num2 = 7;
			num2 = 7;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, int, string, string, string, float, Vector3, Vector3, void>)nextStore[num])(ref num, ref num2, ref num3, this, id, displayName, prefabName, materialFolder, scaleMultiplier, positionOffset, rotationOffset);
			}
			num2 = 7;
		}

		private static Vector3 RevertAssertIteratorStateMachineAttribute(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			Vector3 result = P_3.cbSizeRange;
			P_1 = 0;
			return result;
		}

		private static string GetMethodInfoForComSlotBge(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			string result = P_3.setLabelThreadPoolBoundHandleOverlapped;
			P_1 = 0;
			return result;
		}

		private static float ArrayValuegetActivationTypeName(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			float result = P_3.AssemblyRefFileWritableType;
			P_1 = 0;
			return result;
		}

		private static Vector3 getDefaultRequestSetReadSByte(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			Vector3 result = P_3.NewIDCharSize;
			P_1 = 0;
			return result;
		}

		private static string PerMilleSymbolRemotingTimeoutException(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3)
		{
			string result = P_3.LoaderInformationProfileSingleProcess;
			P_1 = 0;
			return result;
		}

		private static void IsStoppedRunningContinuation(ref int P_0, ref int P_1, ref int P_2, STOREASSEMBLYFILEGF P_3, int P_4, string P_5, string P_6, string P_7, float P_8, Vector3 P_9, Vector3 P_10)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			P_3._002Ector();
			P_3.ISectionWithReferenceIdentityKeyEndInvoke = P_4;
			P_3.GetTokensetDayNames = P_5;
			P_3.setLabelThreadPoolBoundHandleOverlapped = P_6;
			P_3.LoaderInformationProfileSingleProcess = P_7;
			P_3.AssemblyRefFileWritableType = P_8;
			P_3.NewIDCharSize = P_9;
			P_3.cbSizeRange = P_10;
			P_1 = 0;
		}

		static STOREASSEMBLYFILEGF()
		{
			EventIgnoreAttributeCheckSubTreeWritePermission();
		}

		private unsafe static void EventIgnoreAttributeCheckSubTreeWritePermission()
		{
			nextStore = new IntPtr[8];
			nextStore[0] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, int>)(&ResourceManagerStreamNotFoundBgeUnS);
			nextStore[1] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)(&NotInitializedDNNd);
			nextStore[2] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)(&GetMethodInfoForComSlotBge);
			nextStore[3] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, string>)(&PerMilleSymbolRemotingTimeoutException);
			nextStore[4] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, float>)(&ArrayValuegetActivationTypeName);
			nextStore[5] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, Vector3>)(&getDefaultRequestSetReadSByte);
			nextStore[6] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, Vector3>)(&RevertAssertIteratorStateMachineAttribute);
			nextStore[7] = (nint)(delegate*<ref int, ref int, ref int, STOREASSEMBLYFILEGF, int, string, string, string, float, Vector3, Vector3, void>)(&IsStoppedRunningContinuation);
		}
	}

	[GetPrimeHSTRINGHEADER(0)]
	private sealed class getEncodedEnumTypeWaitCallback
	{
		[CompilerGenerated]
		private readonly Renderer getPrivateBinPathProbegetIndex;

		[CompilerGenerated]
		private readonly bool PropertyBuilderAlgorithmID;

		private static IntPtr[] LazyHelpersInternal;

		public unsafe Renderer Renderer
		{
			[CompilerGenerated]
			get
			{
				int num = 0;
				int num2 = 0;
				num2 = 0;
				Renderer result = default;
				int num3 = default;
				while (num2 != 1)
				{
					result = ((delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, Renderer>)LazyHelpersInternal[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 0;
				return result;
			}
		}

		public unsafe bool WasEnabled
		{
			[CompilerGenerated]
			get
			{
				int num = 1;
				int num2 = 1;
				num2 = 1;
				bool result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, bool>)LazyHelpersInternal[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 1;
				return result;
			}
		}

		private static void UserMessageInternal(ref int P_0, ref int P_1, ref int P_2, getEncodedEnumTypeWaitCallback P_3, Renderer P_4, bool P_5)
		{
			P_3._002Ector();
			P_3.getPrivateBinPathProbegetIndex = P_4;
			P_3.PropertyBuilderAlgorithmID = P_5;
			P_1 = 0;
		}

		private static bool asyncResultwritePos(ref int P_0, ref int P_1, ref int P_2, getEncodedEnumTypeWaitCallback P_3)
		{
			bool result = P_3.PropertyBuilderAlgorithmID;
			P_1 = 0;
			return result;
		}

		public unsafe getEncodedEnumTypeWaitCallback(Renderer renderer, bool wasEnabled)
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, Renderer, bool, void>)LazyHelpersInternal[num])(ref num, ref num2, ref num3, this, renderer, wasEnabled);
			}
			num2 = 2;
		}

		private static Renderer getDigestValueTryUpdate(ref int P_0, ref int P_1, ref int P_2, getEncodedEnumTypeWaitCallback P_3)
		{
			Renderer result = P_3.getPrivateBinPathProbegetIndex;
			P_1 = 1;
			return result;
		}

		static getEncodedEnumTypeWaitCallback()
		{
			ShaForNonSecretPurposessetAsI();
		}

		private unsafe static void ShaForNonSecretPurposessetAsI()
		{
			LazyHelpersInternal = new IntPtr[3];
			LazyHelpersInternal[0] = (nint)(delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, Renderer>)(&getDigestValueTryUpdate);
			LazyHelpersInternal[1] = (nint)(delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, bool>)(&asyncResultwritePos);
			LazyHelpersInternal[2] = (nint)(delegate*<ref int, ref int, ref int, getEncodedEnumTypeWaitCallback, Renderer, bool, void>)(&UserMessageInternal);
		}
	}

	[GetPrimeHSTRINGHEADER(0)]
	private sealed class BindReferenceToAssemblygetItems
	{
		[CompilerGenerated]
		private readonly Transform TCEAdapterGeneratorContinuationTask;

		[CompilerGenerated]
		private readonly Transform IsActivationAllowedBreak;

		[CompilerGenerated]
		private readonly List<getEncodedEnumTypeWaitCallback> PrivilegeGetCachedSoapAttribute;

		[CompilerGenerated]
		private readonly GameObject VTIAddString;

		[CompilerGenerated]
		private readonly ActorModelBoneMapper IsOverloadedToSerializedString;

		[CompilerGenerated]
		private readonly List<Material> LongPathLdelemI;

		private static IntPtr[] EtwSessionGetInt;

		public unsafe Transform ThirdPerson
		{
			[CompilerGenerated]
			get
			{
				int num = 0;
				int num2 = 0;
				num2 = 0;
				Transform result = default;
				int num3 = default;
				while (num2 != 1)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 0;
				return result;
			}
		}

		public unsafe Transform OriginalGeometry
		{
			[CompilerGenerated]
			get
			{
				int num = 1;
				int num2 = 1;
				num2 = 1;
				Transform result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 1;
				return result;
			}
		}

		public unsafe List<getEncodedEnumTypeWaitCallback> OriginalRenderers
		{
			[CompilerGenerated]
			get
			{
				int num = 2;
				int num2 = 2;
				num2 = 2;
				List<getEncodedEnumTypeWaitCallback> result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, List<getEncodedEnumTypeWaitCallback>>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 2;
				return result;
			}
		}

		public unsafe GameObject Instance
		{
			[CompilerGenerated]
			get
			{
				int num = 3;
				int num2 = 3;
				num2 = 3;
				GameObject result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, GameObject>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 3;
				return result;
			}
		}

		public unsafe ActorModelBoneMapper Mapper
		{
			[CompilerGenerated]
			get
			{
				int num = 4;
				int num2 = 4;
				num2 = 4;
				ActorModelBoneMapper result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, ActorModelBoneMapper>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 4;
				return result;
			}
		}

		public unsafe List<Material> RuntimeMaterials
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				List<Material> result = default;
				int num3 = default;
				while (num2 != 0)
				{
					result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, List<Material>>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this);
				}
				num2 = 5;
				return result;
			}
		}

		private static ActorModelBoneMapper GetTotalMemorygetAccessToken(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			ActorModelBoneMapper result = P_3.IsOverloadedToSerializedString;
			P_1 = 0;
			return result;
		}

		public unsafe BindReferenceToAssemblygetItems(Transform thirdPerson, Transform originalGeometry, List<getEncodedEnumTypeWaitCallback> originalRenderers, GameObject instance, ActorModelBoneMapper mapper, List<Material> runtimeMaterials)
		{
			int num = 6;
			int num2 = 6;
			num2 = 6;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform, Transform, List<getEncodedEnumTypeWaitCallback>, GameObject, ActorModelBoneMapper, List<Material>, void>)EtwSessionGetInt[num])(ref num, ref num2, ref num3, this, thirdPerson, originalGeometry, originalRenderers, instance, mapper, runtimeMaterials);
			}
			num2 = 6;
		}

		private static Transform GetTypeLibGuidForAssemblyIContextAttribute(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			Transform result = P_3.TCEAdapterGeneratorContinuationTask;
			P_1 = 1;
			return result;
		}

		private static Transform CMSSECTIONIDENTRYPOINTSECTIONGetPublicKeyToken(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			Transform result = P_3.IsActivationAllowedBreak;
			P_1 = 0;
			return result;
		}

		private static List<getEncodedEnumTypeWaitCallback> ATTTypegetAccessible(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			List<getEncodedEnumTypeWaitCallback> result = P_3.PrivilegeGetCachedSoapAttribute;
			P_1 = 0;
			return result;
		}

		private static List<Material> setPercentGroupSizessetEnvoySinks(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			List<Material> result = P_3.LongPathLdelemI;
			P_1 = 0;
			return result;
		}

		private static void NoStringInterningBeginBufferedArray(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3, Transform P_4, Transform P_5, List<getEncodedEnumTypeWaitCallback> P_6, GameObject P_7, ActorModelBoneMapper P_8, List<Material> P_9)
		{
			P_3._002Ector();
			P_3.TCEAdapterGeneratorContinuationTask = P_4;
			P_3.IsActivationAllowedBreak = P_5;
			P_3.PrivilegeGetCachedSoapAttribute = P_6;
			P_3.VTIAddString = P_7;
			P_3.IsOverloadedToSerializedString = P_8;
			P_3.LongPathLdelemI = P_9;
			P_1 = 0;
		}

		private static GameObject BindReferenceToAssemblyStrongNameSignatureGenerationEx(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
		{
			GameObject result = P_3.VTIAddString;
			P_1 = 0;
			return result;
		}

		static BindReferenceToAssemblygetItems()
		{
			DeserializeMethodResponseMakeArrayType();
		}

		private unsafe static void DeserializeMethodResponseMakeArrayType()
		{
			EtwSessionGetInt = new IntPtr[7];
			EtwSessionGetInt[0] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform>)(&GetTypeLibGuidForAssemblyIContextAttribute);
			EtwSessionGetInt[1] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform>)(&CMSSECTIONIDENTRYPOINTSECTIONGetPublicKeyToken);
			EtwSessionGetInt[2] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, List<getEncodedEnumTypeWaitCallback>>)(&ATTTypegetAccessible);
			EtwSessionGetInt[3] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, GameObject>)(&BindReferenceToAssemblyStrongNameSignatureGenerationEx);
			EtwSessionGetInt[4] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, ActorModelBoneMapper>)(&GetTotalMemorygetAccessToken);
			EtwSessionGetInt[5] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, List<Material>>)(&setPercentGroupSizessetEnvoySinks);
			EtwSessionGetInt[6] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, Transform, Transform, List<getEncodedEnumTypeWaitCallback>, GameObject, ActorModelBoneMapper, List<Material>, void>)(&NoStringInterningBeginBufferedArray);
		}
	}

	private static string LiveActivitiesPackForNative;

	private const int IncrementLSAREFERENCEDDOMAINLIST = 15;

	private static readonly STOREASSEMBLYFILEGF[] AssemblyDirectoryPropertyToken;

	private static readonly List<BindReferenceToAssemblygetItems> LargestWindowHeightGetInvalidFileNameChars;

	private static readonly Dictionary<string, Material> TryAddCountclsid;

	private static readonly List<Material> getAddMethodMbcsString;

	private static readonly Dictionary<int, Material> getFrameworkNameHexBinary;

	private static GameObject IDispatchImplAttributegetIsNestedPublic;

	private static STOREASSEMBLYFILEGF CBCSponsorInfo;

	private static bool ContextLevelActivatorMemberListType;

	private static bool InlineStringFullVersion;

	private static bool ReadTimeoutsetDisallowBindingRedirects;

	private static int BaseAddressFilePathgetDynamicBase;

	private static int GetExceptionPointersIBindableIterable;

	private static int SecurityTransparentAttributeApplicationDirectoryMembershipCondition;

	private static IntPtr[] EndOfLineGetField;

	public unsafe static bool IsEnabled
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			bool result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, bool>)EndOfLineGetField[num])(ref num, ref num2, ref num3);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe static int SelectedModelId
	{
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, int>)EndOfLineGetField[num])(ref num, ref num2, ref num3);
			}
			num2 = 1;
			return result;
		}
	}

	private unsafe static void WindowsFoundationEventHandlerFieldEntry(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[1] ^ 0x30);
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[3] ^ 0x93);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[6] ^ 0x33);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 241;
		P_0 = num;
	}

	private static void CMSHASHTRANSFORMOpenExistingResult(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!(P_4.a <= 0.01f)) ? 1 : 0) * 1 + 164;
		P_0 = num;
	}

	private static void DMBackgroundIntensity(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		int num = P_4 - 1;
		P_4 = num;
		int num2 = (((P_4 < 0) ? 1 : 0) + -1) * -1 * -7 + 321;
		P_0 = num2;
	}

	private static void EntryPointCommandLineFileDateBuffer(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -10 + 373;
		P_0 = num;
	}

	private static void SetAsNULLIsEnabled(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = P_3 - 1;
		P_3 = num;
		int num2 = (((P_3 < 0) ? 1 : 0) + -1) * -1 * -4 + 327;
		P_0 = num2;
	}

	private static bool DTDSubsetGetCountSafe(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Renderer val = P_5[P_6];
		P_7 = val;
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 10 + 279;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void StringHandleOnStackWriteThrough(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		P_4 = white;
		int num = ((!(P_4.a <= 0.01f)) ? 1 : 0) * 1 + 164;
		P_0 = num;
	}

	private static bool IChannelSinkBaseAccountDomainAdminsSid(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Material P_4)
	{
		int num = (P_4.shader.isSupported ? 1 : 0) * 1 + 270;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Material VARFLAGFDEFAULTBINDMoveNextRunner(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		int instanceID = ((Object)P_6).GetInstanceID();
		P_3 = instanceID;
		int num = ((!getFrameworkNameHexBinary.TryGetValue(P_3, out P_4)) ? 1 : 0) * 2 + 146;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void setAppDomainInitializergetGlobalResourceContextBestFitCultureInfo(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		P_0 = 317;
	}

	private static Shader InlineStringStackCrawlMark(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		List<Material>.Enumerator enumerator = getAddMethodMbcsString.GetEnumerator();
		P_8 = enumerator;
		P_0 = 259;
		Shader result = default;
		return result;
	}

	private static void TanTypeNameConverter(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		P_11.SetTextureScale(P_9, P_3);
		P_11.SetTextureOffset(P_9, P_4);
		P_1 = 0;
	}

	private static void ResolverRoleClaimProvider(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		P_1 = 0;
	}

	private static Material ArgRankMultiDimNotSupportedIsValidTargetType(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 1 + 142;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void RenewOnCallTimegetDeclaringType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		P_1 = 0;
	}

	private static bool CreateKeyExchangeLeaveS(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		int num = ((P_16.Length != 0) ? 1 : 0) * 1 + 53;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static string UnstartedAddFullTrustAssembly(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((P_11 == null) ? 1 : 0) * 1 + 57;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void UCOMIEnumStringIHashCodeProvider(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		int num = ((P_8 != null) ? 1 : 0) * 1 + 513;
		P_0 = num;
	}

	private static Shader PreLoadEntryMetadataSectionResourceTypeResourcesDependency(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -5 + 258;
		P_0 = num2;
		Shader result = default;
		return result;
	}

	private static void getRegisteredHandlersEnumProperties(ref int P_0, ref int P_1, ref int P_2)
	{
		TryAddCountclsid.Clear();
		getAddMethodMbcsString.Clear();
		getFrameworkNameHexBinary.Clear();
		P_1 = 0;
	}

	private static List<Material> IOUtilGetInspectableArray(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0041: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		Material val = ObjectComparerBeginEndAwaitableAdapter(UnknownValueDebugMessage(P_10[P_13]), P_8, P_13, P_4, P_3);
		P_14 = val;
		P_12[P_13] = P_14;
		int num = P_13 + 1;
		P_13 = num;
		int num2 = ((P_13 < P_10.Length) ? 1 : 0) * -2 + 134;
		P_0 = num2;
		List<Material> result = default;
		return result;
	}

	private unsafe static void wCodePopi(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = (((Object)P_8).name ?? ((Object)P_7).name ?? string.Empty).ToLowerInvariant();
		P_5 = text;
		string text2 = P_5;
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 104;
		((short[])P_3)[1] = 97;
		((short[])P_3)[2] = 105;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref HasThisToDecimal.TaskWaitEndCanRead))[3] ^ 0xDD);
		int num = (text2.Contains(new string((char[]?)value)) ? 1 : 0) * 4 + 168;
		P_0 = num;
	}

	private static void getReflectionOnlygetJustification(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(IDispatchImplAttributegetIsNestedPublic);
		P_7 = val;
		P_1 = 4;
		P_2 = 107;
	}

	private static Transform nextWaitHandleExtensions(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 1 + 534;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static Material ControlDomainPolicyStrongNameGetBlobFromImage(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		P_1 = 0;
		return P_7;
	}

	private static Material OSXSecurityRuntime(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		int num = ((!((Object)(object)P_8 == (Object)null)) ? 1 : 0) * 1 + 156;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void NotifyEventCallbackEuropeanNumberSeparator(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		P_1 = 0;
	}

	private static Material FUNCFLAGFREPLACEABLEgetHostSecurityManager(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_4 != (Object)null)) ? 1 : 0) * 1 + 147;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static Shader TransitionCallRegistryAuditRule(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		Shader val = Shader.Find(P_5[P_6]);
		P_7 = val;
		int num = ((!((Object)(object)P_7 != (Object)null)) ? 1 : 0) * 2 + 254;
		P_0 = num;
		Shader result = default;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> NetClientCharSize(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		List<getEncodedEnumTypeWaitCallback> result = P_3;
		P_1 = 0;
		return result;
	}

	private static void getFirstPermissionThatFailedMaximumConcurrencyLevel(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		BaseAddressFilePathgetDynamicBase = P_4;
		P_0 = 78;
	}

	private static List<Material> CMSUSAGEPATTERNSCOPEMACHINEFreeHGlobal(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		List<Material> list = new List<Material>();
		P_3 = list;
		int num = ((!((Object)(object)P_15 == (Object)null)) ? 1 : 0) * 1 + 121;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private static Transform PopipoprCachePath(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		int num = 0;
		P_3 = num;
		P_0 = 531;
		Transform result = default;
		return result;
	}

	private static void SetEnvironmentVariableBuiltinIncomingForestTrustBuildersSid(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		P_1 = 0;
	}

	private static void setPositiveSignFullTrustZoneMyComputer(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 461;
		P_0 = num;
	}

	private static void CLAIMVALUESATTRIBUTEVgetMinimumRequiredVersion(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		P_1 = 0;
	}

	private static Color CaseInsensitiveComparerArgumentOutOfRangeBiggerThanCollection(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_6.HasProperty(P_5)) ? 1 : 0) * 1 + 346;
		P_0 = num;
		Color result = default;
		return result;
	}

	private unsafe static void IsSemiWeakKeyStringTypeInfo(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 82;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[3] ^ 0x80);
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[6] ^ 0x13);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[7] ^ 0x13);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[8] ^ 8);
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value);
		object value2 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 84;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[1] ^ 0x15);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[3] ^ 0xF8);
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[5] ^ 0xFA);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[6] ^ 0x69);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[7] ^ 0x95);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[8] ^ 0x78);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[9] ^ 0x82);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[10] ^ 0x47);
		P_8.SetOverrideTag(text, new string((char[]?)value2));
		object value3 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[2] ^ 0xC9);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[3] ^ 0xAD);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[4] ^ 0xC0);
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[6] ^ 0x42);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[7] ^ 0xE);
		((short[])P_3)[8] = 95;
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[11] ^ 0x28);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[12] ^ 6);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[13] ^ 0xB3);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[14] ^ 0x76);
		((short[])P_3)[15] = 82;
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[17] ^ 0xE5);
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[18] ^ 0x7D);
		((short[])P_3)[19] = 80;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[20] ^ 0x5A);
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[21] ^ 0xF2);
		((short[])P_3)[22] = 69;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[23] ^ 0xB7);
		((short[])P_3)[24] = 84;
		P_8.EnableKeyword(new string((char[]?)value3));
		P_8.renderQueue = 3000;
		P_1 = 0;
	}

	private static void SendgetIsPrimitive(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = ((CBCSponsorInfo == null) ? 1 : 0) * 1 + 14;
		P_0 = num;
	}

	public unsafe static void EnableCustomActorModel()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 2;
	}

	public unsafe static void UpdateCustomActorModels()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		int num3 = default;
		int num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref num4);
		}
		num2 = 9;
	}

	private static void DecimalContainsNonCodeAccessPermissions(ref int P_0, ref int P_1, ref int P_2, ref object P_3, string P_4)
	{
		int num = ((!InlineStringFullVersion) ? 1 : 0) * 1 + 552;
		P_0 = num;
	}

	private unsafe static string TKINDALIASSynchronization(string[] assetNames, string prefabName)
	{
		int num = 56;
		int num2 = 56;
		num2 = 56;
		string result = default;
		int num3 = default;
		object obj = default;
		string text = default;
		string[] array = default;
		int num4 = default;
		string text2 = default;
		string text3 = default;
		string text4 = default;
		string text5 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref text, ref array, ref num4, ref text2, ref text3, ref text4, ref text5, assetNames, prefabName);
		}
		num2 = 56;
		return result;
	}

	private static void TraceSynchronousWorkStringResultHandler(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = ((P_8 < P_6.Length) ? 1 : 0) * -2 + 437;
		P_0 = num;
	}

	private unsafe static bool SetSecurityDescriptorBinaryForminfo(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		CurrentContextTimeout(P_8, P_18);
		IContributeObjectSinkPurgeAudit(P_16);
		InlineStringFullVersion = false;
		Instance logger = Melon<Mod>.Logger;
		P_17 = new DefaultInterpolatedStringHandler(86, 5);
		object obj;
		object value = (obj = new char[37]);
		P_6 = obj;
		((short[])P_6)[0] = 91;
		((short[])P_6)[1] = 67;
		((short[])P_6)[2] = 117;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[3] ^ 0xD3);
		((short[])P_6)[4] = 116;
		((short[])P_6)[5] = 111;
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = 65;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[8] ^ 0xA0);
		((short[])P_6)[9] = 116;
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[10] ^ 0xD);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[11] ^ 0x42);
		((short[])P_6)[12] = 77;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[13] ^ 0x50);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[14] ^ 0x11);
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[15] ^ 0xB9);
		((short[])P_6)[16] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[16] ^ 0x92);
		((short[])P_6)[17] = 93;
		((short[])P_6)[18] = 32;
		((short[])P_6)[19] = 76;
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[20] ^ 0xDF);
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[21] ^ 5);
		((short[])P_6)[22] = 100;
		((short[])P_6)[23] = 101;
		((short[])P_6)[24] = 100;
		((short[])P_6)[25] = 32;
		((short[])P_6)[26] = 112;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[27] ^ 0xB9);
		((short[])P_6)[28] = 101;
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[29] ^ 0x10);
		((short[])P_6)[30] = 97;
		((short[])P_6)[31] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[31] ^ 0x4E);
		((short[])P_6)[32] = 58;
		((short[])P_6)[33] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[33] ^ 0x17);
		((short[])P_6)[34] = 105;
		((short[])P_6)[35] = 100;
		((short[])P_6)[36] = (short)(((byte*)Unsafe.AsPointer(ref SerializedCertSystem.DuplicateIdentityOptionPreventClassMembers))[36] ^ 0xB7);
		P_17.AppendLiteral(new string((char[]?)value));
		P_17.AppendFormatted(P_18.Id);
		object value2 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 44;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref WdiContextsetTask.AsDayFractionSerialize))[1] ^ 0x5F);
		((short[])P_6)[2] = 112;
		((short[])P_6)[3] = 97;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref WdiContextsetTask.AsDayFractionSerialize))[4] ^ 0xD1);
		((short[])P_6)[5] = 104;
		((short[])P_6)[6] = 61;
		((short[])P_6)[7] = 39;
		P_17.AppendLiteral(new string((char[]?)value2));
		P_17.AppendFormatted(P_12);
		object value3 = (obj = new char[9]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 44;
		((short[])P_6)[2] = 32;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref AddNonscalarComRegisterFunctionAttribute.NativeStackRegisterCultureFallbackList))[3] ^ 0xA8);
		((short[])P_6)[4] = 97;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref AddNonscalarComRegisterFunctionAttribute.NativeStackRegisterCultureFallbackList))[5] ^ 0x6E);
		((short[])P_6)[6] = 101;
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref AddNonscalarComRegisterFunctionAttribute.NativeStackRegisterCultureFallbackList))[7] ^ 0x72);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref AddNonscalarComRegisterFunctionAttribute.NativeStackRegisterCultureFallbackList))[8] ^ 0x6A);
		P_17.AppendLiteral(new string((char[]?)value3));
		P_17.AppendFormatted(((Object)IDispatchImplAttributegetIsNestedPublic).name);
		object value4 = (obj = new char[13]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 44;
		((short[])P_6)[2] = 32;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetSignatureLPArray.setCapacityMinimumLevel))[3] ^ 0x29);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetSignatureLPArray.setCapacityMinimumLevel))[4] ^ 0xEA);
		((short[])P_6)[5] = 110;
		((short[])P_6)[6] = 100;
		((short[])P_6)[7] = 101;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetSignatureLPArray.setCapacityMinimumLevel))[8] ^ 0x5D);
		((short[])P_6)[9] = 101;
		((short[])P_6)[10] = 114;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref GetSignatureLPArray.setCapacityMinimumLevel))[11] ^ 0xA2);
		((short[])P_6)[12] = 61;
		P_17.AppendLiteral(new string((char[]?)value4));
		P_17.AppendFormatted(P_16.Length);
		object value5 = (obj = new char[18]);
		P_6 = obj;
		((short[])P_6)[0] = 44;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[1] ^ 0xCD);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[2] ^ 0x56);
		((short[])P_6)[3] = 117;
		((short[])P_6)[4] = 110;
		((short[])P_6)[5] = 100;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[6] ^ 0x55);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[7] ^ 0xBE);
		((short[])P_6)[8] = 77;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[9] ^ 0xF4);
		((short[])P_6)[10] = 116;
		((short[])P_6)[11] = 101;
		((short[])P_6)[12] = 114;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[13] ^ 0xA0);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[14] ^ 0x1F);
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref EnumAppPathLUNARETOKOR.SetEnableAllKeywordsGetFileSystemEntries))[15] ^ 0x4E);
		((short[])P_6)[16] = 115;
		((short[])P_6)[17] = 61;
		P_17.AppendLiteral(new string((char[]?)value5));
		P_17.AppendFormatted(getAddMethodMbcsString.Count);
		object value6 = (obj = new char[1]);
		P_6 = obj;
		((short[])P_6)[0] = 46;
		P_17.AppendLiteral(new string((char[]?)value6));
		logger.Msg(P_17.ToStringAndClear());
		P_1 = 0;
		return true;
	}

	private static string GetTokenGetAssemblyName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		P_4.Append(P_7);
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -4 + 390;
		P_0 = num2;
		string result = default;
		return result;
	}

	private static bool EnumCategoryInstancesMaxGeneration(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = ((!((Object)(object)P_8.Current != (Object)null)) ? 1 : 0) * 1 + 283;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static List<getEncodedEnumTypeWaitCallback> UtfJsonEndEntity(Transform root)
	{
		int num = 403;
		int num2 = 403;
		num2 = 403;
		List<getEncodedEnumTypeWaitCallback> result = default;
		int num3 = default;
		List<getEncodedEnumTypeWaitCallback> list = default;
		Renderer[] array = default;
		Renderer[] array2 = default;
		int num4 = default;
		Renderer val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref list, ref array, ref array2, ref num4, ref val, root);
		}
		num2 = 403;
		return result;
	}

	private static Shader EnumCategoryInstancesCreateFormatter(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Shader val = P_10;
		P_1 = 0;
		return val;
	}

	private static Shader GetValueGetActivationContextData(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		P_0 = 262;
		Shader result = default;
		return result;
	}

	private static void IsCaseInsensitiveBitArrayEnumeratorSimple(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 470;
		P_0 = num;
	}

	private static string SetPathListFromTicks(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -4 + 390;
		P_0 = num2;
		string result = default;
		return result;
	}

	private static void AdjustPrivilegesgetNamespaceName(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		int num = ((P_5 < P_4.Length) ? 1 : 0) * -4 + 305;
		P_0 = num;
	}

	private unsafe static void getAccessRuleTypesetExceptionMessage(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		GetDocumentAddDiscretionaryAcl(P_10);
		Object.Destroy((Object)(object)P_7);
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[26]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[1] ^ 0xFD);
		((short[])P_4)[2] = 117;
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[5] ^ 0xA2);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[6] ^ 0xE7);
		((short[])P_4)[7] = 65;
		((short[])P_4)[8] = 99;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[9] ^ 0xD7);
		((short[])P_4)[10] = 111;
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[11] ^ 0x3E);
		((short[])P_4)[12] = 77;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[13] ^ 0x59);
		((short[])P_4)[14] = 100;
		((short[])P_4)[15] = 101;
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[16] ^ 0x5D);
		((short[])P_4)[17] = 93;
		((short[])P_4)[18] = 32;
		((short[])P_4)[19] = 77;
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[20] ^ 0x7A);
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[21] ^ 0x7E);
		((short[])P_4)[22] = 101;
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref IsPropertyResize.ParserAbandonedMutexException))[23] ^ 0x25);
		((short[])P_4)[24] = 32;
		((short[])P_4)[25] = 39;
		string text = new string((char[]?)value);
		string displayName = CBCSponsorInfo.DisplayName;
		object value2 = (obj = new char[58]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[0] ^ 0xD6);
		((short[])P_4)[1] = 32;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[2] ^ 0x75);
		((short[])P_4)[3] = 97;
		((short[])P_4)[4] = 115;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[5] ^ 0xF2);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[6] ^ 0xD9);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[7] ^ 0xC3);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[8] ^ 0xF8);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[9] ^ 0x6E);
		((short[])P_4)[10] = 115;
		((short[])P_4)[11] = 97;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[12] ^ 0xCF);
		((short[])P_4)[13] = 108;
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[14] ^ 0xDD);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[15] ^ 0x7B);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[16] ^ 0x89);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[17] ^ 0x10);
		((short[])P_4)[18] = 110;
		((short[])P_4)[19] = 100;
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[20] ^ 0x22);
		((short[])P_4)[21] = 114;
		((short[])P_4)[22] = 101;
		((short[])P_4)[23] = 114;
		((short[])P_4)[24] = 47;
		((short[])P_4)[25] = 109;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[26] ^ 0xCA);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[27] ^ 0x44);
		((short[])P_4)[28] = 101;
		((short[])P_4)[29] = 114;
		((short[])P_4)[30] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[30] ^ 0xA4);
		((short[])P_4)[31] = 97;
		((short[])P_4)[32] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[32] ^ 0x1F);
		((short[])P_4)[33] = 32;
		((short[])P_4)[34] = 112;
		((short[])P_4)[35] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[35] ^ 0x10);
		((short[])P_4)[36] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[36] ^ 0xAC);
		((short[])P_4)[37] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[37] ^ 0x14);
		((short[])P_4)[38] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[38] ^ 0x71);
		((short[])P_4)[39] = 32;
		((short[])P_4)[40] = 97;
		((short[])P_4)[41] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[41] ^ 0x3A);
		((short[])P_4)[42] = 116;
		((short[])P_4)[43] = 101;
		((short[])P_4)[44] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[44] ^ 0x5B);
		((short[])P_4)[45] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[45] ^ 0x97);
		((short[])P_4)[46] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[46] ^ 0x89);
		((short[])P_4)[47] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[47] ^ 0xDB);
		((short[])P_4)[48] = 101;
		((short[])P_4)[49] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[49] ^ 0xBF);
		((short[])P_4)[50] = 97;
		((short[])P_4)[51] = 114;
		((short[])P_4)[52] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[52] ^ 0xE);
		((short[])P_4)[53] = 116;
		((short[])P_4)[54] = 105;
		((short[])P_4)[55] = (short)(((byte*)Unsafe.AsPointer(ref HourLocation.AggregateExceptionGetNextAssembly))[55] ^ 0xAD);
		((short[])P_4)[56] = 110;
		((short[])P_4)[57] = 46;
		logger.Error(text + displayName + new string((char[]?)value2));
		P_1 = 0;
	}

	private static void ActorISectionEntry(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_7 == (Object)null)) ? 1 : 0) * 1 + 108;
		P_0 = num;
	}

	private static void ParallelGetRuntimeProperty(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -9 + 439;
		P_0 = num2;
	}

	private unsafe static void IteratorOfTToIteratorAdapterGetDeclaredProperty()
	{
		int num = 322;
		int num2 = 322;
		num2 = 322;
		int num3 = default;
		int num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref num4);
		}
		num2 = 322;
	}

	private unsafe static string YieldAwaitergetMode(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string text = P_9.Replace('\\', '/').ToLowerInvariant();
		P_10 = text;
		string text2 = P_10;
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 46;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PermissionsetControlPrincipal.getCapsLockEqual))[1] ^ 0x88);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref PermissionsetControlPrincipal.getCapsLockEqual))[2] ^ 0x6F);
		((short[])P_3)[3] = 101;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref PermissionsetControlPrincipal.getCapsLockEqual))[4] ^ 0xE9);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref PermissionsetControlPrincipal.getCapsLockEqual))[5] ^ 0xBF);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref PermissionsetControlPrincipal.getCapsLockEqual))[6] ^ 0xD8);
		int num = ((!text2.EndsWith(new string((char[]?)value))) ? 1 : 0) * 2 + 69;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void NetCodeGroupMinSize(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetOrderableDynamicPartitionsEnclosingMark.getPaddingL))[0] ^ 0x86);
		((short[])P_3)[1] = 68;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetOrderableDynamicPartitionsEnclosingMark.getPaddingL))[2] ^ 0x25);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetOrderableDynamicPartitionsEnclosingMark.getPaddingL))[4] ^ 0x8E);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetOrderableDynamicPartitionsEnclosingMark.getPaddingL))[5] ^ 0xBA);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetOrderableDynamicPartitionsEnclosingMark.getPaddingL))[8] ^ 0xE5);
		P_8.SetFloat(new string((char[]?)value), 10f);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 82;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[3] ^ 0x80);
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[6] ^ 0x13);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[7] ^ 0x13);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref CurrencyNegativePatternDebugOut.BitArrayEnumeratorSimpleIReadOnlyListToIVectorViewAdapter))[8] ^ 8);
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value2);
		object value3 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 84;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[1] ^ 0x15);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[3] ^ 0xF8);
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[5] ^ 0xFA);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[6] ^ 0x69);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[7] ^ 0x95);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[8] ^ 0x78);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[9] ^ 0x82);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref DiscretionaryAclUntrustedTokenSessionId.MachineAccountINVOCATIONFLAGSUNKNOWN))[10] ^ 0x47);
		P_8.SetOverrideTag(text, new string((char[]?)value3));
		object value4 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[2] ^ 0xC9);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[3] ^ 0xAD);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[4] ^ 0xC0);
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[6] ^ 0x42);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[7] ^ 0xE);
		((short[])P_3)[8] = 95;
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[11] ^ 0x28);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[12] ^ 6);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[13] ^ 0xB3);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[14] ^ 0x76);
		((short[])P_3)[15] = 82;
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[17] ^ 0xE5);
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[18] ^ 0x7D);
		((short[])P_3)[19] = 80;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[20] ^ 0x5A);
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[21] ^ 0xF2);
		((short[])P_3)[22] = 69;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref CCCDECLGetCountSafe.SoapYearMonthgetReturnTypeCustomAttributes))[23] ^ 0xB7);
		((short[])P_3)[24] = 84;
		P_8.EnableKeyword(new string((char[]?)value4));
		P_8.renderQueue = 3000;
		P_1 = 0;
	}

	private unsafe static Material wParamFlagsDebuggerBrowsableAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Expected Obj, but got Unknown
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Expected Obj, but got Unknown
		IsVolatilesetDayNames(P_4, P_7);
		Instance logger = Melon<Mod>.Logger;
		P_6 = new DefaultInterpolatedStringHandler(96, 6);
		object obj;
		object value = (obj = new char[45]);
		P_3 = obj;
		((short[])P_3)[0] = 91;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[1] ^ 0xCA);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[4] ^ 0x1E);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[6] ^ 0x98);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[7] ^ 0x77);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[11] ^ 0x23);
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[13] ^ 0x44);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[14] ^ 0xA);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[16] ^ 0x34);
		((short[])P_3)[17] = 93;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[18] ^ 0xFB);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[19] ^ 0x4B);
		((short[])P_3)[20] = 97;
		((short[])P_3)[21] = 116;
		((short[])P_3)[22] = 101;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[23] ^ 0x93);
		((short[])P_3)[24] = 105;
		((short[])P_3)[25] = 97;
		((short[])P_3)[26] = 108;
		((short[])P_3)[27] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[27] ^ 0x48);
		((short[])P_3)[28] = 114;
		((short[])P_3)[29] = 101;
		((short[])P_3)[30] = 97;
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[31] ^ 0xEF);
		((short[])P_3)[32] = 121;
		((short[])P_3)[33] = 58;
		((short[])P_3)[34] = 32;
		((short[])P_3)[35] = 114;
		((short[])P_3)[36] = 101;
		((short[])P_3)[37] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[37] ^ 0xB2);
		((short[])P_3)[38] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[38] ^ 0xC2);
		((short[])P_3)[39] = 101;
		((short[])P_3)[40] = 114;
		((short[])P_3)[41] = 101;
		((short[])P_3)[42] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[42] ^ 0x15);
		((short[])P_3)[43] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[43] ^ 0x4E);
		((short[])P_3)[44] = 39;
		P_6.AppendLiteral(new string((char[]?)value));
		P_6.AppendFormatted(((Object)P_9).name);
		object value2 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[0] ^ 0x82);
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[3] ^ 0xD1);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[4] ^ 0x44);
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[6] ^ 0x72);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[7] ^ 0x8B);
		P_6.AppendLiteral(new string((char[]?)value2));
		P_6.AppendFormatted(P_10);
		object value3 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref EnumComponentsBlockLongPaths.ExchangeSharedStatics))[0] ^ 0x92);
		((short[])P_3)[1] = 32;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = 111;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref EnumComponentsBlockLongPaths.ExchangeSharedStatics))[4] ^ 0x63);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = 99;
		((short[])P_3)[7] = 101;
		((short[])P_3)[8] = 61;
		((short[])P_3)[9] = 39;
		P_6.AppendLiteral(new string((char[]?)value3));
		object obj2 = ((P_7 != null) ? ((Object)P_7).name : null);
		if (obj2 == null)
		{
			object value4 = (obj = new char[4]);
			P_3 = obj;
			((short[])P_3)[0] = 110;
			((short[])P_3)[1] = 117;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ToLongTimeStringDisallowPublisherPolicy.AddClaimConstructorCallMessage))[2] ^ 0xCA);
			((short[])P_3)[3] = 108;
			obj2 = new string((char[]?)value4);
		}
		P_6.AppendFormatted((string?)obj2);
		object value5 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[1] ^ 0xD1);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[2] ^ 0x56);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[4] ^ 0xB4);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[6] ^ 0x38);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[7] ^ 0x9C);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[8] ^ 0xC7);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[9] ^ 0xB6);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[10] ^ 0xBB);
		P_6.AppendLiteral(new string((char[]?)value5));
		Shader shader = P_4.shader;
		object obj3 = ((shader != null) ? ((Object)shader).name : null);
		if (obj3 == null)
		{
			object value6 = (obj = new char[4]);
			P_3 = obj;
			((short[])P_3)[0] = 110;
			((short[])P_3)[1] = 117;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CanonEmptyCAHolder.IsAsyncNTAccount))[2] ^ 0x85);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CanonEmptyCAHolder.IsAsyncNTAccount))[3] ^ 0xA7);
			obj3 = new string((char[]?)value6);
		}
		P_6.AppendFormatted((string?)obj3);
		object value7 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = 98;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[4] ^ 0xFA);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[5] ^ 0xC5);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[6] ^ 0xB2);
		((short[])P_3)[7] = 77;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[8] ^ 0x51);
		((short[])P_3)[9] = 112;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[10] ^ 0x45);
		((short[])P_3)[11] = 39;
		P_6.AppendLiteral(new string((char[]?)value7));
		P_6.AppendFormatted(ReadDataBinderState(P_4));
		object value8 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = 113;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[4] ^ 0xCF);
		((short[])P_3)[5] = 101;
		((short[])P_3)[6] = 117;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[7] ^ 0x70);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[8] ^ 0xC4);
		P_6.AppendLiteral(new string((char[]?)value8));
		P_6.AppendFormatted(P_4.renderQueue);
		object value9 = (obj = new char[1]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref NternalgetOSDescription.GenitiveValues))[0] ^ 0x78);
		P_6.AppendLiteral(new string((char[]?)value9));
		logger.Msg(P_6.ToStringAndClear());
		Material val = P_4;
		P_1 = 0;
		return val;
	}

	private static string OrdinalComparergetSortableDateTimePattern(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Texture P_4, Material P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		string name = ((Object)P_4).name;
		P_1 = 0;
		return name;
	}

	private static void TokenElevationTypeChangeId(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		P_0 = 367;
	}

	private unsafe static bool GACStrongNameKeyGenEx(Material material)
	{
		int num = 267;
		int num2 = 267;
		num2 = 267;
		bool result = default;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, Material, bool>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, material);
		}
		num2 = 267;
		return result;
	}

	private static void getHashSizeEndInvoke(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		Animator[] array = P_3;
		P_4 = array;
		int num = 0;
		P_5 = num;
		P_0 = 304;
	}

	private unsafe static void SetOnCountdownMresTokenRestrictedDeviceGroups(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		bool flag = true;
		P_5 = flag;
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[2] ^ 0x20);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[3] ^ 0x82);
		((short[])P_3)[4] = 108;
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 229;
		P_0 = num;
	}

	private static bool GetPInvokeMapRegisterWellKnownServiceType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_8.Dispose();
		P_1 = 3;
		bool result = default;
		return result;
	}

	private unsafe static bool getCanSeekAddAuditRule(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)P_5).transform;
		P_3 = transform;
		string name = ((Object)P_3).name;
		object obj;
		object value = (obj = new char[11]);
		P_4 = obj;
		((short[])P_4)[0] = 84;
		((short[])P_4)[1] = 104;
		((short[])P_4)[2] = 105;
		((short[])P_4)[3] = 114;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[4] ^ 0x3F);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[5] ^ 0xFC);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[6] ^ 0xAF);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[7] ^ 0xB4);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[8] ^ 0x81);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[9] ^ 0xD2);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref getUnicodegetSkipVerificationInFullTrust.getSupportsDaylightSavingTimeNullableEqualityComparer))[10] ^ 0x75);
		int num = (string.Equals(name, new string((char[]?)value), StringComparison.OrdinalIgnoreCase) ? 1 : 0) * 1 + 94;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void GetReaderCommonAdminTools(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		Animator[] array = Il2CppArrayBase<Animator>.op_Implicit(P_10.GetComponentsInChildren<Animator>(true));
		P_3 = array;
		int num = ((P_3 == null) ? 1 : 0) * 5 + 300;
		P_0 = num;
	}

	private static void getKeyContainerNameIStore(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		P_6.SetFloat(P_5, P_8);
		P_1 = 0;
	}

	private static Material AppDomainTimerSafeHandlegetInheritedObjectAceType(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 1 + 151;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static Color LogLevelSupportsInterface(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Color color = P_6.GetColor(P_5);
		P_1 = 0;
		return color;
	}

	private static bool MemberTypesTypeDef(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_1 = 0;
		return false;
	}

	private static Material OidKeyTypeAtId(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		P_10.Add(P_5);
		Material val = P_5;
		P_1 = 0;
		return val;
	}

	private unsafe static void ContractPublicPropertyNameAttributePropSet()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref AppDomainSortingSetupInfoCO.MethodCacheFlagsLowestBreakIteration);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 74;
		int num4 = 74;
		num4 = 74;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		int num27 = default;
		Animator[] array6 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		Animator[] array7 = default;
		int num28 = default;
		Animator val = default;
		Transform val2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 725:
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
							num10 = *(int*)(ptr + 152 + num9 * 80 + 48 + num2);
							num11 = *(int*)(ptr + 152 + num9 * 80 + 24 + num2);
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
						int num13 = *(int*)(ptr + 152 + num12 * 80 + 72 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
								{
									int num16 = (int)array[7];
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
											num8 = *(int*)(ptr + 392 + num9 * 80 + 48 + num2);
											num7 = *(int*)(ptr + 392 + num9 * 80 + 24 + num2);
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
										num12 = *(int*)(ptr + 392 + num13 * 80 + 72 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[2];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[6];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[7];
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
											num10 = *(int*)(ptr + 392 + num9 * 80 + 48 + num2);
											num11 = *(int*)(ptr + 392 + num9 * 80 + 24 + num2);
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
										num13 = *(int*)(ptr + 392 + num12 * 80 + 72 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[2];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 24 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 24 + num2);
									if (3 != num8)
									{
										goto IL_05d1;
									}
									num7 = *(int*)(ptr + num6 + 72 + num2);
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
											num6 = *(int*)(ptr + num6 + 56 + num2);
											continue;
										}
									}
									goto IL_0639;
								}
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_04fc;
							IL_05d1:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_0758;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[7] + 56 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 24 + num2);
							if (3 != num22)
							{
								goto IL_009e;
							}
							num14 = *(int*)(ptr + num5 + 72 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[4]))
								{
									num5 = *(int*)(ptr + num5 + 56 + num2);
									continue;
								}
							}
							goto IL_00f9;
						}
						goto IL_02b6;
						IL_02b6:
						array = (object[])array[2];
						ex = (Exception)array4[4];
						num23 = (int)array4[3];
						continue;
						IL_0639:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 48 + num2) + 40 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 64 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[2] = array;
								array4[4] = ex;
								array4[3] = num15;
								array4[7] = num18;
								array4[6] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 64 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 64 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 64 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[2] = array;
								array4[4] = ex;
								array4[3] = num15;
								array4[7] = num9;
								array4[0] = num18;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 64 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 40 + num2);
						}
						break;
						IL_00f9:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 48 + num2) + 40 + num2);
						num15 = (int)array4[3];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 64 + num2);
								ex2 = (Exception)array4[4];
								array = (object[])array[2];
								array5 = new object[8];
								array5[5] = 0;
								array5[2] = array;
								array5[4] = array4[4];
								array5[3] = (int)array4[3];
								array5[7] = num13;
								array5[6] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 64 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 64 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 64 + num2);
								array = (object[])array[2];
								array5 = new object[8];
								array5[5] = 0;
								array5[2] = array;
								array5[4] = array4[4];
								array5[3] = (int)array4[3];
								array5[7] = num19;
								array5[0] = num13;
								array5[6] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 64 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 40 + num2);
						}
						break;
						IL_0758:
						num24 = *(int*)(ptr + num6 + 40 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[2] = array;
						array4[4] = ex;
						array4[3] = num15;
						array4[7] = num6;
						array4[6] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 40 + num2);
						break;
						IL_04fc:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 64 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
						}
						num18 = *(int*)(ptr + num12 + 64 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[2] = array;
						array4[4] = ex;
						array4[3] = num15;
						array4[7] = -1;
						array4[0] = -1;
						array4[6] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 64 + num2);
						break;
						IL_009e:
						if (1 != num22)
						{
							goto IL_02b6;
						}
						num6 = *(int*)(ptr + num5 + 40 + num2);
						ex2 = (Exception)array4[4];
						array = (object[])array[2];
						array5 = new object[8];
						array5[5] = 0;
						array5[2] = array;
						array5[4] = array4[4];
						array5[3] = (int)array4[3];
						array5[7] = num5;
						array5[6] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 40 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 74;
						return;
					case 4:
					{
						num4 = 74;
						int num14 = num26;
						int num29 = num14;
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
							num7 = *(int*)(ptr + 152 + num6 * 80 + 48 + num2);
							num8 = *(int*)(ptr + 152 + num6 * 80 + 24 + num2);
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
						int num19 = *(int*)(ptr + 152 + num15 * 80 + 72 + num2);
						int num13 = num19;
						num8 = num29;
						num7 = 0;
						num6 = 2;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 152 + num5 * 80 + 48 + num2);
							num22 = *(int*)(ptr + 152 + num5 * 80 + 24 + num2);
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
						int num9 = *(int*)(ptr + 152 + num15 * 80 + 72 + num2);
						num19 = num9;
						num22 = num29;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 392 + num6 * 80 + 48 + num2);
							num8 = *(int*)(ptr + 392 + num6 * 80 + 24 + num2);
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
						int num10 = *(int*)(ptr + 392 + num15 * 80 + 72 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[5] != 1)
							{
								int num30 = (int)array[7];
								int num31;
								if (num13 == -1)
								{
									num31 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 56 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 392 + num6 * 80 + 48 + num2);
										num14 = *(int*)(ptr + 392 + num6 * 80 + 24 + num2);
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
									num15 = *(int*)(ptr + 392 + num10 * 80 + 72 + num2);
									num31 = num15;
								}
								if (num30 == num31)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 40 + num2);
											continue;
										}
										goto IL_0a0f;
									}
									num3 = num29;
									break;
								}
								if ((int)array[7] == num9)
								{
									num3 = num29;
									break;
								}
								array = (object[])array[2];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 40 + num2);
									continue;
								}
								goto IL_0ada;
							}
							num3 = num29;
							break;
							IL_0a0f:
							num10 = *(int*)(ptr + num13 + 64 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 64 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[2] = array;
								array4[1] = num29;
								array4[7] = num10;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num10 + 64 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
							continue;
							IL_0ada:
							num14 = *(int*)(ptr + num13 + 64 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 64 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[2] = array;
								array4[1] = num29;
								array4[7] = num14;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num14 + 64 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 40 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref num27, ref array6, ref ex3, ref defaultInterpolatedStringHandler, ref obj3, ref array7, ref num28, ref val, ref val2);
						break;
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try001a_dispatch = 725;
					continue;
				}
				throw ex4;
			}
		}
	}

	private unsafe static string ReadDataBinderState(Material material)
	{
		int num = 440;
		int num2 = 440;
		num2 = 440;
		string result = default;
		int num3 = default;
		object obj = default;
		Texture val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref Texture, Material, string>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref val, material);
		}
		num2 = 440;
		return result;
	}

	private static void IntPtrgetAsyncDelegate(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		LargestWindowHeightGetInvalidFileNameChars.RemoveAt(P_7);
		P_1 = 0;
	}

	private static string GetMethodBodysetAppDomainManagerType(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		string result = P_3;
		P_1 = 0;
		return result;
	}

	private static void BaseStreamgetIsDS(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		P_4 = flag;
		int num = ((P_7.a < 0.999f) ? 1 : 0) * 5 + 223;
		P_0 = num;
	}

	private static bool getIsJITTrackingEnabledFUNCPUREVIRTUAL(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
	{
		int num = ((P_3 == null) ? 1 : 0) * 3 + 329;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Texture getObjectFlagsDefaultString(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		P_1 = 0;
		return null;
	}

	private static List<getEncodedEnumTypeWaitCallback> CheckedOneWayWorldAuthority(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		P_3.Add(new getEncodedEnumTypeWaitCallback(P_7, P_7.enabled));
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -7 + 415;
		P_0 = num2;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static string LastPrimitiveAllowOnlyFipsAlgorithms(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		StringBuilder stringBuilder = new StringBuilder(P_3.Length);
		P_4 = stringBuilder;
		int num = 0;
		P_5 = num;
		P_0 = 401;
		string result = default;
		return result;
	}

	private unsafe static void IndexerGetDelegateCombine()
	{
		int num = 498;
		int num2 = 498;
		num2 = 498;
		int num3 = default;
		int num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref num4);
		}
		num2 = 498;
	}

	private static Transform ValueAtReturnMinutes(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		Transform[] array = Il2CppArrayBase<Transform>.op_Implicit(((Component)P_7).GetComponentsInChildren<Transform>(true));
		P_3 = array;
		int num = ((P_3 != null) ? 1 : 0) * 1 + 537;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private unsafe static string IChannelMethodAttributes(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string text = P_12.ToLowerInvariant();
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 46;
		((short[])P_3)[1] = 112;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ThreadPoolEnqueueWorkFUNCFLAGFRESTRICTED.IChannelReceiverHookCosh))[2] ^ 2);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ThreadPoolEnqueueWorkFUNCFLAGFRESTRICTED.IChannelReceiverHookCosh))[3] ^ 0xF9);
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = 98;
		string text2 = text + new string((char[]?)value);
		P_4 = text2;
		P_5 = P_11;
		int num = 0;
		P_6 = num;
		P_0 = 65;
		string result = default;
		return result;
	}

	private unsafe static void sharedPStateFlagsMuiResourceTypeIdIntEntry()
	{
		int num = 374;
		int num2 = 374;
		num2 = 374;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3);
		}
		num2 = 374;
	}

	private static void NullTypeInfoDigitFormat(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		int num = ((P_14 == null) ? 1 : 0) * 1 + 360;
		P_0 = num;
	}

	private static bool RuntimePropertyInfoDynamicResolver(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		P_1 = 0;
		return false;
	}

	private static bool CMSASSEMBLYREFERENCEFLAGVISIBLESatellite(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		int num = (ReadTimeoutsetDisallowBindingRedirects ? 1 : 0) * 1 + 37;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Material CalendarWeekRulesetSharedState(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Material val = P_4;
		P_1 = 0;
		return val;
	}

	private unsafe static void RemoveSurrogateFileAssociationEntry(string name, Material material)
	{
		int num = 375;
		int num2 = 375;
		num2 = 375;
		int num3 = default;
		string text = default;
		string text2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref text, ref text2, material, name);
		}
		num2 = 375;
	}

	private static void getMajorgetCurrencyNativeName(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = ((P_6.Length != 0) ? 1 : 0) * 1 + 433;
		P_0 = num;
	}

	private unsafe static void JAPANESELUNISOLARRunImpersonated(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CreateValueCallbackTrackingServices.IsolatedStoragePermissionStindI))[0] ^ 0xAA);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 114;
		((short[])P_3)[3] = 99;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref CreateValueCallbackTrackingServices.IsolatedStoragePermissionStindI))[4] ^ 0xCC);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CreateValueCallbackTrackingServices.IsolatedStoragePermissionStindI))[5] ^ 0x35);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CreateValueCallbackTrackingServices.IsolatedStoragePermissionStindI))[6] ^ 0xE2);
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		P_8.SetFloat(new string((char[]?)value), 5f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[0] ^ 8);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[1] ^ 0x86);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[2] ^ 0xD2);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[6] ^ 0xF9);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[7] ^ 0xCF);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[8] ^ 0xFC);
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 245;
		P_0 = num;
	}

	private static void CreateActContextParametersParameterToken(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		P_1 = 0;
	}

	private static void getObjectAceTypeThreadTransfer(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		P_1 = 0;
	}

	private unsafe static Shader ThreadPoolEnqueueWorkObjectStrongNameSignatureVerificationEx(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		string[] array = new string[4];
		object obj;
		object value = (obj = new char[29]);
		P_4 = obj;
		((short[])P_4)[0] = 85;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[1] ^ 0xD4);
		((short[])P_4)[2] = 105;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[3] ^ 0);
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 114;
		((short[])P_4)[6] = 115;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[7] ^ 0x34);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[8] ^ 0xC1);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[9] ^ 0x6C);
		((short[])P_4)[10] = 82;
		((short[])P_4)[11] = 101;
		((short[])P_4)[12] = 110;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[13] ^ 0x10);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[14] ^ 0x90);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[15] ^ 0xA0);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[16] ^ 0xA4);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[17] ^ 0xDE);
		((short[])P_4)[18] = 105;
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[19] ^ 0x57);
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[20] ^ 0xC4);
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[21] ^ 0xCA);
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[22] ^ 0xC1);
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[23] ^ 0x14);
		((short[])P_4)[24] = 101;
		((short[])P_4)[25] = 47;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[26] ^ 0x97);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[27] ^ 0x57);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref AwaitTaskContinuationGetIDsOfNames.PowIsOKToActivate))[28] ^ 0x4D);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[36]);
		P_4 = obj;
		((short[])P_4)[0] = 85;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[1] ^ 0xB4);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[2] ^ 0xB8);
		((short[])P_4)[3] = 118;
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 114;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[6] ^ 0xB6);
		((short[])P_4)[7] = 97;
		((short[])P_4)[8] = 108;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[9] ^ 0x67);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[10] ^ 0x66);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[11] ^ 0xD7);
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[12] ^ 0x5F);
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[13] ^ 0xFA);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[14] ^ 0x59);
		((short[])P_4)[15] = 114;
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[16] ^ 0xF7);
		((short[])P_4)[17] = 80;
		((short[])P_4)[18] = 105;
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[19] ^ 0xB9);
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[20] ^ 8);
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[21] ^ 0x7B);
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[22] ^ 0xEA);
		((short[])P_4)[23] = 110;
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[24] ^ 0xF7);
		((short[])P_4)[25] = 47;
		((short[])P_4)[26] = 83;
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[27] ^ 0x4D);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[28] ^ 0x27);
		((short[])P_4)[29] = 112;
		((short[])P_4)[30] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[30] ^ 0x17);
		((short[])P_4)[31] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[31] ^ 0xFA);
		((short[])P_4)[32] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[32] ^ 0xD6);
		((short[])P_4)[33] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[33] ^ 0x33);
		((short[])P_4)[34] = (short)(((byte*)Unsafe.AsPointer(ref ToUpperInvariantEndEntity.TokenDeviceGroupsHighest))[34] ^ 2);
		((short[])P_4)[35] = 116;
		array[1] = new string((char[]?)value2);
		object value3 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ProcessorArchitectureARMmhandle.PtrToStringAutoDYN))[0] ^ 0x33);
		((short[])P_4)[1] = 116;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref ProcessorArchitectureARMmhandle.PtrToStringAutoDYN))[2] ^ 0xDF);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ProcessorArchitectureARMmhandle.PtrToStringAutoDYN))[3] ^ 0xB);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref ProcessorArchitectureARMmhandle.PtrToStringAutoDYN))[4] ^ 0x60);
		((short[])P_4)[5] = 97;
		((short[])P_4)[6] = 114;
		((short[])P_4)[7] = 100;
		array[2] = new string((char[]?)value3);
		object value4 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[0] ^ 0x2C);
		((short[])P_4)[1] = 110;
		((short[])P_4)[2] = 108;
		((short[])P_4)[3] = 105;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[4] ^ 0x53);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[5] ^ 0xBE);
		((short[])P_4)[6] = 84;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[7] ^ 0x8A);
		((short[])P_4)[8] = 120;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[9] ^ 0xF7);
		((short[])P_4)[10] = 117;
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[11] ^ 0xAE);
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref getRuleSetgetBinder.ProfileOptimizationClassType))[12] ^ 0x88);
		array[3] = new string((char[]?)value4);
		string[] array2 = array;
		P_5 = array2;
		int num = 0;
		P_6 = num;
		P_0 = 257;
		Shader result = default;
		return result;
	}

	private static Material ReferenceAssemblyAttributeEncrypt(ref int P_0, ref int P_1, ref int P_2, Material P_3)
	{
		int num = ((!((Object)(object)P_3 == (Object)null)) ? 1 : 0) * 1 + 197;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void SafeHeapHandleCacheKeySpec(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		((IDisposable)P_4/*cast due to constrained. prefix*/).Dispose();
		P_1 = 4;
	}

	private unsafe static void RegistryKeyISymbolDocument(GameObject instance)
	{
		int num = 299;
		int num2 = 299;
		num2 = 299;
		int num3 = default;
		Animator[] array = default;
		Animator[] array2 = default;
		int num4 = default;
		Animator val = default;
		Animation[] array3 = default;
		Animation[] array4 = default;
		Animation val2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref array2, ref num4, ref val, ref array3, ref array4, ref val2, instance);
		}
		num2 = 299;
	}

	private static string InternalSTGetUserStore(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		int num = ((!((Object)(object)P_6 == (Object)null)) ? 1 : 0) * 1 + 546;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void FLicensedgetWrite(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 1 + 463;
		P_0 = num;
	}

	private unsafe static void ResolveDangerousGetRawExecutionContext(Material material, Material source, Color baseColor)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int num = 218;
		int num2 = 218;
		num2 = 218;
		int num3 = default;
		object obj = default;
		bool flag = default;
		bool flag2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref flag, ref flag2, source, baseColor, material);
		}
		num2 = 218;
	}

	private static bool SingleProducerSingleConsumerQueueReadDouble(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = ((!((Object)(object)P_10 == (Object)null)) ? 1 : 0) * 1 + 273;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static Transform SpecifyKindMaxCharCount(Transform root, string childName)
	{
		int num = 533;
		int num2 = 533;
		num2 = 533;
		Transform result = default;
		int num3 = default;
		Transform[] array = default;
		Transform[] array2 = default;
		int num4 = default;
		Transform val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref array2, ref num4, ref val, root, childName);
		}
		num2 = 533;
		return result;
	}

	private static List<Material> ErasUnsafeAddrOfPinnedArrayElement(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		int num = P_7 + 1;
		P_7 = num;
		int num2 = ((P_7 < P_6.Length) ? 1 : 0) * -12 + 137;
		P_0 = num2;
		List<Material> result = default;
		return result;
	}

	private static Transform WantsToListenDelegation(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		P_1 = 0;
		return null;
	}

	private static void AssemblyHashAlgorithmDigit(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		Animation[] array = Il2CppArrayBase<Animation>.op_Implicit(P_10.GetComponentsInChildren<Animation>(true));
		P_7 = array;
		int num = ((P_7 != null) ? 1 : 0) * 1 + 306;
		P_0 = num;
	}

	private static void UnhandledExceptionEventArgsCharEnumerator(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		P_1 = 0;
	}

	private static bool AdminIsFamily(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_0 = 42;
		bool result = default;
		return result;
	}

	private static void NonBlockingbody(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		P_1 = 0;
	}

	private static void getEmbeddedCustomMarshaler(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = P_7 + 1;
		P_7 = num;
		int num2 = ((P_7 < P_6.Length) ? 1 : 0) * -4 + 487;
		P_0 = num2;
	}

	private static Material SafeBufferFileSystemInfoResultHandler(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Material val = P_3;
		P_1 = 0;
		return val;
	}

	private static bool CalculateDelimiterOfDeploymentsBasedOnQuotaParameterBuilder(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		int num = ((!((Object)(object)((Component)P_5).transform == (Object)null)) ? 1 : 0) * 1 + 92;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void ConsoleCancelEventArgsgetViewAndModify(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetDisplayNamegetUseMachineKeyStore.BeginLoaderMaximum))[3] ^ 0xD5);
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetDisplayNamegetUseMachineKeyStore.BeginLoaderMaximum))[5] ^ 0x49);
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetDisplayNamegetUseMachineKeyStore.BeginLoaderMaximum))[7] ^ 0xC5);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetDisplayNamegetUseMachineKeyStore.BeginLoaderMaximum))[8] ^ 0xC9);
		((short[])P_3)[9] = 114;
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CustomAttributeNamedArgumentAccountGuestSid.LoaderOptimizationIDLFLAG))[3] ^ 0xB4);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref CustomAttributeNamedArgumentAccountGuestSid.LoaderOptimizationIDLFLAG))[4] ^ 0xBC);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CustomAttributeNamedArgumentAccountGuestSid.LoaderOptimizationIDLFLAG))[5] ^ 0xBB);
		array[1] = new string((char[]?)value2);
		Color val = SynchronizedServerContextSinkDuplicateEvidenceAction(P_7, white, array);
		P_4 = val;
		int num = (((!(P_4.maxColorComponent >= 0.01f)) ? 1 : 0) + -1) * -1 * 1 + 162;
		P_0 = num;
	}

	private static Material getExcludeReadBufferAsyncd(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		P_1 = 0;
		return null;
	}

	private static void EnumInTypeFixedCountFlag(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		CodeXmlNamespaceForClrTypeNamespaceGetUnicode(P_3);
		int num = P_3 - 1;
		P_3 = num;
		int num2 = (((P_3 < 0) ? 1 : 0) + -1) * -1 * -2 + 501;
		P_0 = num2;
	}

	private unsafe static void DNNdTraceOperationRelation(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[0] ^ 7);
		((short[])P_3)[1] = 65;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[2] ^ 0x73);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[3] ^ 0xC1);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[4] ^ 0xD);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[6] ^ 0x9C);
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = 105;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[9] ^ 0x36);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 231;
		P_0 = num;
	}

	private static Color ProcessSetLastWriteTimeUtc(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 349;
		P_0 = num2;
		Color result = default;
		return result;
	}

	private unsafe static bool GetDateTimeLegacyBehavior(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_4 = P_3;
		P_5 = new DefaultInterpolatedStringHandler(40, 1);
		object obj;
		object value = (obj = new char[40]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[0] ^ 0x2E);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[1] ^ 0xC9);
		((short[])P_6)[2] = 115;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[3] ^ 0xF7);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[4] ^ 0xD0);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[5] ^ 0xC5);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[6] ^ 0x7A);
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[8] ^ 0xE2);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[9] ^ 0xD5);
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[10] ^ 0xD);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[11] ^ 0x9A);
		((short[])P_6)[12] = 108;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[13] ^ 0x7E);
		((short[])P_6)[14] = 101;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[15] ^ 0xAB);
		((short[])P_6)[16] = 32;
		((short[])P_6)[17] = 105;
		((short[])P_6)[18] = 110;
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[19] ^ 0x55);
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[20] ^ 0x68);
		((short[])P_6)[21] = 105;
		((short[])P_6)[22] = 97;
		((short[])P_6)[23] = 108;
		((short[])P_6)[24] = 105;
		((short[])P_6)[25] = 122;
		((short[])P_6)[26] = 97;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[27] ^ 0xD6);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[28] ^ 0x22);
		((short[])P_6)[29] = 111;
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[30] ^ 0x6B);
		((short[])P_6)[31] = 32;
		((short[])P_6)[32] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[32] ^ 0xDE);
		((short[])P_6)[33] = 97;
		((short[])P_6)[34] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[34] ^ 0xAF);
		((short[])P_6)[35] = 108;
		((short[])P_6)[36] = 101;
		((short[])P_6)[37] = 100;
		((short[])P_6)[38] = (short)(((byte*)Unsafe.AsPointer(ref RunModuleConstructorgetIsDynamic.TimerStore))[38] ^ 0x43);
		((short[])P_6)[39] = 32;
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_4);
		getOEMCodePageOnFinalRelease(P_5.ToStringAndClear());
		bool flag = false;
		P_7 = flag;
		P_1 = 4;
		P_2 = 55;
		bool result = default;
		return result;
	}

	private static void TokenVirtualizationAllowedNullInput(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		P_1 = 0;
	}

	private static void UnmgdSecurityPermission(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int instanceID = ((Object)P_6).GetInstanceID();
		P_7 = instanceID;
		int num = ((!P_4.Add(P_7)) ? 1 : 0) * 1 + 518;
		P_0 = num;
	}

	private unsafe static void GetDocumentAddDiscretionaryAcl(List<Material> materials)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref BaseFormattingOptionsautoFlush.ThreadInterruptedExceptionSqrt);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 512;
		int num4 = 512;
		num4 = 512;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		HashSet<int> hashSet = default;
		List<Material>.Enumerator enumerator = default;
		Material val = default;
		int num27 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 1040:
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
							num10 = *(int*)(ptr + 152 + num9 * 80 + 8 + num2);
							num11 = *(int*)(ptr + 152 + num9 * 80 + 72 + num2);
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
						int num13 = *(int*)(ptr + 152 + num12 * 80 + 64 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[0] == 0)
								{
									int num16 = (int)array[6];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 8 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 392 + num9 * 40 + num2);
											num7 = *(int*)(ptr + 392 + num9 * 40 + 32 + num2);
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
										num12 = *(int*)(ptr + 392 + num13 * 40 + 24 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[7];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[1];
									if (num19 != 1 && num19 != 0 && num19 == 2)
									{
										break;
									}
									int num20 = (int)array[6];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 8 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 392 + num9 * 40 + num2);
											num11 = *(int*)(ptr + 392 + num9 * 40 + 32 + num2);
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
										num13 = *(int*)(ptr + 392 + num12 * 40 + 24 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[7];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 40 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 96 + num2);
									if (0 != num8)
									{
										goto IL_06f7;
									}
									num7 = *(int*)(ptr + num6 + 80 + num2);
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
											num6 = *(int*)(ptr + num6 + 32 + num2);
											continue;
										}
									}
									goto IL_075c;
								}
								num14 = *(int*)(ptr + num14 + num2);
								continue;
							}
							goto IL_062e;
							IL_06f7:
							if (4 != num8)
							{
								num14 = *(int*)(ptr + num14 + num2);
								continue;
							}
							goto IL_0868;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[6] + 32 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 96 + num2);
							if (0 != num22)
							{
								goto IL_01ec;
							}
							num14 = *(int*)(ptr + num5 + 80 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[5]))
								{
									num5 = *(int*)(ptr + num5 + 32 + num2);
									continue;
								}
							}
							goto IL_0247;
						}
						goto IL_03f1;
						IL_03f1:
						array = (object[])array[7];
						ex = (Exception)array4[5];
						num23 = (int)array4[2];
						continue;
						IL_075c:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 8 + num2) + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[0] = 1;
								array4[7] = array;
								array4[5] = ex;
								array4[2] = num15;
								array4[6] = num18;
								array4[1] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 32 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + num2);
								array4 = new object[8];
								array4[0] = 1;
								array4[7] = array;
								array4[5] = ex;
								array4[2] = num15;
								array4[6] = num9;
								array4[3] = num18;
								array4[1] = 0;
								array = array4;
								num3 = *(int*)(ptr + num9 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + num2);
						}
						break;
						IL_0247:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 8 + num2) + num2);
						num15 = (int)array4[2];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + num2);
								ex2 = (Exception)array4[5];
								array = (object[])array[7];
								array5 = new object[8];
								array5[0] = 1;
								array5[7] = array;
								array5[5] = array4[5];
								array5[2] = (int)array4[2];
								array5[6] = num13;
								array5[1] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 32 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + num2);
								array = (object[])array[7];
								array5 = new object[8];
								array5[0] = 1;
								array5[7] = array;
								array5[5] = array4[5];
								array5[2] = (int)array4[2];
								array5[6] = num19;
								array5[3] = num13;
								array5[1] = 0;
								array = array5;
								num3 = *(int*)(ptr + num19 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + num2);
						}
						break;
						IL_0868:
						num24 = *(int*)(ptr + num6 + 88 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[0] = 1;
						array4[7] = array;
						array4[5] = ex;
						array4[2] = num15;
						array4[6] = num6;
						array4[1] = 2;
						array = array4;
						num3 = *(int*)(ptr + num6 + 88 + num2);
						break;
						IL_062e:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 32 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + num2);
						}
						num18 = *(int*)(ptr + num12 + num2);
						array4 = new object[8];
						array4[0] = 1;
						array4[7] = array;
						array4[5] = ex;
						array4[2] = num15;
						array4[6] = -1;
						array4[3] = -1;
						array4[1] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + num2);
						break;
						IL_01ec:
						if (4 != num22)
						{
							goto IL_03f1;
						}
						num6 = *(int*)(ptr + num5 + 88 + num2);
						ex2 = (Exception)array4[5];
						array = (object[])array[7];
						array5 = new object[8];
						array5[0] = 1;
						array5[7] = array;
						array5[5] = array4[5];
						array5[2] = (int)array4[2];
						array5[6] = num5;
						array5[1] = 2;
						array = array5;
						num3 = *(int*)(ptr + num5 + 88 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					int num28;
					int num19;
					int num9;
					int num15;
					int num10;
					int num22;
					int num14;
					switch (num4)
					{
					case 0:
						num4 = 512;
						return;
					case 1:
						num4 = 512;
						if ((int)array[0] != 0)
						{
							num10 = (int)array[3];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 8 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[6] + 8 + num2) + num2);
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
									Exception ex3 = (Exception)array[5];
									num19 = *(int*)(ptr + num10 + num2);
									ex2 = ex3;
									array = (object[])array[7];
									object[] array4 = new object[8];
									array4[0] = 1;
									array4[7] = array;
									array4[5] = ex3;
									array4[6] = num10;
									array4[1] = 1;
									array = array4;
									num3 = *(int*)(ptr + num10 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 32 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + num2);
									array[6] = num9;
									array[1] = 0;
									num3 = *(int*)(ptr + num9 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + num2);
							}
							continue;
						}
						num14 = (int)array[4];
						array = (object[])array[7];
						num28 = num14;
						break;
					case 4:
						num4 = 512;
						num9 = num26;
						num28 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref hashSet, ref enumerator, ref val, ref num27, materials);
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
						num7 = *(int*)(ptr + 152 + num6 * 80 + 8 + num2);
						num8 = *(int*)(ptr + 152 + num6 * 80 + 72 + num2);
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
					num19 = *(int*)(ptr + 152 + num15 * 80 + 64 + num2);
					int num13 = num19;
					num8 = num28;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 152 + num5 * 80 + 8 + num2);
						num22 = *(int*)(ptr + 152 + num5 * 80 + 72 + num2);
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
					num9 = *(int*)(ptr + 152 + num15 * 80 + 64 + num2);
					num19 = num9;
					num22 = num28;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 392 + num6 * 40 + num2);
						num8 = *(int*)(ptr + 392 + num6 * 40 + 32 + num2);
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
					num10 = *(int*)(ptr + 392 + num15 * 40 + 24 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[0] != 0)
						{
							int num29 = (int)array[6];
							int num30;
							if (num13 == -1)
							{
								num30 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 8 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 392 + num6 * 40 + num2);
									num14 = *(int*)(ptr + 392 + num6 * 40 + 32 + num2);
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
								num15 = *(int*)(ptr + 392 + num10 * 40 + 24 + num2);
								num30 = num15;
							}
							if (num29 == num30)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + num2);
										continue;
									}
									goto IL_0b13;
								}
								num3 = num28;
								break;
							}
							if ((int)array[6] == num9)
							{
								num3 = num28;
								break;
							}
							array = (object[])array[7];
							continue;
						}
						num22 = num19;
						while (num22 != num13)
						{
							if (num22 != -1)
							{
								num22 = *(int*)(ptr + num22 + num2);
								continue;
							}
							goto IL_0bd2;
						}
						num3 = num28;
						break;
						IL_0b13:
						num10 = *(int*)(ptr + num13 + 32 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + num2);
							object[] array4 = new object[8];
							array4[0] = 0;
							array4[7] = array;
							array4[4] = num28;
							array4[6] = num10;
							array4[1] = 0;
							array = array4;
							num3 = *(int*)(ptr + num10 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + num2);
						continue;
						IL_0bd2:
						num14 = *(int*)(ptr + num13 + 32 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + num2);
							object[] array4 = new object[8];
							array4[0] = 0;
							array4[7] = array;
							array4[4] = num28;
							array4[6] = num14;
							array4[1] = 0;
							array = array4;
							num3 = *(int*)(ptr + num14 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 1040;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void ConcurrentQueueIsPrefix(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		int num = ((P_4 == null) ? 1 : 0) * 2 + 507;
		P_0 = num;
	}

	private static void ConsistencyGuaranteeAccessControlType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		CodeXmlNamespaceForClrTypeNamespaceGetUnicode(P_4);
		P_0 = 319;
	}

	private unsafe static List<Material> getProtectedVTVECTOR(GameObject instance)
	{
		int num = 120;
		int num2 = 120;
		num2 = 120;
		List<Material> result = default;
		int num3 = default;
		List<Material> list = default;
		Shader val = default;
		Renderer[] array = default;
		Renderer[] array2 = default;
		int num4 = default;
		Renderer val2 = default;
		SkinnedMeshRenderer val3 = default;
		Material[] array3 = default;
		object obj = default;
		Material[] array4 = default;
		int num5 = default;
		Material val4 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref list, ref val, ref array, ref array2, ref num4, ref val2, ref val3, ref array3, ref obj, ref array4, ref num5, ref val4, instance);
		}
		num2 = 120;
		return result;
	}

	private unsafe static void UseExistingTryStartNoGCRegion(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[0] ^ 0x12);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[1] ^ 0xD1);
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[3] ^ 0xD3);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[4] ^ 0x88);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[5] ^ 0xB0);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ChangeIdAddMethod.GetFileNameWithoutExtensionGetConstructorToken))[6] ^ 0xEF);
		P_7.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[1] ^ 0xC1);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[2] ^ 0x81);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[3] ^ 0xBB);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[4] ^ 0x3B);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[5] ^ 0xC5);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[6] ^ 0xDC);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[7] ^ 0xCE);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[8] ^ 0xD2);
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 182;
		P_0 = num;
	}

	private static void EvidenceTypeGeneratedPrepareConstrainedRegions(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		Object.Destroy((Object)(object)P_4.Instance);
		P_1 = 1;
		P_2 = 511;
	}

	private static List<Material> guidResourceTableMappingFinalStringMapped(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		List<Material> result = P_3;
		P_1 = 0;
		return result;
	}

	private static void CopyMonthGenitiveNames(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		string text = P_14.MaterialFolder.Replace('\\', '/').ToLowerInvariant();
		P_4 = text;
		string[] array = Il2CppArrayBase<string>.op_Implicit((Il2CppArrayBase<string>)(object)P_13.GetAllAssetNames());
		P_5 = array;
		int num = 0;
		P_6 = num;
		P_0 = 372;
	}

	private static void IsEmptyLdelemU(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		Animation[] array = P_7;
		P_8 = array;
		int num = 0;
		P_5 = num;
		P_0 = 311;
	}

	private unsafe static void TryStartNoGCRegionAuditRuleType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[1] ^ 0xC1);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[2] ^ 0x81);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[3] ^ 0xBB);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[4] ^ 0x3B);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[5] ^ 0xC5);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[6] ^ 0xDC);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[7] ^ 0xCE);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref SafeArrayRankMismatchExceptionPropertyToken.StreamLdcI))[8] ^ 0xD2);
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 182;
		P_0 = num;
	}

	private static void GetUnmanagedTypeFrameworkName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		P_1 = 5;
		P_2 = 426;
	}

	private static string WindowClassfVersionedDelegateBindingFlags(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string text = P_5[P_6];
		P_7 = text;
		int num = (string.IsNullOrWhiteSpace(P_7) ? 1 : 0) * 3 + 61;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void ContextIDNative(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		TryAddCountclsid[P_4] = P_5;
		P_1 = 0;
	}

	private unsafe static void MapTypegetCancel(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Color color = P_4;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[0] ^ 0x34);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[5] ^ 0x84);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[6] ^ 0xA6);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[7] ^ 0x9A);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 114;
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[0] ^ 0xC0);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[1] ^ 0x72);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[2] ^ 6);
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[4] ^ 0xD4);
		((short[])P_3)[5] = 114;
		array[1] = new string((char[]?)value2);
		LazyCancellationSEPLocalTimeMark(P_7, color, array);
		int num = ((P_8 != null) ? 1 : 0) * 1 + 166;
		P_0 = num;
	}

	private unsafe static void PrimaryInteropAssemblyAttributeAllowOnlyFipsAlgorithms(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTypeIdIntSizeCltUn.AccessBaseDirectory))[0] ^ 0x1A);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTypeIdIntSizeCltUn.AccessBaseDirectory))[1] ^ 0x51);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTypeIdIntSizeCltUn.AccessBaseDirectory))[3] ^ 0x32);
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTypeIdIntSizeCltUn.AccessBaseDirectory))[6] ^ 0x47);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ResourceTypeIdIntSizeCltUn.AccessBaseDirectory))[7] ^ 0x32);
		P_8.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[1] ^ 0x1A);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[2] ^ 0xFC);
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[5] ^ 0xAB);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[6] ^ 0xAD);
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 250;
		P_0 = num;
	}

	private static Material XmlStringToSecurityObjectInitializeNewDomain(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_4 != (Object)null)) ? 1 : 0) * 1 + 204;
		P_0 = num;
		Material result = default;
		return result;
	}

	private unsafe static Material AccountDomainAdminsSidTraceLoggingDataType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01da: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		Material val = P_5;
		Texture val2 = P_9;
		string[] array = new string[1];
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[0] ^ 0x66);
		((short[])P_3)[1] = 79;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[2] ^ 0x98);
		((short[])P_3)[3] = 99;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[4] ^ 0xF4);
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[6] ^ 0x33);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[7] ^ 0x90);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[9] ^ 0x6C);
		((short[])P_3)[10] = 77;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritygetParentField.getIsReaderLockHeldIsCurrentActivityActive))[11] ^ 0xB8);
		((short[])P_3)[12] = 112;
		array[0] = new string((char[]?)value);
		IsSuffixopAddition(val, val2, array);
		int num = ((!((Object)(object)P_10 != (Object)null)) ? 1 : 0) * 1 + 213;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static Texture getPercentDecimalSeparatorgetFusionLog(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Texture texture = P_7.GetTexture(P_5);
		P_6 = texture;
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 1 + 338;
		P_0 = num;
		Texture result = default;
		return result;
	}

	private static void CkfiniteGetMilliseconds(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		P_1 = 0;
	}

	private static void ObjectCloneHelperClipboard(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		P_1 = 0;
	}

	private static void getIsSecurityCriticalOSDescription(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -10 + 373;
		P_0 = num2;
	}

	private unsafe static bool IConnectionPointTreatControlCAsInput(Transform thirdPerson)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref GetOtherMethodsLazy.getMemberCountNullableComparer);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 488;
		int num4 = 488;
		num4 = 488;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		bool result = default;
		int num26 = default;
		List<BindReferenceToAssemblygetItems>.Enumerator enumerator = default;
		BindReferenceToAssemblygetItems bindReferenceToAssemblygetItems = default;
		bool flag = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 1070:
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
							num10 = *(int*)(ptr + 168 + num9 * 48 + 40 + num2);
							num11 = *(int*)(ptr + 168 + num9 * 48 + 8 + num2);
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
						int num13 = *(int*)(ptr + 168 + num12 * 48 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[7] == 1)
								{
									int num16 = (int)array[1];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 72 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 312 + num9 * 80 + 72 + num2);
											num7 = *(int*)(ptr + 312 + num9 * 80 + 24 + num2);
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
										num12 = *(int*)(ptr + 312 + num13 * 80 + 8 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[2];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[6];
									if (num19 != 1 && num19 != 2 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[1];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 72 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 312 + num9 * 80 + 72 + num2);
											num11 = *(int*)(ptr + 312 + num9 * 80 + 24 + num2);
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
										num13 = *(int*)(ptr + 312 + num12 * 80 + 8 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[2];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 24 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 24 + num2);
									if (4 != num8)
									{
										goto IL_0723;
									}
									num7 = *(int*)(ptr + num6 + 8 + num2);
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
											num6 = *(int*)(ptr + num6 + num2);
											continue;
										}
									}
									goto IL_0787;
								}
								num14 = *(int*)(ptr + num14 + 80 + num2);
								continue;
							}
							goto IL_064f;
							IL_0723:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 80 + num2);
								continue;
							}
							goto IL_08a5;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[1] + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 24 + num2);
							if (4 != num22)
							{
								goto IL_01fc;
							}
							num14 = *(int*)(ptr + num5 + 8 + num2);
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
									num5 = *(int*)(ptr + num5 + num2);
									continue;
								}
							}
							goto IL_0253;
						}
						goto IL_040f;
						IL_040f:
						array = (object[])array[2];
						ex = (Exception)array4[3];
						num23 = (int)array4[0];
						continue;
						IL_0787:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 72 + num2) + 80 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 64 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[7] = 0;
								array4[2] = array;
								array4[3] = ex;
								array4[0] = num15;
								array4[1] = num18;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 64 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 8 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 64 + num2);
								array4 = new object[8];
								array4[7] = 0;
								array4[2] = array;
								array4[3] = ex;
								array4[0] = num15;
								array4[1] = num9;
								array4[5] = num18;
								array4[6] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 64 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 80 + num2);
						}
						break;
						IL_0253:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 72 + num2) + 80 + num2);
						num15 = (int)array4[0];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 64 + num2);
								ex2 = (Exception)array4[3];
								array = (object[])array[2];
								array5 = new object[8];
								array5[7] = 0;
								array5[2] = array;
								array5[3] = array4[3];
								array5[0] = (int)array4[0];
								array5[1] = num13;
								array5[6] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 64 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 8 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 64 + num2);
								array = (object[])array[2];
								array5 = new object[8];
								array5[7] = 0;
								array5[2] = array;
								array5[3] = array4[3];
								array5[0] = (int)array4[0];
								array5[1] = num19;
								array5[5] = num13;
								array5[6] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 64 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 80 + num2);
						}
						break;
						IL_08a5:
						num24 = *(int*)(ptr + num6 + 32 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[7] = 0;
						array4[2] = array;
						array4[3] = ex;
						array4[0] = num15;
						array4[1] = num6;
						array4[6] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 32 + num2);
						break;
						IL_064f:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 8 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 80 + num2);
						}
						num18 = *(int*)(ptr + num12 + 64 + num2);
						array4 = new object[8];
						array4[7] = 0;
						array4[2] = array;
						array4[3] = ex;
						array4[0] = num15;
						array4[1] = -1;
						array4[5] = -1;
						array4[6] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 64 + num2);
						break;
						IL_01fc:
						if (1 != num22)
						{
							goto IL_040f;
						}
						num6 = *(int*)(ptr + num5 + 32 + num2);
						ex2 = (Exception)array4[3];
						array = (object[])array[2];
						array5 = new object[8];
						array5[7] = 0;
						array5[2] = array;
						array5[3] = array4[3];
						array5[0] = (int)array4[0];
						array5[1] = num5;
						array5[6] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 32 + num2);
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
						num4 = 488;
						return result;
					case 3:
						num4 = 488;
						if ((int)array[7] != 1)
						{
							num10 = (int)array[5];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 72 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[1] + 72 + num2) + 80 + num2);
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
									num19 = *(int*)(ptr + num10 + 64 + num2);
									ex2 = ex3;
									array = (object[])array[2];
									object[] array4 = new object[8];
									array4[7] = 0;
									array4[2] = array;
									array4[3] = ex3;
									array4[1] = num10;
									array4[6] = 1;
									array = array4;
									num3 = *(int*)(ptr + num10 + 64 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 8 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 64 + num2);
									array[1] = num9;
									array[6] = 2;
									num3 = *(int*)(ptr + num9 + 64 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 80 + num2);
							}
							continue;
						}
						num14 = (int)array[4];
						array = (object[])array[2];
						num27 = num14;
						break;
					case 4:
						num4 = 488;
						num9 = num26;
						num27 = num9;
						break;
					default:
						result = ((delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref enumerator, ref bindReferenceToAssemblygetItems, ref flag, thirdPerson);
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
						num7 = *(int*)(ptr + 168 + num6 * 48 + 40 + num2);
						num8 = *(int*)(ptr + 168 + num6 * 48 + 8 + num2);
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
					num19 = *(int*)(ptr + 168 + num15 * 48 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 168 + num5 * 48 + 40 + num2);
						num22 = *(int*)(ptr + 168 + num5 * 48 + 8 + num2);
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
					num9 = *(int*)(ptr + 168 + num15 * 48 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 312 + num6 * 80 + 72 + num2);
						num8 = *(int*)(ptr + 312 + num6 * 80 + 24 + num2);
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
					num10 = *(int*)(ptr + 312 + num15 * 80 + 8 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[7] != 1)
						{
							int num28 = (int)array[1];
							int num29;
							if (num13 == -1)
							{
								num29 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 72 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 312 + num6 * 80 + 72 + num2);
									num14 = *(int*)(ptr + 312 + num6 * 80 + 24 + num2);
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
								num15 = *(int*)(ptr + 312 + num10 * 80 + 8 + num2);
								num29 = num15;
							}
							if (num28 == num29)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 80 + num2);
										continue;
									}
									goto IL_0b52;
								}
								num3 = num27;
								break;
							}
							if ((int)array[1] == num9)
							{
								num3 = num27;
								break;
							}
							array = (object[])array[2];
							continue;
						}
						num22 = num19;
						while (num22 != num13)
						{
							if (num22 != -1)
							{
								num22 = *(int*)(ptr + num22 + 80 + num2);
								continue;
							}
							goto IL_0c1c;
						}
						num3 = num27;
						break;
						IL_0b52:
						num10 = *(int*)(ptr + num13 + 8 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 64 + num2);
							object[] array4 = new object[8];
							array4[7] = 1;
							array4[2] = array;
							array4[4] = num27;
							array4[1] = num10;
							array4[6] = 2;
							array = array4;
							num3 = *(int*)(ptr + num10 + 64 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 80 + num2);
						continue;
						IL_0c1c:
						num14 = *(int*)(ptr + num13 + 8 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 64 + num2);
							object[] array4 = new object[8];
							array4[7] = 1;
							array4[2] = array;
							array4[4] = num27;
							array4[1] = num14;
							array4[6] = 2;
							array = array4;
							num3 = *(int*)(ptr + num14 + 64 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 80 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 1070;
					continue;
				}
				throw ex4;
			}
		}
	}

	private unsafe static STOREASSEMBLYFILEGF setUserQuotaClientSponsor(int modelId)
	{
		int num = 22;
		int num2 = 22;
		num2 = 22;
		STOREASSEMBLYFILEGF result = default;
		int num3 = default;
		STOREASSEMBLYFILEGF[] array = default;
		int num4 = default;
		STOREASSEMBLYFILEGF sTOREASSEMBLYFILEGF = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref sTOREASSEMBLYFILEGF, modelId);
		}
		num2 = 22;
		return result;
	}

	private static void EventSourceIndexHasClaim(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		int num = LargestWindowHeightGetInvalidFileNameChars.Count - 1;
		P_4 = num;
		P_0 = 320;
	}

	private static void AddSurrogateComEventsHelper(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		P_1 = 0;
	}

	private static void MonthNamesIsRightToLeft(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Vector2 one = Vector2.one;
		P_3 = one;
		Vector2 zero = Vector2.zero;
		P_4 = zero;
		bool flag = false;
		P_5 = flag;
		P_6 = P_12;
		int num = 0;
		P_7 = num;
		P_0 = 479;
	}

	private unsafe static void ReflectionOnlyGetTypeGetMethodInfoForComSlot(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[0] ^ 0xB4);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[1] ^ 0xAD);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[2] ^ 0xCC);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[4] ^ 0x4F);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[5] ^ 0xE4);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[6] ^ 0xDF);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[7] ^ 0xF0);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[8] ^ 0x36);
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 184;
		P_0 = num;
	}

	private static Shader mvalueReadWrite(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		Material current = P_8.Current;
		P_9 = current;
		int num = ((!GACStrongNameKeyGenEx(P_9)) ? 1 : 0) * 1 + 261;
		P_0 = num;
		Shader result = default;
		return result;
	}

	private static void AllowParenthesisRunningContinuation(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		P_1 = 0;
	}

	private static Material ZeroWait(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		int num = ((!TryAddCountclsid.TryGetValue(P_3, out P_4)) ? 1 : 0) * 2 + 203;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static List<Material> INVOCATIONFLAGSSPECIALFIELDgetRenewOnCallTime(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		List<Material> result = P_3;
		P_1 = 0;
		return result;
	}

	private static void GREGORIANARABICCODEBASELASTMOD(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		List<getEncodedEnumTypeWaitCallback> list = UtfJsonEndEntity(P_18);
		P_6 = list;
		P_0 = 105;
	}

	private static void AnalyticDay(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		int num = ((!((Object)(object)P_7 == (Object)null)) ? 1 : 0) * 1 + 160;
		P_0 = num;
	}

	private unsafe static void ManifestHashSimpleXmlFormat(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 101;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetFilterAsTupledGetAllCustData.CursorVisibleObjectAceTypePresent))[1] ^ 0xC3);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetFilterAsTupledGetAllCustData.CursorVisibleObjectAceTypePresent))[2] ^ 0x9B);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetFilterAsTupledGetAllCustData.CursorVisibleObjectAceTypePresent))[3] ^ 0x48);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 110;
		((short[])P_3)[6] = 101;
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 1 + 171;
		P_0 = num;
	}

	private unsafe static Material CommandStar(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		object obj;
		object value = (obj = new char[16]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[1] ^ 0x70);
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = 117;
		((short[])P_3)[4] = 103;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[5] ^ 0x5E);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[6] ^ 0x26);
		((short[])P_3)[7] = 101;
		((short[])P_3)[8] = 115;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[10] ^ 0x6D);
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[12] ^ 0x65);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref StatusLevelReadWrite.IDLFLAGFINGetDeclaredNestedType))[13] ^ 0x79);
		((short[])P_3)[14] = 111;
		((short[])P_3)[15] = 114;
		int num = ((!P_12.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 216;
		P_0 = num;
		Material result = default;
		return result;
	}

	private unsafe static Material LdargSJapaneseEraToken(Material source, Renderer renderer, int slot, Shader fallbackShader)
	{
		int num = 153;
		int num2 = 153;
		num2 = 153;
		Material result = default;
		int num3 = default;
		object obj = default;
		Material val = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref val, ref defaultInterpolatedStringHandler, ref defaultInterpolatedStringHandler2, source, fallbackShader, renderer, slot);
		}
		num2 = 153;
		return result;
	}

	private unsafe static void SequencesetEnvoyInfo(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		bool flag = true;
		P_5 = flag;
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[2] ^ 0x20);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[3] ^ 0x82);
		((short[])P_3)[4] = 108;
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 229;
		P_0 = num;
	}

	private static List<getEncodedEnumTypeWaitCallback> getSupportsDaylightSavingTimeDictionaryKeyEnumerator(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Renderer val = P_5[P_6];
		P_7 = val;
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 4 + 409;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static void ListBuilderShortInlineR(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		int num = (P_4.MoveNext() ? 1 : 0) * -4 + 424;
		P_0 = num;
	}

	private unsafe static Material WindowClassfVersionedGetSatelliteAssembly(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Expected Obj, but got Unknown
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_2563: Unknown result type (might be due to invalid IL or missing references)
		//IL_256c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2575: Unknown result type (might be due to invalid IL or missing references)
		//IL_27af: Expected Obj, but got Unknown
		//IL_27b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a11: Expected Obj, but got Unknown
		//IL_2a11: Expected Obj, but got Unknown
		//IL_2a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_3087: Expected Obj, but got Unknown
		//IL_308b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3096: Expected Obj, but got Unknown
		Color white = Color.white;
		string[] array = new string[4];
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IListWindowsImpersonationContext.CodeGroupStackFrameCodeGroupStack))[0] ^ 0xF6);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref IListWindowsImpersonationContext.CodeGroupStackFrameCodeGroupStack))[4] ^ 0x49);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref IListWindowsImpersonationContext.CodeGroupStackFrameCodeGroupStack))[5] ^ 0x82);
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 114;
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyCompanyAttributeKeyAlgorithm.ELEMDESCgetIsExplicitLayout))[2] ^ 0xFE);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyCompanyAttributeKeyAlgorithm.ELEMDESCgetIsExplicitLayout))[3] ^ 0x14);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyCompanyAttributeKeyAlgorithm.ELEMDESCgetIsExplicitLayout))[4] ^ 0x32);
		((short[])P_3)[5] = 114;
		array[1] = new string((char[]?)value2);
		object value3 = (obj = new char[16]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[0] ^ 0xF2);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[2] ^ 0x6F);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[3] ^ 0xC4);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[4] ^ 0x3C);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[5] ^ 0x5B);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[6] ^ 0x99);
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[8] ^ 0x3B);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[9] ^ 0x5D);
		((short[])P_3)[10] = 70;
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[12] ^ 0xC3);
		((short[])P_3)[13] = 116;
		((short[])P_3)[14] = 111;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref GetCorrespondingKindReadBoolean.setAsDateBuiltinSystemOperatorsSid))[15] ^ 0x14);
		array[2] = new string((char[]?)value3);
		object value4 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref NegativeInfinityUtils.setAsErrorgetPermitOnlySetInstance))[0] ^ 0x7B);
		((short[])P_3)[1] = 76;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref NegativeInfinityUtils.setAsErrorgetPermitOnlySetInstance))[2] ^ 0x7B);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref NegativeInfinityUtils.setAsErrorgetPermitOnlySetInstance))[3] ^ 0x3D);
		((short[])P_3)[4] = 67;
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref NegativeInfinityUtils.setAsErrorgetPermitOnlySetInstance))[6] ^ 0x6E);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref NegativeInfinityUtils.setAsErrorgetPermitOnlySetInstance))[7] ^ 0x68);
		((short[])P_3)[8] = 114;
		array[3] = new string((char[]?)value4);
		Color val = SynchronizedServerContextSinkDuplicateEvidenceAction(P_12, white, array);
		P_4 = val;
		Material val2 = new Material(P_13);
		object obj2 = ((P_12 != null) ? ((Object)P_12).name : null);
		if (obj2 == null)
		{
			string name = ((Object)P_14).name;
			object value5 = (obj = new char[1]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getFrameworkDisplayNamegetOffsetToStringData.CompletedSynchronouslyFOleAutomation))[0] ^ 0x5F);
			obj2 = name + new string((char[]?)value5) + P_15;
		}
		object value6 = (obj = new char[15]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 105;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref setPublicKeysetOwner.RaiseContractFailedEventIArraySortHelper))[4] ^ 0xC6);
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = 115;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref setPublicKeysetOwner.RaiseContractFailedEventIArraySortHelper))[7] ^ 0x9B);
		((short[])P_3)[8] = 97;
		((short[])P_3)[9] = 108;
		((short[])P_3)[10] = 108;
		((short[])P_3)[11] = 98;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref setPublicKeysetOwner.RaiseContractFailedEventIArraySortHelper))[12] ^ 0x1F);
		((short[])P_3)[13] = 99;
		((short[])P_3)[14] = 107;
		((Object)val2).name = (string?)obj2 + new string((char[]?)value6);
		((Object)val2).hideFlags = (HideFlags)61;
		Material val3 = val2;
		P_5 = val3;
		string[] array2 = new string[6];
		object value7 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetConstructorsSerTrace.setDetailFormD))[2] ^ 0xDC);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetConstructorsSerTrace.setDetailFormD))[3] ^ 0xC7);
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = 77;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetConstructorsSerTrace.setDetailFormD))[6] ^ 0xDF);
		((short[])P_3)[7] = 112;
		array2[0] = new string((char[]?)value7);
		object value8 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 77;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetSwitchShutdown.SerializableCMSSECTIONIDWINDOWCLASSSECTION))[4] ^ 0x93);
		((short[])P_3)[5] = 84;
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetSwitchShutdown.SerializableCMSSECTIONIDWINDOWCLASSSECTION))[7] ^ 0xC3);
		array2[1] = new string((char[]?)value8);
		object value9 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[0] ^ 0xAB);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[2] ^ 0xEA);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[4] ^ 0xBD);
		((short[])P_3)[5] = 67;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[6] ^ 0x41);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[7] ^ 0x82);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 114;
		((short[])P_3)[10] = 84;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[11] ^ 0xD5);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref opGreaterThanOrEqualsetNumberDecimalSeparator.getAccessRemoveEtwSession))[12] ^ 0x42);
		((short[])P_3)[13] = 116;
		((short[])P_3)[14] = 117;
		((short[])P_3)[15] = 114;
		((short[])P_3)[16] = 101;
		array2[2] = new string((char[]?)value9);
		object value10 = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GenerateProgIdForTypeIEnumIDENTITYATTRIBUTE.ITracingStatusChangedEventArgsProjection))[0] ^ 0xF4);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GenerateProgIdForTypeIEnumIDENTITYATTRIBUTE.ITracingStatusChangedEventArgsProjection))[3] ^ 0x1E);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GenerateProgIdForTypeIEnumIDENTITYATTRIBUTE.ITracingStatusChangedEventArgsProjection))[4] ^ 0x81);
		((short[])P_3)[5] = 67;
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GenerateProgIdForTypeIEnumIDENTITYATTRIBUTE.ITracingStatusChangedEventArgsProjection))[8] ^ 0x4A);
		((short[])P_3)[9] = 114;
		((short[])P_3)[10] = 77;
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref GenerateProgIdForTypeIEnumIDENTITYATTRIBUTE.ITracingStatusChangedEventArgsProjection))[12] ^ 0xBC);
		array2[3] = new string((char[]?)value10);
		object value11 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ClassInterfaceAttributeClientSponsor.TryGetValueUmAlQuraEra))[1] ^ 0x1A);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ClassInterfaceAttributeClientSponsor.TryGetValueUmAlQuraEra))[2] ^ 0xB1);
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 110;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ClassInterfaceAttributeClientSponsor.TryGetValueUmAlQuraEra))[5] ^ 0x5B);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ClassInterfaceAttributeClientSponsor.TryGetValueUmAlQuraEra))[6] ^ 0x2B);
		((short[])P_3)[7] = 120;
		((short[])P_3)[8] = 116;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref ClassInterfaceAttributeClientSponsor.TryGetValueUmAlQuraEra))[9] ^ 0x9C);
		((short[])P_3)[10] = 114;
		((short[])P_3)[11] = 101;
		array2[4] = new string((char[]?)value11);
		object value12 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref setConfigurationFilegetIsNumericScalar.ObjectUrlAllocCoTaskMem))[0] ^ 0xF6);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref setConfigurationFilegetIsNumericScalar.ObjectUrlAllocCoTaskMem))[1] ^ 0x64);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setConfigurationFilegetIsNumericScalar.ObjectUrlAllocCoTaskMem))[2] ^ 0x11);
		((short[])P_3)[3] = 120;
		((short[])P_3)[4] = 116;
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref setConfigurationFilegetIsNumericScalar.ObjectUrlAllocCoTaskMem))[6] ^ 0x21);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref setConfigurationFilegetIsNumericScalar.ObjectUrlAllocCoTaskMem))[7] ^ 0x76);
		array2[5] = new string((char[]?)value12);
		Texture val4 = InformationalWorkItem(P_12, array2);
		P_6 = val4;
		string[] array3 = new string[3];
		object value13 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MacroPlatformNotSupportedException.EvidenceTypeGeneratedsetFeature))[0] ^ 0x63);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MacroPlatformNotSupportedException.EvidenceTypeGeneratedsetFeature))[1] ^ 7);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 109;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref MacroPlatformNotSupportedException.EvidenceTypeGeneratedsetFeature))[4] ^ 8);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MacroPlatformNotSupportedException.EvidenceTypeGeneratedsetFeature))[5] ^ 0x45);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = 112;
		array3[0] = new string((char[]?)value13);
		object value14 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[0] ^ 0xDC);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[1] ^ 0x68);
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[3] ^ 0x18);
		((short[])P_3)[4] = 109;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[5] ^ 7);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[6] ^ 0xD2);
		((short[])P_3)[7] = 77;
		((short[])P_3)[8] = 97;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref UnhandledExceptionEventArgsSYSKIND.FileLoadFromProvideAppDomainEvidence))[9] ^ 7);
		array3[1] = new string((char[]?)value14);
		object value15 = (obj = new char[14]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 78;
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 109;
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = 108;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getIsBrowserDisplayDictionaryValueEnumerator.NamedPermissionSetIsTypeVisibleFromCom))[7] ^ 0xCE);
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getIsBrowserDisplayDictionaryValueEnumerator.NamedPermissionSetIsTypeVisibleFromCom))[9] ^ 0x1F);
		((short[])P_3)[10] = 116;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getIsBrowserDisplayDictionaryValueEnumerator.NamedPermissionSetIsTypeVisibleFromCom))[11] ^ 0x6C);
		((short[])P_3)[12] = 114;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref getIsBrowserDisplayDictionaryValueEnumerator.NamedPermissionSetIsTypeVisibleFromCom))[13] ^ 0xFB);
		array3[2] = new string((char[]?)value15);
		Texture val5 = InformationalWorkItem(P_12, array3);
		P_7 = val5;
		string[] array4 = new string[3];
		object value16 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref InterfaceMethodsFinish.LoadAssemblyFromStringMuiResourceTypeIdIntIntegerIdsSize))[1] ^ 0xC9);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref InterfaceMethodsFinish.LoadAssemblyFromStringMuiResourceTypeIdIntIntegerIdsSize))[3] ^ 0x93);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref InterfaceMethodsFinish.LoadAssemblyFromStringMuiResourceTypeIdIntIntegerIdsSize))[4] ^ 0x5C);
		((short[])P_3)[5] = 77;
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref InterfaceMethodsFinish.LoadAssemblyFromStringMuiResourceTypeIdIntIntegerIdsSize))[7] ^ 0x6F);
		array4[0] = new string((char[]?)value16);
		object value17 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 77;
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[3] ^ 0x86);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[4] ^ 0x38);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[5] ^ 0x25);
		((short[])P_3)[6] = 108;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[7] ^ 0x5E);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[8] ^ 0xF7);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[9] ^ 0x1C);
		((short[])P_3)[10] = 108;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[11] ^ 0xCD);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[12] ^ 0x84);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[13] ^ 0x60);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[14] ^ 0xAD);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[15] ^ 7);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref INVOCATIONFLAGSNOINVOKEGetFileNames.GetSerialNumberStringGuarantees))[16] ^ 0x61);
		array4[1] = new string((char[]?)value17);
		object value18 = (obj = new char[21]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[1] ^ 0xB4);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[2] ^ 0xFB);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[3] ^ 0x7B);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[4] ^ 0x20);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[5] ^ 0x3B);
		((short[])P_3)[6] = 108;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[7] ^ 0xD);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[9] ^ 0x38);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[10] ^ 0x12);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[11] ^ 0x5E);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[12] ^ 0x88);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[13] ^ 0x2C);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[14] ^ 0xAE);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[16] ^ 0xA4);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref EVENTFILTERDESCRIPTORThreeLetterISORegionName.DeltaGetCurrentThreadId))[17] ^ 0x1F);
		((short[])P_3)[18] = 77;
		((short[])P_3)[19] = 97;
		((short[])P_3)[20] = 112;
		array4[2] = new string((char[]?)value18);
		Texture val6 = InformationalWorkItem(P_12, array4);
		P_8 = val6;
		string[] array5 = new string[2];
		object value19 = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 79;
		((short[])P_3)[2] = 99;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref IChannelFullyQualifiedName.SetPropertyGetPublicKeyToken))[3] ^ 0x66);
		((short[])P_3)[4] = 108;
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref IChannelFullyQualifiedName.SetPropertyGetPublicKeyToken))[6] ^ 0xB9);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IChannelFullyQualifiedName.SetPropertyGetPublicKeyToken))[7] ^ 0x19);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 110;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref IChannelFullyQualifiedName.SetPropertyGetPublicKeyToken))[10] ^ 0xFB);
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = 112;
		array5[0] = new string((char[]?)value19);
		object value20 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 79;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[2] ^ 0x8E);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[3] ^ 0xC4);
		((short[])P_3)[4] = 108;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[5] ^ 0xF0);
		((short[])P_3)[6] = 115;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[7] ^ 0xA0);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[8] ^ 0xC);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[9] ^ 0xAC);
		((short[])P_3)[10] = 84;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref IsSupportedCompare.SurrogateSystemAclAutoInherited))[11] ^ 0x4B);
		((short[])P_3)[12] = 120;
		((short[])P_3)[13] = 116;
		((short[])P_3)[14] = 117;
		((short[])P_3)[15] = 114;
		((short[])P_3)[16] = 101;
		array5[1] = new string((char[]?)value20);
		Texture val7 = InformationalWorkItem(P_12, array5);
		P_9 = val7;
		string[] array6 = new string[3];
		object value21 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[0] ^ 0xA2);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[1] ^ 0x4B);
		((short[])P_3)[2] = 109;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[4] ^ 0xFF);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[6] ^ 0x58);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[7] ^ 0x37);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[8] ^ 0x9A);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[9] ^ 0x86);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref StringBuilderAnsiMustFlush.getKeyPasswordTripleDES))[10] ^ 0xDC);
		((short[])P_3)[11] = 112;
		array6[0] = new string((char[]?)value21);
		object value22 = (obj = new char[16]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[1] ^ 0xD8);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[2] ^ 0xB4);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[3] ^ 0x58);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[4] ^ 0xFF);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[6] ^ 0xB6);
		((short[])P_3)[7] = 118;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[8] ^ 0xDA);
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = 101;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[11] ^ 0xDE);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref IsBrowserSaveHandle.TryUpdateGetLastWriteTime))[12] ^ 0x60);
		((short[])P_3)[13] = 117;
		((short[])P_3)[14] = 114;
		((short[])P_3)[15] = 101;
		array6[1] = new string((char[]?)value22);
		object value23 = (obj = new char[16]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 69;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[2] ^ 0xFE);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[3] ^ 0x82);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[4] ^ 6);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[6] ^ 0x2C);
		((short[])P_3)[7] = 111;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[8] ^ 0xD1);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[9] ^ 0x18);
		((short[])P_3)[10] = 101;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[11] ^ 0x6D);
		((short[])P_3)[12] = 116;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[13] ^ 0x7C);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUrlAppDomainUnloadedException.FieldHandleActivityInfo))[14] ^ 0xC2);
		((short[])P_3)[15] = 101;
		array6[2] = new string((char[]?)value23);
		Texture val8 = InformationalWorkItem(P_12, array6);
		P_10 = val8;
		Material val9 = P_5;
		Color color = P_4;
		string[] array7 = new string[2];
		object value24 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PercentGroupSizesgetAvailableFreeSpace.bodyWithStateTKINDINTERFACE))[1] ^ 0xF8);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref PercentGroupSizesgetAvailableFreeSpace.bodyWithStateTKINDINTERFACE))[2] ^ 0xFE);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref PercentGroupSizesgetAvailableFreeSpace.bodyWithStateTKINDINTERFACE))[5] ^ 0xBE);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref PercentGroupSizesgetAvailableFreeSpace.bodyWithStateTKINDINTERFACE))[6] ^ 0x4C);
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 114;
		array7[0] = new string((char[]?)value24);
		object value25 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref InvariantCultureIgnoreCaseGetPrimary.GetHRForLastWinErrorFUNCKIND))[0] ^ 0xC0);
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref InvariantCultureIgnoreCaseGetPrimary.GetHRForLastWinErrorFUNCKIND))[2] ^ 0x8E);
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = 111;
		((short[])P_3)[5] = 114;
		array7[1] = new string((char[]?)value25);
		LazyCancellationSEPLocalTimeMark(val9, color, array7);
		Material val10 = P_5;
		Texture val11 = P_6;
		string[] array8 = new string[2];
		object value26 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[1] ^ 0x4A);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[3] ^ 0x38);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[4] ^ 0x8F);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[5] ^ 0xEC);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[6] ^ 0xD4);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref MakeGenericMethodIsNullOrEmpty.GetHandleExplicit))[7] ^ 0xC6);
		array8[0] = new string((char[]?)value26);
		object value27 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 77;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref setEnvoyInfoPublisherIdentityPermission.AnsiGetCustomAttributeProps))[4] ^ 0x7B);
		((short[])P_3)[5] = 84;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref setEnvoyInfoPublisherIdentityPermission.AnsiGetCustomAttributeProps))[6] ^ 0x5D);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref setEnvoyInfoPublisherIdentityPermission.AnsiGetCustomAttributeProps))[7] ^ 0x83);
		array8[1] = new string((char[]?)value27);
		IsSuffixopAddition(val10, val11, array8);
		Material val12 = P_5;
		string[] array9 = new string[4];
		object value28 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFDEFAULTBINDHasShutdownStarted.getVisualizerObjectSourceTypeNameTYPEFLAGFPROXY))[1] ^ 7);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFDEFAULTBINDHasShutdownStarted.getVisualizerObjectSourceTypeNameTYPEFLAGFPROXY))[2] ^ 0x96);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFDEFAULTBINDHasShutdownStarted.getVisualizerObjectSourceTypeNameTYPEFLAGFPROXY))[4] ^ 0xCF);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFDEFAULTBINDHasShutdownStarted.getVisualizerObjectSourceTypeNameTYPEFLAGFPROXY))[5] ^ 0x40);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFDEFAULTBINDHasShutdownStarted.getVisualizerObjectSourceTypeNameTYPEFLAGFPROXY))[6] ^ 0x40);
		((short[])P_3)[7] = 112;
		array9[0] = new string((char[]?)value28);
		object value29 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[0] ^ 0xEE);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[1] ^ 0xFB);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[2] ^ 0x6C);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[3] ^ 0x53);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[4] ^ 0x1E);
		((short[])P_3)[5] = 84;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[6] ^ 0xDF);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ControllerCommandHashtableDebugView.TYPEFLAGFHIDDENFileEntryFieldId))[7] ^ 0x41);
		array9[1] = new string((char[]?)value29);
		object value30 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[1] ^ 0xA8);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[2] ^ 0x6B);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[5] ^ 0xA4);
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[7] ^ 0xC6);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[8] ^ 0xD2);
		((short[])P_3)[9] = 114;
		((short[])P_3)[10] = 84;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[11] ^ 0x1F);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[12] ^ 5);
		((short[])P_3)[13] = 116;
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[14] ^ 0x10);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref ClassNamesetTargetTypeName.GetReplyMessageCallConvWinapi))[15] ^ 0xEE);
		((short[])P_3)[16] = 101;
		array9[2] = new string((char[]?)value30);
		object value31 = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[0] ^ 0xA1);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[1] ^ 0x70);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[2] ^ 0x89);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[3] ^ 0xCB);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[4] ^ 0x80);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[5] ^ 0xFB);
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[8] ^ 0x8F);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[9] ^ 0x91);
		((short[])P_3)[10] = 77;
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref MethodReturnSleep.SyncArrayListUnhandledException))[12] ^ 0xC);
		array9[3] = new string((char[]?)value31);
		EraInfoXmlAttribute(P_12, val12, array9);
		int num = ((!((Object)(object)P_7 != (Object)null)) ? 1 : 0) * 1 + 207;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void MetadataSectionDependentOSDataAwaitOnCompleted(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ActorModelBoneMapper actorModelBoneMapper = new ActorModelBoneMapper(P_18, P_7.transform);
		P_11 = actorModelBoneMapper;
		P_11.SetModelOffset(CBCSponsorInfo.PositionOffset, CBCSponsorInfo.RotationOffset);
		float num = P_11.CalculateRecommendedScale();
		P_12 = num;
		int num2 = (float.IsNaN(P_12) ? 1 : 0) * 2 + 113;
		P_0 = num2;
	}

	private unsafe static bool NumberGroupSizesIContextAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_14 = P_3;
		P_15 = new DefaultInterpolatedStringHandler(26, 2);
		object obj;
		object value = (obj = new char[23]);
		P_6 = obj;
		((short[])P_6)[0] = 70;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[1] ^ 0x62);
		((short[])P_6)[2] = 105;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[3] ^ 0x8C);
		((short[])P_6)[4] = 101;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[5] ^ 0x66);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[6] ^ 0xF0);
		((short[])P_6)[7] = 116;
		((short[])P_6)[8] = 111;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[9] ^ 0x56);
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[10] ^ 0xDB);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[11] ^ 0xAC);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[12] ^ 0x9F);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[13] ^ 0x8F);
		((short[])P_6)[14] = 32;
		((short[])P_6)[15] = 112;
		((short[])P_6)[16] = 114;
		((short[])P_6)[17] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[17] ^ 0x12);
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[18] ^ 0x95);
		((short[])P_6)[19] = 97;
		((short[])P_6)[20] = 98;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[21] ^ 0xCE);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref ExecutionContextSwitchergetAccess.HasLookedForOverrideTrailingNewLine))[22] ^ 0xE5);
		P_15.AppendLiteral(new string((char[]?)value));
		P_15.AppendFormatted(P_12);
		object value2 = (obj = new char[3]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 58;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref MonthDayPatternBinderState.EnsuresOnThrowToOADate))[2] ^ 0xC3);
		P_15.AppendLiteral(new string((char[]?)value2));
		P_15.AppendFormatted(P_14);
		getOEMCodePageOnFinalRelease(P_15.ToStringAndClear());
		bool flag = false;
		P_7 = flag;
		P_1 = 4;
		P_2 = 55;
		bool result = default;
		return result;
	}

	unsafe static CustomActorModel()
	{
		GlobalSwitchWriteAsyncInternald();
		int num = 554;
		int num2 = 554;
		num2 = 554;
		int num3 = default;
		object obj = default;
		object obj2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref object, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref obj2);
		}
		num2 = 554;
	}

	private static void UpdateTimeOutgetEventHandle(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 1 + 454;
		P_0 = num;
	}

	private static Transform WriteAsyncgetInheritedObjectType(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Transform child = P_5.GetChild(P_3);
		P_4 = child;
		int num = ((!((Object)(object)P_4 != (Object)null)) ? 1 : 0) * 2 + 528;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private unsafe static void CMSSECTIONIDEVENTTAGSECTIONInvalidOperationCannotRemoveFromStackOrQueue(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationEvidenceCheckedForAsync.GetEnumUnderlyingTypeContextLevelActivator))[0] ^ 0x76);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationEvidenceCheckedForAsync.GetEnumUnderlyingTypeContextLevelActivator))[4] ^ 0xF9);
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationEvidenceCheckedForAsync.GetEnumUnderlyingTypeContextLevelActivator))[6] ^ 0xFB);
		P_7.SetFloat(new string((char[]?)value), 1f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[1] ^ 0xD5);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[2] ^ 0xE4);
		((short[])P_3)[3] = 99;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[4] ^ 0xCF);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[5] ^ 0x74);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 191;
		P_0 = num;
	}

	private static Material getViewgetIsInitOnly(ref int P_0, ref int P_1, ref int P_2, Material P_3)
	{
		P_1 = 0;
		return null;
	}

	private static void opDivisiongetDefaultAlias(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = 0;
		P_8 = num;
		P_0 = 436;
	}

	private static bool setCultureNameSequentialLayout(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
	{
		bool result = P_3.Mapper != null;
		P_1 = 0;
		return result;
	}

	private static void valIRemotingFormatter(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Animator val = P_4[P_5];
		P_6 = val;
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 1 + 302;
		P_0 = num;
	}

	private unsafe static void WriteArrayCurrentThreadRequiresSecurityContextCapture(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		P_8 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_9 = new DefaultInterpolatedStringHandler(39, 1);
		object obj;
		object value = (obj = new char[39]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 67;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[2] ^ 0x9D);
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[4] ^ 4);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[5] ^ 0x4A);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[6] ^ 0xF5);
		((short[])P_4)[7] = 65;
		((short[])P_4)[8] = 99;
		((short[])P_4)[9] = 116;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[10] ^ 0xCD);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[11] ^ 0x8B);
		((short[])P_4)[12] = 77;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[13] ^ 0xA5);
		((short[])P_4)[14] = 100;
		((short[])P_4)[15] = 101;
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[16] ^ 0xDE);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[17] ^ 0x42);
		((short[])P_4)[18] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[18] ^ 0x55);
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[19] ^ 0xF2);
		((short[])P_4)[20] = 110;
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[21] ^ 0x50);
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[22] ^ 0x97);
		((short[])P_4)[23] = 97;
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[24] ^ 6);
		((short[])P_4)[25] = 116;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[26] ^ 0x23);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[27] ^ 0x2F);
		((short[])P_4)[28] = 116;
		((short[])P_4)[29] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[29] ^ 0xE5);
		((short[])P_4)[30] = 32;
		((short[])P_4)[31] = 102;
		((short[])P_4)[32] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[32] ^ 0xAF);
		((short[])P_4)[33] = 105;
		((short[])P_4)[34] = 108;
		((short[])P_4)[35] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[35] ^ 0x24);
		((short[])P_4)[36] = (short)(((byte*)Unsafe.AsPointer(ref IAppIdAuthoritysetViewAccessControl.getHashSizeOperandType))[36] ^ 0x6F);
		((short[])P_4)[37] = 58;
		((short[])P_4)[38] = 32;
		P_9.AppendLiteral(new string((char[]?)value));
		P_9.AppendFormatted(P_8);
		logger.Error(P_9.ToStringAndClear());
		P_1 = 4;
		P_2 = 119;
	}

	private unsafe static bool HourPInvokeMap(Animator animator)
	{
		int num = 90;
		int num2 = 90;
		num2 = 90;
		bool result = default;
		int num3 = default;
		Transform val = default;
		object obj = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref val, ref obj, animator);
		}
		num2 = 90;
		return result;
	}

	private static Transform CLAIMSECURITYATTRIBUTEOCTETSTRINGVALUEgetHasCurrent(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_8)) ? 1 : 0) * 1 + 535;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static void AbsentOriginSchemeVARDISPATCH(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_6)) ? 1 : 0) * 1 + 377;
		P_0 = num;
	}

	private unsafe static void NativeOffsetConsistencyGuarantee(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PrivateBinPathProbeValueEventSourceIndex.DoubleQuoteEnvironmentPermissionAttribute))[1] ^ 0x3B);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = 108;
		P_8.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[0] ^ 7);
		((short[])P_3)[1] = 65;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[2] ^ 0x73);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[3] ^ 0xC1);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[4] ^ 0xD);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[6] ^ 0x9C);
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = 105;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetNextChargetKeyPassword.IsActivationAllowedFailTerminate))[9] ^ 0x36);
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 231;
		P_0 = num;
	}

	private static STOREASSEMBLYFILEGF InvalidOleVariantTypeExceptionIsGenericPar(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		STOREASSEMBLYFILEGF[] assemblyDirectoryPropertyToken = AssemblyDirectoryPropertyToken;
		P_3 = assemblyDirectoryPropertyToken;
		int num = 0;
		P_4 = num;
		P_0 = 26;
		STOREASSEMBLYFILEGF result = default;
		return result;
	}

	private unsafe static void RemotingProfilerEventgetHasShutdownStarted(int modelId)
	{
		int num = 19;
		int num2 = 19;
		num2 = 19;
		int num3 = default;
		STOREASSEMBLYFILEGF sTOREASSEMBLYFILEGF = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, int, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref sTOREASSEMBLYFILEGF, ref defaultInterpolatedStringHandler, ref obj, ref defaultInterpolatedStringHandler2, modelId);
		}
		num2 = 19;
	}

	private static void PathTooLongExceptionOffsetToStringData(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		P_1 = 0;
	}

	private static void EndChildrenCallbackBinaryAssembly(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		int num = ((!(P_12 <= 0f)) ? 1 : 0) * 1 + 115;
		P_0 = num;
	}

	private static void LargestWindowHeightGetCultures(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Vector3 size = P_3.size;
		P_4 = size;
		int num = (((!(P_4.sqrMagnitude >= 0.001f)) ? 1 : 0) + -1) * -1 * 1 + 297;
		P_0 = num;
	}

	private static float MessageDictionarygetCharSet(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_6.HasProperty(P_5)) ? 1 : 0) * 1 + 354;
		P_0 = num;
		float result = default;
		return result;
	}

	private static string IndexRangeflushEncoder(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -6 + 73;
		P_0 = num;
		string result = default;
		return result;
	}

	private static string FromCurrentSynchronizationContextCSharp(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = P_5;
		P_6 = num;
		P_0 = 398;
		string result = default;
		return result;
	}

	private static void ApplicationActivatorUrl(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = (DefaultKeySetReleaseTypeAttr(LargestWindowHeightGetInvalidFileNameChars[P_3]) ? 1 : 0) * 1 + 324;
		P_0 = num;
	}

	private static bool ParameterAttributesgetIsNotSerialized(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		P_1 = 4;
		P_2 = 496;
		bool result = default;
		return result;
	}

	private static Material DoNotAddrOfCspParentWindowHandleISymbolWriter(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		Material val = LdargSJapaneseEraToken(P_6, P_7, P_8, P_9);
		P_5 = val;
		int num = ((!((Object)(object)P_5 == (Object)null)) ? 1 : 0) * 1 + 149;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static bool GetDeclaredMethodsIsLastFrameFromForeignExceptionStackTrace(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Material P_4)
	{
		P_1 = 0;
		return false;
	}

	private static List<getEncodedEnumTypeWaitCallback> AssemblyConfigurationAttributegetCLRSurrogateSection(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		int num = ((P_7 is ParticleSystemRenderer) ? 1 : 0) * 1 + 412;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static string getMonitoringTotalAllocatedMemorySizeRuntimeFieldInfoStub(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = ((P_5 < P_3.Length) ? 1 : 0) * -8 + 402;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void getItemsPrepareApplicationState(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		object obj;
		object value = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getLocalDateTimeRepeat.getHostEvidencegetSandboxInterop))[0] ^ 0xEF);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getLocalDateTimeRepeat.getHostEvidencegetSandboxInterop))[1] ^ 0x8F);
		((short[])P_4)[2] = 111;
		((short[])P_4)[3] = 109;
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getLocalDateTimeRepeat.getHostEvidencegetSandboxInterop))[5] ^ 0x95);
		((short[])P_4)[6] = 114;
		((short[])P_4)[7] = 121;
		Transform val = SpecifyKindMaxCharCount(P_18, new string((char[]?)value));
		P_5 = val;
		int num = (((Object)(object)P_5 != (Object)null) ? 1 : 0) * 1 + 103;
		P_0 = num;
	}

	private unsafe static bool DefaultKeySetReleaseTypeAttr(BindReferenceToAssemblygetItems entry)
	{
		int num = 328;
		int num2 = 328;
		num2 = 328;
		bool result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)EndOfLineGetField[num])(ref num, ref num2, ref num3, entry);
		}
		num2 = 328;
		return result;
	}

	private static void GenericParameterAttributesReleaseTLibAttr(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		P_4 = flag;
		int num = ((P_7.a < 0.999f) ? 1 : 0) * 5 + 223;
		P_0 = num;
	}

	private static Color getDocumentTypegetMajorRevision(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		P_1 = 0;
		return P_7;
	}

	private static Shader tbuilderOem(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Shader shader = P_9.shader;
		P_10 = shader;
		P_1 = 4;
		P_2 = 266;
		Shader result = default;
		return result;
	}

	private static bool getEnvoySinksgetNextChannelSink(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		P_1 = 0;
		return false;
	}

	private static bool NodeEnumeratorDISPPARAMS(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		int num = ((!((Object)(object)P_5.ThirdPerson == (Object)(object)P_7)) ? 1 : 0) * 1 + 492;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> FAggregatableGetCreationTimeUtc(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		Renderer[] array = P_4;
		P_5 = array;
		int num = 0;
		P_6 = num;
		P_0 = 414;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private unsafe static Material DangerousGetRawExecutionContextNullSid(string sourceName)
	{
		int num = 199;
		int num2 = 199;
		num2 = 199;
		Material result = default;
		int num3 = default;
		string text = default;
		Material val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref text, ref val, sourceName);
		}
		num2 = 199;
		return result;
	}

	private static void coreNewLineAddOpcode(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		List<getEncodedEnumTypeWaitCallback> list = UtfJsonEndEntity(P_5);
		P_6 = list;
		P_0 = 105;
	}

	private static void getCurrentgetApproximateSize(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		((Behaviour)P_9).enabled = false;
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_8.Length) ? 1 : 0) * -4 + 312;
		P_0 = num2;
	}

	private static int AbbreviatedDayNamesPentityDecl(ref int P_0, ref int P_1, ref int P_2)
	{
		int securityTransparentAttributeApplicationDirectoryMembershipCondition = SecurityTransparentAttributeApplicationDirectoryMembershipCondition;
		P_1 = 0;
		return securityTransparentAttributeApplicationDirectoryMembershipCondition;
	}

	private static List<getEncodedEnumTypeWaitCallback> getParentWindowHandleCombine(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -7 + 415;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private unsafe static void NoFreeBuffersgetAreAuditRulesCanonical(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DESCKINDMAXRealProxy.SubOvfClone))[0] ^ 0x5D);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref DESCKINDMAXRealProxy.SubOvfClone))[2] ^ 0x42);
		((short[])P_3)[3] = 99;
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref DESCKINDMAXRealProxy.SubOvfClone))[5] ^ 0x11);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DESCKINDMAXRealProxy.SubOvfClone))[6] ^ 0x5F);
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		P_7.SetFloat(new string((char[]?)value), 5f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[0] ^ 0xB4);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[1] ^ 0xAD);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[2] ^ 0xCC);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[4] ^ 0x4F);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[5] ^ 0xE4);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[6] ^ 0xDF);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[7] ^ 0xF0);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getHardwareDeviceAutoClass.LineNoCultureName))[8] ^ 0x36);
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 184;
		P_0 = num;
	}

	private static void VTSTORAGEgetSign(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		RemotingProfilerEventgetHasShutdownStarted(P_3);
		int num = ((CBCSponsorInfo == null) ? 1 : 0) * 1 + 14;
		P_0 = num;
	}

	private static List<Material> getOutputEncodingForegroundGreen(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		Material[] array = new Material[P_10.Length];
		P_12 = array;
		int num = 0;
		P_13 = num;
		P_0 = 133;
		List<Material> result = default;
		return result;
	}

	private static Transform BaseConfigHandlerSort(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_6)) ? 1 : 0) * 1 + 525;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static Transform VTSTORAGESecureStringToGlobalAllocAnsi(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		int num = ((P_3 < P_5.childCount) ? 1 : 0) * -5 + 532;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static string IsolatedStorageSecurityOptionsPartialTrustVisibleAssemblies(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		string result = P_4.ToString();
		P_1 = 0;
		return result;
	}

	private unsafe static Material EndsWithsetTypeInformation(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(105, 2);
		object obj;
		object value = (obj = new char[56]);
		P_3 = obj;
		((short[])P_3)[0] = 91;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[3] ^ 0x1E);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[4] ^ 0xF3);
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = 109;
		((short[])P_3)[7] = 65;
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = 114;
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = 111;
		((short[])P_3)[14] = 100;
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = 108;
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[17] ^ 0xB2);
		((short[])P_3)[18] = 32;
		((short[])P_3)[19] = 67;
		((short[])P_3)[20] = 97;
		((short[])P_3)[21] = 110;
		((short[])P_3)[22] = 110;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[23] ^ 0xB9);
		((short[])P_3)[24] = 116;
		((short[])P_3)[25] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[25] ^ 0x30);
		((short[])P_3)[26] = 99;
		((short[])P_3)[27] = 114;
		((short[])P_3)[28] = 101;
		((short[])P_3)[29] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[29] ^ 0x79);
		((short[])P_3)[30] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[30] ^ 0x27);
		((short[])P_3)[31] = 101;
		((short[])P_3)[32] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[32] ^ 0x79);
		((short[])P_3)[33] = 109;
		((short[])P_3)[34] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[34] ^ 0x2C);
		((short[])P_3)[35] = 116;
		((short[])P_3)[36] = 101;
		((short[])P_3)[37] = 114;
		((short[])P_3)[38] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[38] ^ 0xF4);
		((short[])P_3)[39] = 97;
		((short[])P_3)[40] = 108;
		((short[])P_3)[41] = 32;
		((short[])P_3)[42] = 102;
		((short[])P_3)[43] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[43] ^ 0x8C);
		((short[])P_3)[44] = 114;
		((short[])P_3)[45] = 32;
		((short[])P_3)[46] = 114;
		((short[])P_3)[47] = 101;
		((short[])P_3)[48] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[48] ^ 0x16);
		((short[])P_3)[49] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[49] ^ 0xA1);
		((short[])P_3)[50] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[50] ^ 0x63);
		((short[])P_3)[51] = (short)(((byte*)Unsafe.AsPointer(ref KerbProxyLogongetIsCancellationRequested.DisableOptimizationsMEMORYSTATUSEX))[51] ^ 0xC7);
		((short[])P_3)[52] = 101;
		((short[])P_3)[53] = 114;
		((short[])P_3)[54] = 61;
		((short[])P_3)[55] = 39;
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(((Object)P_9).name);
		object value2 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[0] ^ 0x59);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[1] ^ 0x24);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[2] ^ 0x94);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[4] ^ 0x66);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[5] ^ 0x5F);
		((short[])P_3)[6] = 116;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ParameterizedThreadStartRoleClaimType.addResourceResolveEventWaitHandleAuditRule))[7] ^ 0x30);
		P_5.AppendLiteral(new string((char[]?)value2));
		P_5.AppendFormatted(P_10);
		object value3 = (obj = new char[41]);
		P_3 = obj;
		((short[])P_3)[0] = 58;
		((short[])P_3)[1] = 32;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[2] ^ 0x3D);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[3] ^ 0x46);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[4] ^ 0x9A);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[6] ^ 0x2D);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[7] ^ 0x8A);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[8] ^ 0x5A);
		((short[])P_3)[9] = 111;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[10] ^ 0xEB);
		((short[])P_3)[11] = 116;
		((short[])P_3)[12] = 101;
		((short[])P_3)[13] = 100;
		((short[])P_3)[14] = 32;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[15] ^ 0xD9);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[16] ^ 0x29);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[17] ^ 0x42);
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[18] ^ 0x50);
		((short[])P_3)[19] = 99;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[20] ^ 0xF2);
		((short[])P_3)[21] = 32;
		((short[])P_3)[22] = 111;
		((short[])P_3)[23] = 114;
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[24] ^ 2);
		((short[])P_3)[25] = 102;
		((short[])P_3)[26] = 97;
		((short[])P_3)[27] = 108;
		((short[])P_3)[28] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[28] ^ 0x81);
		((short[])P_3)[29] = 98;
		((short[])P_3)[30] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[30] ^ 0xF);
		((short[])P_3)[31] = 99;
		((short[])P_3)[32] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[32] ^ 0xB4);
		((short[])P_3)[33] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[33] ^ 0xA7);
		((short[])P_3)[34] = 115;
		((short[])P_3)[35] = 104;
		((short[])P_3)[36] = 97;
		((short[])P_3)[37] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[37] ^ 0x2E);
		((short[])P_3)[38] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[38] ^ 0xFE);
		((short[])P_3)[39] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[39] ^ 0x24);
		((short[])P_3)[40] = (short)(((byte*)Unsafe.AsPointer(ref LocalPushEnsureSufficientExecutionStack.getIsExceptionalNumberLock))[40] ^ 0xEC);
		P_5.AppendLiteral(new string((char[]?)value3));
		logger.Error(P_5.ToStringAndClear());
		P_1 = 0;
		return null;
	}

	private static void SafeWaitHandleEndOfStreamException(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Vector3 size = P_3.size;
		P_4 = size;
		P_3.Expand(Mathf.Max(P_4.magnitude * 2f, 5f));
		((Renderer)P_5).localBounds = P_3;
		P_1 = 0;
	}

	private static void getHostFileForegroundColor(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		int num = (((Object)(object)IDispatchImplAttributegetIsNestedPublic == (Object)null) ? 1 : 0) * 1 + 100;
		P_0 = num;
	}

	private static void CurrentlyExecutingTaskCountUnregisterTrackingHandler(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Animation val = P_8[P_5];
		P_9 = val;
		int num = ((!((Object)(object)P_9 != (Object)null)) ? 1 : 0) * 1 + 309;
		P_0 = num;
	}

	private static void StackOverflowExceptionTYPEFLAGS(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -9 + 439;
		P_0 = num;
	}

	private static Color getIsNullsetAbbreviatedMonthGenitiveNames(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		P_3 = P_8;
		int num = 0;
		P_4 = num;
		P_0 = 348;
		Color result = default;
		return result;
	}

	private unsafe static void ExpirationTimeThreadPoolCallBack(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		bool flag = true;
		P_6 = flag;
		string text = P_5;
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 108;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CorElementTypeIsStatic.SetLocalSymInfoExchange))[3] ^ 0xF9);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 3 + 173;
		P_0 = num;
	}

	private unsafe static void CurrentContextTimeout(AssetBundle bundle, STOREASSEMBLYFILEGF model)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref getEventChannelTypeMachineName.DefineByValArrayTypeRepresentsComType);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 358;
		int num4 = 358;
		num4 = 358;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		string text = default;
		string[] array6 = default;
		int num27 = default;
		string text2 = default;
		string text3 = default;
		object obj3 = default;
		Material val = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 735:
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
							num10 = *(int*)(ptr + 144 + num9 * 72 + 48 + num2);
							num11 = *(int*)(ptr + 144 + num9 * 72 + 8 + num2);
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
						int num13 = *(int*)(ptr + 144 + num12 * 72 + 56 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
								{
									int num16 = (int)array[6];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 40 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 360 + num9 * 72 + 48 + num2);
											num7 = *(int*)(ptr + 360 + num9 * 72 + 8 + num2);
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
										num12 = *(int*)(ptr + 360 + num13 * 72 + 56 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[1];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[4];
									if (num19 != 1 && num19 != 2 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[6];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 40 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 360 + num9 * 72 + 48 + num2);
											num11 = *(int*)(ptr + 360 + num9 * 72 + 8 + num2);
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
										num13 = *(int*)(ptr + 360 + num12 * 72 + 56 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[1];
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
									if (3 != num8)
									{
										goto IL_05d6;
									}
									num7 = *(int*)(ptr + num6 + 48 + num2);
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
											num6 = *(int*)(ptr + num6 + 16 + num2);
											continue;
										}
									}
									goto IL_063e;
								}
								num14 = *(int*)(ptr + num14 + 48 + num2);
								continue;
							}
							goto IL_0503;
							IL_05d6:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 48 + num2);
								continue;
							}
							goto IL_075d;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[6] + 16 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 8 + num2);
							if (3 != num22)
							{
								goto IL_00ae;
							}
							num14 = *(int*)(ptr + num5 + 48 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[0]))
								{
									num5 = *(int*)(ptr + num5 + 16 + num2);
									continue;
								}
							}
							goto IL_0109;
						}
						goto IL_02c0;
						IL_02c0:
						array = (object[])array[1];
						ex = (Exception)array4[0];
						num23 = (int)array4[2];
						continue;
						IL_063e:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 40 + num2) + 48 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 32 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[1] = array;
								array4[0] = ex;
								array4[2] = num15;
								array4[6] = num18;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 32 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 56 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 32 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[1] = array;
								array4[0] = ex;
								array4[2] = num15;
								array4[6] = num9;
								array4[3] = num18;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 32 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 48 + num2);
						}
						break;
						IL_0109:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 40 + num2) + 48 + num2);
						num15 = (int)array4[2];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 32 + num2);
								ex2 = (Exception)array4[0];
								array = (object[])array[1];
								array5 = new object[8];
								array5[5] = 0;
								array5[1] = array;
								array5[0] = array4[0];
								array5[2] = (int)array4[2];
								array5[6] = num13;
								array5[4] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 32 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 56 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 32 + num2);
								array = (object[])array[1];
								array5 = new object[8];
								array5[5] = 0;
								array5[1] = array;
								array5[0] = array4[0];
								array5[2] = (int)array4[2];
								array5[6] = num19;
								array5[3] = num13;
								array5[4] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 32 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 48 + num2);
						}
						break;
						IL_075d:
						num24 = *(int*)(ptr + num6 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[1] = array;
						array4[0] = ex;
						array4[2] = num15;
						array4[6] = num6;
						array4[4] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + num2);
						break;
						IL_0503:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 56 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 48 + num2);
						}
						num18 = *(int*)(ptr + num12 + 32 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[1] = array;
						array4[0] = ex;
						array4[2] = num15;
						array4[6] = -1;
						array4[3] = -1;
						array4[4] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 32 + num2);
						break;
						IL_00ae:
						if (0 != num22)
						{
							goto IL_02c0;
						}
						num6 = *(int*)(ptr + num5 + num2);
						ex2 = (Exception)array4[0];
						array = (object[])array[1];
						array5 = new object[8];
						array5[5] = 0;
						array5[1] = array;
						array5[0] = array4[0];
						array5[2] = (int)array4[2];
						array5[6] = num5;
						array5[4] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 358;
						return;
					case 4:
					{
						num4 = 358;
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
							num7 = *(int*)(ptr + 144 + num6 * 72 + 48 + num2);
							num8 = *(int*)(ptr + 144 + num6 * 72 + 8 + num2);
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
						int num19 = *(int*)(ptr + 144 + num15 * 72 + 56 + num2);
						int num13 = num19;
						num8 = num28;
						num7 = 0;
						num6 = 2;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 144 + num5 * 72 + 48 + num2);
							num22 = *(int*)(ptr + 144 + num5 * 72 + 8 + num2);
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
						int num9 = *(int*)(ptr + 144 + num15 * 72 + 56 + num2);
						num19 = num9;
						num22 = num28;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 360 + num6 * 72 + 48 + num2);
							num8 = *(int*)(ptr + 360 + num6 * 72 + 8 + num2);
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
						int num10 = *(int*)(ptr + 360 + num15 * 72 + 56 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[5] != 1)
							{
								int num29 = (int)array[6];
								int num30;
								if (num13 == -1)
								{
									num30 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 40 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 360 + num6 * 72 + 48 + num2);
										num14 = *(int*)(ptr + 360 + num6 * 72 + 8 + num2);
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
									num15 = *(int*)(ptr + 360 + num10 * 72 + 56 + num2);
									num30 = num15;
								}
								if (num29 == num30)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 48 + num2);
											continue;
										}
										goto IL_0a0a;
									}
									num3 = num28;
									break;
								}
								if ((int)array[6] == num9)
								{
									num3 = num28;
									break;
								}
								array = (object[])array[1];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 48 + num2);
									continue;
								}
								goto IL_0ad5;
							}
							num3 = num28;
							break;
							IL_0a0a:
							num10 = *(int*)(ptr + num13 + 56 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 32 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[1] = array;
								array4[7] = num28;
								array4[6] = num10;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num10 + 32 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 48 + num2);
							continue;
							IL_0ad5:
							num14 = *(int*)(ptr + num13 + 56 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 32 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[1] = array;
								array4[7] = num28;
								array4[6] = num14;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num14 + 32 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 48 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref text, ref array6, ref num27, ref text2, ref text3, ref obj3, ref val, ref ex3, ref defaultInterpolatedStringHandler, bundle, model);
						break;
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 735;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void GetTypeInfoGetTypeComp(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 1 + 445;
		P_0 = num;
	}

	private static void SerializationSetValueGetDateTimeFormats(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = ((CBCSponsorInfo.Id != 0) ? 1 : 0) * 1 + 15;
		P_0 = num;
	}

	private static void CodeXmlNamespaceForClrTypeNamespaceGetTerrestrialBranch(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		P_3 = new Bounds(Vector3.zero, Vector3.one * 10f);
		Vector3 size = P_3.size;
		P_4 = size;
		P_3.Expand(Mathf.Max(P_4.magnitude * 2f, 5f));
		((Renderer)P_5).localBounds = P_3;
		P_1 = 0;
	}

	private static string headCallContextRemotingData(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((!P_10.Contains(P_12.ToLowerInvariant())) ? 1 : 0) * 1 + 70;
		P_0 = num;
		string result = default;
		return result;
	}

	private static bool DestinationPow(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Material P_4)
	{
		int num = (((Object)(object)P_4.shader == (Object)null) ? 1 : 0) * 1 + 269;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static string SwitchCMSTIMEUNITTYPEHOURS(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_8)) ? 1 : 0) * 1 + 384;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void CodeXmlNamespaceForClrTypeNamespaceGetUnicode(int index)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref UpdateUserMessage.StringBuilderCONSOLECURSORINFO);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 502;
		int num4 = 502;
		num4 = 502;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		BindReferenceToAssemblygetItems bindReferenceToAssemblygetItems = default;
		Exception ex3 = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 722:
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
							if (array != null)
							{
								if ((int)array[4] == 1)
								{
									int num16 = (int)array[0];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 64 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 256 + num9 * 80 + 40 + num2);
											num7 = *(int*)(ptr + 256 + num9 * 80 + 8 + num2);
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
										num12 = *(int*)(ptr + 256 + num13 * 80 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[1];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[7];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[0];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 64 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 256 + num9 * 80 + 40 + num2);
											num11 = *(int*)(ptr + 256 + num9 * 80 + 8 + num2);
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
										num13 = *(int*)(ptr + 256 + num12 * 80 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[1];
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
										goto IL_05bd;
									}
									num7 = *(int*)(ptr + num6 + num2);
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
											num6 = *(int*)(ptr + num6 + 16 + num2);
											continue;
										}
									}
									goto IL_0622;
								}
								num14 = *(int*)(ptr + num14 + 32 + num2);
								continue;
							}
							goto IL_04ed;
							IL_05bd:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 32 + num2);
								continue;
							}
							goto IL_073e;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[0] + 16 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 8 + num2);
							if (2 != num22)
							{
								goto IL_00a1;
							}
							num14 = *(int*)(ptr + num5 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[5]))
								{
									num5 = *(int*)(ptr + num5 + 16 + num2);
									continue;
								}
							}
							goto IL_00f9;
						}
						goto IL_02b3;
						IL_02b3:
						array = (object[])array[1];
						ex = (Exception)array4[5];
						num23 = (int)array4[2];
						continue;
						IL_0622:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 32 + num2) + 32 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 56 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[4] = 0;
								array4[1] = array;
								array4[5] = ex;
								array4[2] = num15;
								array4[0] = num18;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 56 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 56 + num2);
								array4 = new object[8];
								array4[4] = 0;
								array4[1] = array;
								array4[5] = ex;
								array4[2] = num15;
								array4[0] = num9;
								array4[3] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 56 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 32 + num2);
						}
						break;
						IL_00f9:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 32 + num2) + 32 + num2);
						num15 = (int)array4[2];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 56 + num2);
								ex2 = (Exception)array4[5];
								array = (object[])array[1];
								array5 = new object[8];
								array5[4] = 0;
								array5[1] = array;
								array5[5] = array4[5];
								array5[2] = (int)array4[2];
								array5[0] = num13;
								array5[7] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 56 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 56 + num2);
								array = (object[])array[1];
								array5 = new object[8];
								array5[4] = 0;
								array5[1] = array;
								array5[5] = array4[5];
								array5[2] = (int)array4[2];
								array5[0] = num19;
								array5[3] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 56 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 32 + num2);
						}
						break;
						IL_073e:
						num24 = *(int*)(ptr + num6 + 40 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[4] = 0;
						array4[1] = array;
						array4[5] = ex;
						array4[2] = num15;
						array4[0] = num6;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 40 + num2);
						break;
						IL_04ed:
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
							num13 = *(int*)(ptr + num13 + 32 + num2);
						}
						num18 = *(int*)(ptr + num12 + 56 + num2);
						array4 = new object[8];
						array4[4] = 0;
						array4[1] = array;
						array4[5] = ex;
						array4[2] = num15;
						array4[0] = -1;
						array4[3] = -1;
						array4[7] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 56 + num2);
						break;
						IL_00a1:
						if (0 != num22)
						{
							goto IL_02b3;
						}
						num6 = *(int*)(ptr + num5 + 40 + num2);
						ex2 = (Exception)array4[5];
						array = (object[])array[1];
						array5 = new object[8];
						array5[4] = 0;
						array5[1] = array;
						array5[5] = array4[5];
						array5[2] = (int)array4[2];
						array5[0] = num5;
						array5[7] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 40 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 502;
						return;
					case 1:
					{
						num4 = 502;
						int num14 = num26;
						int num27 = num14;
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
						num8 = num27;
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
						num22 = num27;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 256 + num6 * 80 + 40 + num2);
							num8 = *(int*)(ptr + 256 + num6 * 80 + 8 + num2);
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
						int num10 = *(int*)(ptr + 256 + num15 * 80 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[4] != 1)
							{
								int num28 = (int)array[0];
								int num29;
								if (num13 == -1)
								{
									num29 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 64 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 256 + num6 * 80 + 40 + num2);
										num14 = *(int*)(ptr + 256 + num6 * 80 + 8 + num2);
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
									num15 = *(int*)(ptr + 256 + num10 * 80 + num2);
									num29 = num15;
								}
								if (num28 == num29)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 32 + num2);
											continue;
										}
										goto IL_09e5;
									}
									num3 = num27;
									break;
								}
								if ((int)array[0] == num9)
								{
									num3 = num27;
									break;
								}
								array = (object[])array[1];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 32 + num2);
									continue;
								}
								goto IL_0aad;
							}
							num3 = num27;
							break;
							IL_09e5:
							num10 = *(int*)(ptr + num13 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 56 + num2);
								object[] array4 = new object[8];
								array4[4] = 1;
								array4[1] = array;
								array4[6] = num27;
								array4[0] = num10;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num10 + 56 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 32 + num2);
							continue;
							IL_0aad:
							num14 = *(int*)(ptr + num13 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 56 + num2);
								object[] array4 = new object[8];
								array4[4] = 1;
								array4[1] = array;
								array4[6] = num27;
								array4[0] = num14;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num14 + 56 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 32 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref bindReferenceToAssemblygetItems, ref ex3, ref obj3, index);
						break;
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 722;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void getIsTerminatingAddConnectAccess(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		P_1 = 0;
	}

	private unsafe static string ConsistencyGuaranteeTargetParameterCountException(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		string text = P_8.ToLowerInvariant();
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref setPercentNegativePatternINVOCATIONFLAGSISCTOR.IndexOutOfRangeExceptionRuntimeFieldInfoStub))[0] ^ 3);
		((short[])P_3)[1] = 105;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref setPercentNegativePatternINVOCATIONFLAGSISCTOR.IndexOutOfRangeExceptionRuntimeFieldInfoStub))[4] ^ 0xE1);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref setPercentNegativePatternINVOCATIONFLAGSISCTOR.IndexOutOfRangeExceptionRuntimeFieldInfoStub))[6] ^ 0xDF);
		((short[])P_3)[7] = 99;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref setPercentNegativePatternINVOCATIONFLAGSISCTOR.IndexOutOfRangeExceptionRuntimeFieldInfoStub))[8] ^ 0xE3);
		((short[])P_3)[9] = 41;
		string text2 = text.Replace(new string((char[]?)value), string.Empty);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[1] ^ 0xA2);
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[3] ^ 0x79);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[4] ^ 0x4A);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[6] ^ 0xB2);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[7] ^ 0x11);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ICustomPropertyProviderProxyBaseFormattingOptions.FileOptionsVBByRefStr))[8] ^ 0x5E);
		string text3 = text2.Replace(new string((char[]?)value2), string.Empty);
		object value3 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[0] ^ 0xF);
		((short[])P_3)[1] = 105;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[2] ^ 0x35);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[3] ^ 0x41);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[4] ^ 0xC0);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[5] ^ 0xD);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[6] ^ 0xE3);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[7] ^ 9);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref FaultGetCustomAttribute.ConsoleCtrlHandlerRoutinesetWrapNonExceptionThrows))[8] ^ 0xFC);
		string text4 = text3.Replace(new string((char[]?)value3), string.Empty);
		object value4 = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ScheduledExclusivegetOffendingNumber.MbcsStringWriteLineAsync))[0] ^ 0x95);
		((short[])P_3)[1] = 117;
		((short[])P_3)[2] = 114;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ScheduledExclusivegetOffendingNumber.MbcsStringWriteLineAsync))[3] ^ 0x34);
		string text5 = text4.Replace(new string((char[]?)value4), string.Empty);
		object value5 = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 32;
		((short[])P_3)[1] = 117;
		((short[])P_3)[2] = 114;
		((short[])P_3)[3] = 112;
		string text6 = text5.Replace(new string((char[]?)value5), string.Empty);
		object value6 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref AccessAllowedObjectBuiltinPerformanceLoggingUsersSid.IncreaseQuotaToIDLFLAGFOUT))[1] ^ 0xD7);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 110;
		((short[])P_3)[4] = 116;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref AccessAllowedObjectBuiltinPerformanceLoggingUsersSid.IncreaseQuotaToIDLFLAGFOUT))[5] ^ 0x41);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref AccessAllowedObjectBuiltinPerformanceLoggingUsersSid.IncreaseQuotaToIDLFLAGFOUT))[6] ^ 0x97);
		((short[])P_3)[7] = 101;
		string text7 = text6.Replace(new string((char[]?)value6), string.Empty);
		object value7 = (obj = new char[14]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[0] ^ 0x8C);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[1] ^ 0x35);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[2] ^ 0x33);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[3] ^ 0x46);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[6] ^ 0xD2);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[7] ^ 0xC6);
		((short[])P_3)[8] = 117;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[9] ^ 0x83);
		((short[])P_3)[10] = 116;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[11] ^ 0x14);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref Sleepvt.getCurrencyDecimalDigitsAssertion))[12] ^ 0x71);
		((short[])P_3)[13] = 101;
		string text8 = text7.Replace(new string((char[]?)value7), string.Empty);
		object value8 = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 46;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getProtectedgetDeclaredNestedTypes.setCreationTimeCLAIMSECURITYATTRIBUTEFQBNVALUE))[1] ^ 0x54);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getProtectedgetDeclaredNestedTypes.setCreationTimeCLAIMSECURITYATTRIBUTEFQBNVALUE))[3] ^ 2);
		string text9 = text8.Replace(new string((char[]?)value8), string.Empty);
		StringBuilder stringBuilder = new StringBuilder(text9.Length);
		P_4 = stringBuilder;
		string text10 = text9;
		P_5 = text10;
		int num = 0;
		P_6 = num;
		P_0 = 389;
		string result = default;
		return result;
	}

	private static void WorkStealingQueueObjectAce(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		int num = (((P_6.renderQueue < 3000) ? 1 : 0) + -1) * -1 * 1 + 225;
		P_0 = num;
	}

	private static void SecurityElementTypeGetChannelSinkProperties(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		Animator[] array = Il2CppArrayBase<Animator>.op_Implicit(Object.FindObjectsOfType<Animator>());
		P_5 = array;
		P_1 = 4;
		P_2 = 80;
	}

	private static bool BaseChannelWithPropertiessetControlAppDomain(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		int num = (P_4.MoveNext() ? 1 : 0) * -4 + 494;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool RequiredBitTYPEFLAGFDISPATCHABLE(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = (P_8.MoveNext() ? 1 : 0) * -3 + 285;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void ArrayEnumeratorAsDecimal(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref BackgroundColorAwayFromZero.getElementCountgetCheckExecutionRights))[0] ^ 0x2C);
		((short[])P_3)[1] = 111;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref BackgroundColorAwayFromZero.getElementCountgetCheckExecutionRights))[4] ^ 0x2F);
		bool flag = text.Contains(new string((char[]?)value));
		P_6 = flag;
		string text2 = P_5;
		object value2 = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 108;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CorElementTypeIsStatic.SetLocalSymInfoExchange))[3] ^ 0xF9);
		int num = (text2.Contains(new string((char[]?)value2)) ? 1 : 0) * 3 + 173;
		P_0 = num;
	}

	private static float CrossAppDomainStringGetTypeFromHandle(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		P_1 = 0;
		return P_7;
	}

	private static string AddOnLogSwitchLevelgetIsAttached(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = (char.IsDigit(P_3[P_5]) ? 1 : 0) * -3 + 400;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void RuntimeVersionPublicOnly(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		P_1 = 0;
	}

	private static Material MuiResourceTypeIdIntStringIdsDelegateWrapper(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		P_1 = 0;
		return null;
	}

	private static bool WantsToListenGetObjectData(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_1 = 0;
		return false;
	}

	private static Color ContractVerificationAttributeFileImportPath(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		P_1 = 0;
		return P_7;
	}

	private unsafe static void TypeLibConvertergetIsFaulted(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		bool flag = false;
		P_5 = flag;
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[2] ^ 0x20);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[3] ^ 0x82);
		((short[])P_3)[4] = 108;
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 229;
		P_0 = num;
	}

	private static Transform ResolversetJustification(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!string.Equals(((Object)P_6).name, P_8, StringComparison.OrdinalIgnoreCase)) ? 1 : 0) * 1 + 541;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static bool AdjustSessionIdInternalHigh(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_0 = 284;
		bool result = default;
		return result;
	}

	private unsafe static List<Material> ShortInlineVarInformational(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[29]);
		P_11 = obj;
		((short[])P_11)[0] = 91;
		((short[])P_11)[1] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[1] ^ 0x54);
		((short[])P_11)[2] = 117;
		((short[])P_11)[3] = 115;
		((short[])P_11)[4] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[4] ^ 0x9E);
		((short[])P_11)[5] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[5] ^ 0x8E);
		((short[])P_11)[6] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[6] ^ 0xCE);
		((short[])P_11)[7] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[7] ^ 0x43);
		((short[])P_11)[8] = 99;
		((short[])P_11)[9] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[9] ^ 0xC3);
		((short[])P_11)[10] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[10] ^ 0x91);
		((short[])P_11)[11] = 114;
		((short[])P_11)[12] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[12] ^ 0xEC);
		((short[])P_11)[13] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[13] ^ 0x30);
		((short[])P_11)[14] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[14] ^ 0x7D);
		((short[])P_11)[15] = 101;
		((short[])P_11)[16] = 108;
		((short[])P_11)[17] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[17] ^ 0xD6);
		((short[])P_11)[18] = 32;
		((short[])P_11)[19] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[19] ^ 0x3C);
		((short[])P_11)[20] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[20] ^ 0xA4);
		((short[])P_11)[21] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[21] ^ 0x93);
		((short[])P_11)[22] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[22] ^ 0x2E);
		((short[])P_11)[23] = 101;
		((short[])P_11)[24] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[24] ^ 0xCF);
		((short[])P_11)[25] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[25] ^ 0xA);
		((short[])P_11)[26] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[26] ^ 0xD7);
		((short[])P_11)[27] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[27] ^ 0x90);
		((short[])P_11)[28] = (short)(((byte*)Unsafe.AsPointer(ref asyncResultTaskScheduler.LockRecursionExceptionNativeBuffer))[28] ^ 0xFF);
		string text = new string((char[]?)value);
		string name = ((Object)P_8).name;
		object value2 = (obj = new char[24]);
		P_11 = obj;
		((short[])P_11)[0] = 39;
		((short[])P_11)[1] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[1] ^ 0xF7);
		((short[])P_11)[2] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[2] ^ 0x6D);
		((short[])P_11)[3] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[3] ^ 0xB7);
		((short[])P_11)[4] = 115;
		((short[])P_11)[5] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[5] ^ 0x7D);
		((short[])P_11)[6] = 110;
		((short[])P_11)[7] = 111;
		((short[])P_11)[8] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[8] ^ 0xA);
		((short[])P_11)[9] = 109;
		((short[])P_11)[10] = 97;
		((short[])P_11)[11] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[11] ^ 0xEA);
		((short[])P_11)[12] = 101;
		((short[])P_11)[13] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[13] ^ 0x4E);
		((short[])P_11)[14] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[14] ^ 0x26);
		((short[])P_11)[15] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[15] ^ 0xBE);
		((short[])P_11)[16] = 108;
		((short[])P_11)[17] = 32;
		((short[])P_11)[18] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[18] ^ 5);
		((short[])P_11)[19] = 108;
		((short[])P_11)[20] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[20] ^ 0x27);
		((short[])P_11)[21] = 116;
		((short[])P_11)[22] = (short)(((byte*)Unsafe.AsPointer(ref IMapViewToIReadOnlyDictionaryAdaptergetBackgroundColor.SetUnwindOtherNumber))[22] ^ 0x50);
		((short[])P_11)[23] = 46;
		logger.Warning(text + name + new string((char[]?)value2));
		P_0 = 135;
		List<Material> result = default;
		return result;
	}

	private static bool IEnumDefinitionIdentityTaskWaitBehavior(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
	{
		int num = ((!((Object)(object)P_3.Instance != (Object)null)) ? 1 : 0) * 1 + 331;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static bool CBCsetPrivateBinPath(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		object obj;
		object value = (obj = new char[32]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[0] ^ 0xE6);
		((short[])P_6)[1] = 115;
		((short[])P_6)[2] = 115;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[3] ^ 0xAF);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[4] ^ 0xE);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[5] ^ 0x15);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[6] ^ 0xA4);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[7] ^ 0x6C);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[8] ^ 0xD8);
		((short[])P_6)[9] = 116;
		((short[])P_6)[10] = 114;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[11] ^ 0);
		((short[])P_6)[12] = 108;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[13] ^ 0x3F);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[14] ^ 0x6D);
		((short[])P_6)[15] = 114;
		((short[])P_6)[16] = 32;
		((short[])P_6)[17] = 98;
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[18] ^ 0x96);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[19] ^ 0x45);
		((short[])P_6)[20] = 100;
		((short[])P_6)[21] = 108;
		((short[])P_6)[22] = 101;
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[23] ^ 0xDE);
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[24] ^ 0x30);
		((short[])P_6)[25] = 115;
		((short[])P_6)[26] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[26] ^ 0x91);
		((short[])P_6)[27] = 110;
		((short[])P_6)[28] = 117;
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[29] ^ 0x68);
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[30] ^ 0xF5);
		((short[])P_6)[31] = (short)(((byte*)Unsafe.AsPointer(ref HashAlgorithmNamePOLICYLOOKUPNAMES.setLeaseManagerPollTimeReflectionTypeLoadException))[31] ^ 0xE4);
		getOEMCodePageOnFinalRelease(new string((char[]?)value));
		P_1 = 0;
		return false;
	}

	private unsafe static void MarshalDirectiveExceptionFormCDisallowUnassigned(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getClaimsLdindU.MDStreamVersionUnk))[0] ^ 0x3D);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getClaimsLdindU.MDStreamVersionUnk))[2] ^ 0xDE);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getClaimsLdindU.MDStreamVersionUnk))[3] ^ 0xA1);
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getClaimsLdindU.MDStreamVersionUnk))[5] ^ 0xB6);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getClaimsLdindU.MDStreamVersionUnk))[6] ^ 0xD8);
		((short[])P_3)[7] = 101;
		P_8.SetFloat(new string((char[]?)value), 1f);
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[1] ^ 0x30);
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[3] ^ 0x93);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref StartOffsetsetCurrencyDecimalSeparator.RegistrationServicesFindIndex))[6] ^ 0x33);
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 241;
		P_0 = num;
	}

	private static void IsObjectOutOfContextRequestMinimum(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		P_1 = 0;
	}

	private static void mretValCapiNative(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Bounds localBounds = ((Renderer)P_5).localBounds;
		P_3 = localBounds;
		Vector3 size = P_3.size;
		P_4 = size;
		int num = (((!(P_4.sqrMagnitude >= 0.001f)) ? 1 : 0) + -1) * -1 * 2 + 294;
		P_0 = num;
	}

	private static void getNextChannelSinkgetUIContext(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		int num = ((!P_4) ? 1 : 0) * 1 + 235;
		P_0 = num;
	}

	private static void MemberListTypesetAsUint(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		P_0 = 423;
	}

	private static void TKINDALIASGetArrayMethod(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 3 + 224;
		P_0 = num;
	}

	private static void GetServiceEnsureCurrentThreadHasQueue(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		P_8.Clear();
		P_1 = 0;
	}

	private unsafe static void IEvidenceFactoryGetEvents(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[0] ^ 0x80);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[1] ^ 0xBD);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[2] ^ 0x9B);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[3] ^ 0xC0);
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[5] ^ 0x63);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref AllowTrailingWhiteIList.getIsErrorRedirectedAsyncReplySink))[6] ^ 0xB1);
		((short[])P_3)[7] = 101;
		P_7.SetFloat(new string((char[]?)value), 1f);
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[0] ^ 0x4F);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[3] ^ 8);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[5] ^ 0x52);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[6] ^ 0x71);
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 180;
		P_0 = num;
	}

	private static void getHasInfoProcessorArchitecture(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		int num = ((!((Object)(object)P_5.sharedMesh != (Object)null)) ? 1 : 0) * 1 + 295;
		P_0 = num;
	}

	private static List<Material> RSAEncryptionPaddingNIname(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Material[] array = Il2CppArrayBase<Material>.op_Implicit((Il2CppArrayBase<Material>)(object)P_8.sharedMaterials);
		P_10 = array;
		int num = ((P_10 == null) ? 1 : 0) * 1 + 129;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static Material LoadEventSourceException(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected Obj, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Expected Obj, but got Unknown
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Expected Obj, but got Unknown
		object obj;
		object value = (obj = new char[16]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[0] ^ 0xF5);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[1] ^ 0xBA);
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = 117;
		((short[])P_3)[4] = 103;
		((short[])P_3)[5] = 104;
		((short[])P_3)[6] = 110;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[7] ^ 0x58);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[8] ^ 0x2E);
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[10] ^ 0x12);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[11] ^ 0x3B);
		((short[])P_3)[12] = 99;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[13] ^ 0x41);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref IWindowClassEntryDiscretionaryAclDefaulted.NumAmpmDebuggingModes))[14] ^ 0x56);
		((short[])P_3)[15] = 114;
		float num = 1f - P_12.GetFloat(new string((char[]?)value));
		P_11 = num;
		Material val = P_5;
		float value2 = Mathf.Clamp01(P_11);
		string[] array = new string[2];
		object value3 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[0] ^ 0x3C);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[2] ^ 0x3D);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[3] ^ 0x81);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[4] ^ 7);
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 104;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[10] ^ 0x6C);
		array[0] = new string((char[]?)value3);
		object value4 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[0] ^ 0xDA);
		((short[])P_3)[1] = 71;
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[3] ^ 0x17);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[4] ^ 0xF5);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = 105;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[7] ^ 0x7A);
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[10] ^ 0x59);
		array[1] = new string((char[]?)value4);
		getPropertiesGCHandleType(val, value2, array);
		ResolveDangerousGetRawExecutionContext(P_5, P_12, P_4);
		P_5.enableInstancing = false;
		P_5.doubleSidedGI = true;
		Material val2 = P_5;
		P_1 = 0;
		return val2;
	}

	private unsafe static void STAThreadAttributeDefaultDependencyAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[0] ^ 0x21);
		((short[])P_3)[1] = 121;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[2] ^ 0x8D);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[3] ^ 0x59);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[5] ^ 0xC4);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[6] ^ 0xF5);
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref FDisplayBindRuntimeMethodHandleInternal.SoapIntegerKeepAlive))[8] ^ 0x67);
		((short[])P_3)[9] = 103;
		((short[])P_3)[10] = 104;
		((short[])P_3)[11] = 116;
		bool flag = text.Contains(new string((char[]?)value));
		object value2 = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref SystemProfileHashElementTransform.PreLoadgetIsNestedPublic))[1] ^ 0x14);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SystemProfileHashElementTransform.PreLoadgetIsNestedPublic))[3] ^ 0x40);
		((short[])P_3)[4] = 108;
		if (P_7.HasProperty(new string((char[]?)value2)))
		{
			object value3 = (obj = new char[5]);
			P_3 = obj;
			((short[])P_3)[0] = 95;
			((short[])P_3)[1] = 67;
			((short[])P_3)[2] = 117;
			((short[])P_3)[3] = 108;
			((short[])P_3)[4] = 108;
			P_7.SetFloat(new string((char[]?)value3), 0f);
		}
		object value4 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[0] ^ 0x99);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[1] ^ 0x98);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[2] ^ 0x5D);
		((short[])P_3)[3] = 112;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[4] ^ 0x23);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[6] ^ 0xAD);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[7] ^ 0x88);
		((short[])P_3)[8] = 105;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[9] ^ 0xC4);
		if (P_7.HasProperty(new string((char[]?)value4)))
		{
			object value5 = (obj = new char[10]);
			P_3 = obj;
			((short[])P_3)[0] = 95;
			((short[])P_3)[1] = 65;
			((short[])P_3)[2] = 108;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[3] ^ 0xEF);
			((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[4] ^ 0xC9);
			((short[])P_3)[5] = 97;
			((short[])P_3)[6] = 67;
			((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[7] ^ 0x68);
			((short[])P_3)[8] = 105;
			((short[])P_3)[9] = 112;
			P_7.SetFloat(new string((char[]?)value5), P_6 ? 1f : 0f);
		}
		object value6 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[3] ^ 0x2D);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[4] ^ 0xF8);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[5] ^ 0x66);
		((short[])P_3)[6] = 102;
		if (P_7.HasProperty(new string((char[]?)value6)))
		{
			object value7 = (obj = new char[7]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[0] ^ 0xA5);
			((short[])P_3)[1] = 67;
			((short[])P_3)[2] = 117;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[3] ^ 0xC4);
			((short[])P_3)[4] = 111;
			((short[])P_3)[5] = 102;
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[6] ^ 0xB3);
			P_7.SetFloat(new string((char[]?)value7), P_6 ? 0.25f : 0f);
		}
		if (P_6)
		{
			object value8 = (obj = new char[13]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[0] ^ 0x34);
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[1] ^ 0x5A);
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[2] ^ 0x1E);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[3] ^ 0xF2);
			((short[])P_3)[4] = 72;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[5] ^ 0x45);
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[6] ^ 0xDB);
			((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[7] ^ 0xFB);
			((short[])P_3)[8] = 83;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[9] ^ 0xC8);
			((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[10] ^ 0x7B);
			((short[])P_3)[11] = 79;
			((short[])P_3)[12] = 78;
			P_7.EnableKeyword(new string((char[]?)value8));
		}
		else
		{
			object value9 = (obj = new char[13]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[0] ^ 0xD5);
			((short[])P_3)[1] = 65;
			((short[])P_3)[2] = 76;
			((short[])P_3)[3] = 80;
			((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[4] ^ 0x80);
			((short[])P_3)[5] = 65;
			((short[])P_3)[6] = 84;
			((short[])P_3)[7] = 69;
			((short[])P_3)[8] = 83;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[9] ^ 0xEA);
			((short[])P_3)[10] = 95;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[11] ^ 0x60);
			((short[])P_3)[12] = 78;
			P_7.DisableKeyword(new string((char[]?)value9));
		}
		int num = ((!flag) ? 1 : 0) * 9 + 177;
		P_0 = num;
	}

	private unsafe static void getHasValueCharArray(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 65;
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref HoursgetValidOn.URLStringsetDescription))[3] ^ 0xA5);
		((short[])P_3)[4] = 104;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref HoursgetValidOn.URLStringsetDescription))[5] ^ 0xF4);
		((short[])P_3)[6] = 67;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref HoursgetValidOn.URLStringsetDescription))[7] ^ 0x22);
		((short[])P_3)[8] = 105;
		((short[])P_3)[9] = 112;
		P_8.SetFloat(new string((char[]?)value), P_4 ? 1f : 0f);
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 111;
		((short[])P_3)[5] = 102;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref AddDeclarativeSecurityGetLogicalDrives.CheckAccessOnOverrideGetSourceStartEnd))[6] ^ 0x84);
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 233;
		P_0 = num;
	}

	private unsafe static void setFallbackAddAccessRule(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ResourceManagerControlGetDeploymentProperty.RemoveNamedPermissionSetBlock))[0] ^ 0x58);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ResourceManagerControlGetDeploymentProperty.RemoveNamedPermissionSetBlock))[2] ^ 0x77);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ResourceManagerControlGetDeploymentProperty.RemoveNamedPermissionSetBlock))[3] ^ 0x37);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 101;
		P_8.SetFloat(new string((char[]?)value), 1f);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[0] ^ 0xF3);
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[3] ^ 3);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[4] ^ 0xE);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[5] ^ 0xA2);
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[7] ^ 0xF0);
		((short[])P_3)[8] = 112;
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value2);
		string text2;
		if (!P_4)
		{
			object value3 = (obj = new char[6]);
			P_3 = obj;
			((short[])P_3)[0] = 79;
			((short[])P_3)[1] = 112;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[2] ^ 0x82);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[3] ^ 0x5D);
			((short[])P_3)[4] = 117;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[5] ^ 0x76);
			text2 = new string((char[]?)value3);
		}
		else
		{
			object value4 = (obj = new char[17]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[0] ^ 0xFE);
			((short[])P_3)[1] = 114;
			((short[])P_3)[2] = 97;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[3] ^ 0x13);
			((short[])P_3)[4] = 115;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[5] ^ 0x77);
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[6] ^ 0x66);
			((short[])P_3)[7] = 114;
			((short[])P_3)[8] = 101;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[9] ^ 0x9C);
			((short[])P_3)[10] = 116;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[11] ^ 0x92);
			((short[])P_3)[12] = 117;
			((short[])P_3)[13] = 116;
			((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[14] ^ 0x8E);
			((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[15] ^ 0x57);
			((short[])P_3)[16] = 116;
			text2 = new string((char[]?)value4);
		}
		P_8.SetOverrideTag(text, text2);
		object value5 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[0] ^ 0x4A);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 85;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[3] ^ 0xF3);
		((short[])P_3)[4] = 70;
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[6] ^ 0x12);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[7] ^ 0x79);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[8] ^ 0x62);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[9] ^ 0x61);
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[12] ^ 0xE4);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[13] ^ 0xA8);
		((short[])P_3)[14] = 84;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[15] ^ 0xA6);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[16] ^ 0x4F);
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[18] ^ 0xCE);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[19] ^ 0xB9);
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = 82;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[22] ^ 0xB4);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[23] ^ 0xB6);
		((short[])P_3)[24] = 84;
		P_8.DisableKeyword(new string((char[]?)value5));
		P_8.renderQueue = (P_4 ? 2450 : 2000);
		P_1 = 0;
	}

	private static float getTagsgetParamName(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		int num = ((!((Object)(object)P_6 == (Object)null)) ? 1 : 0) * 1 + 351;
		P_0 = num;
		float result = default;
		return result;
	}

	private unsafe static void ISCIIEncoderDebugOutChnl(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getTicksGetValue.ControlPolicyNoStringInterning))[0] ^ 0x6F);
		((short[])P_3)[1] = 114;
		((short[])P_3)[2] = 111;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getTicksGetValue.ControlPolicyNoStringInterning))[3] ^ 0x7C);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 2 + 170;
		P_0 = num;
	}

	private static bool DNDSRelaxedSignature(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		string[] array = Il2CppArrayBase<string>.op_Implicit((Il2CppArrayBase<string>)(object)P_8.GetAllAssetNames());
		P_9 = array;
		P_1 = 4;
		P_2 = 44;
		bool result = default;
		return result;
	}

	private static void SoapParameterAttributeFCanCreate(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = (((Object)(object)P_11 == (Object)null) ? 1 : 0) * 1 + 473;
		P_0 = num;
	}

	private static bool ReleaseVarDescUserDirectories(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		IDispatchImplAttributegetIsNestedPublic = P_8.LoadAsset<GameObject>(P_12);
		P_1 = 4;
		P_2 = 49;
		bool result = default;
		return result;
	}

	private unsafe static Texture InformationalWorkItem(Material material, params string[] propertyNames)
	{
		int num = 333;
		int num2 = 333;
		num2 = 333;
		Texture result = default;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		Texture val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, ref val, material, propertyNames);
		}
		num2 = 333;
		return result;
	}

	private static bool CategoryMembershipDataEntryFieldIdsetMode(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		P_1 = 0;
		return false;
	}

	private static Transform SecurityBindingRedirectsPARAMDESC(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		P_1 = 0;
		return null;
	}

	private static List<Material> FUNCFLAGSInspectable(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		P_9.updateWhenOffscreen = true;
		IsInfinityDefineGlobalVariable(P_9);
		Material[] array = Il2CppArrayBase<Material>.op_Implicit((Il2CppArrayBase<Material>)(object)P_8.sharedMaterials);
		P_10 = array;
		int num = ((P_10 == null) ? 1 : 0) * 1 + 129;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static void getChannelUrisAssemblyFullName(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5, ref DefaultInterpolatedStringHandler P_6, int P_7)
	{
		Instance logger = Melon<Mod>.Logger;
		P_4 = new DefaultInterpolatedStringHandler(56, 1);
		object obj;
		object value = (obj = new char[36]);
		P_5 = obj;
		((short[])P_5)[0] = 91;
		((short[])P_5)[1] = 67;
		((short[])P_5)[2] = 117;
		((short[])P_5)[3] = 115;
		((short[])P_5)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[4] ^ 0x2B);
		((short[])P_5)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[5] ^ 0x46);
		((short[])P_5)[6] = 109;
		((short[])P_5)[7] = 65;
		((short[])P_5)[8] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[8] ^ 0x65);
		((short[])P_5)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[9] ^ 0x41);
		((short[])P_5)[10] = 111;
		((short[])P_5)[11] = 114;
		((short[])P_5)[12] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[12] ^ 0x91);
		((short[])P_5)[13] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[13] ^ 0x9C);
		((short[])P_5)[14] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[14] ^ 4);
		((short[])P_5)[15] = 101;
		((short[])P_5)[16] = 108;
		((short[])P_5)[17] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[17] ^ 0x33);
		((short[])P_5)[18] = 32;
		((short[])P_5)[19] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[19] ^ 0xE3);
		((short[])P_5)[20] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[20] ^ 0x8E);
		((short[])P_5)[21] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[21] ^ 0x54);
		((short[])P_5)[22] = 110;
		((short[])P_5)[23] = 111;
		((short[])P_5)[24] = 119;
		((short[])P_5)[25] = 110;
		((short[])P_5)[26] = 32;
		((short[])P_5)[27] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[27] ^ 0x68);
		((short[])P_5)[28] = 111;
		((short[])P_5)[29] = 100;
		((short[])P_5)[30] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[30] ^ 0x63);
		((short[])P_5)[31] = 108;
		((short[])P_5)[32] = 32;
		((short[])P_5)[33] = 105;
		((short[])P_5)[34] = (short)(((byte*)Unsafe.AsPointer(ref IsValidTextFieldHandle.LocalSidGetUserStoreForApplication))[34] ^ 0x99);
		((short[])P_5)[35] = 32;
		P_4.AppendLiteral(new string((char[]?)value));
		P_4.AppendFormatted(P_7);
		object value2 = (obj = new char[20]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[0] ^ 0x8B);
		((short[])P_5)[1] = 32;
		((short[])P_5)[2] = 115;
		((short[])P_5)[3] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[3] ^ 0xFE);
		((short[])P_5)[4] = 105;
		((short[])P_5)[5] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[5] ^ 0x47);
		((short[])P_5)[6] = 99;
		((short[])P_5)[7] = 104;
		((short[])P_5)[8] = 105;
		((short[])P_5)[9] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[9] ^ 0x6A);
		((short[])P_5)[10] = 103;
		((short[])P_5)[11] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[11] ^ 0x4D);
		((short[])P_5)[12] = 116;
		((short[])P_5)[13] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[13] ^ 0x3B);
		((short[])P_5)[14] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[14] ^ 0x26);
		((short[])P_5)[15] = 78;
		((short[])P_5)[16] = 111;
		((short[])P_5)[17] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[17] ^ 0x5F);
		((short[])P_5)[18] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[18] ^ 0x85);
		((short[])P_5)[19] = (short)(((byte*)Unsafe.AsPointer(ref CCMPWCDECLGetDomainID.CommonMusicsetViewAccessControl))[19] ^ 0x95);
		P_4.AppendLiteral(new string((char[]?)value2));
		logger.Warning(P_4.ToStringAndClear());
		STOREASSEMBLYFILEGF sTOREASSEMBLYFILEGF = AssemblyDirectoryPropertyToken[0];
		P_3 = sTOREASSEMBLYFILEGF;
		IndexerGetDelegateCombine();
		SecurityTransparentAttributeApplicationDirectoryMembershipCondition = P_3.Id;
		CBCSponsorInfo = P_3;
		IDispatchImplAttributegetIsNestedPublic = null;
		InlineStringFullVersion = false;
		ReadTimeoutsetDisallowBindingRedirects = false;
		BaseAddressFilePathgetDynamicBase = -1;
		sharedPStateFlagsMuiResourceTypeIdIntEntry();
		Instance logger2 = Melon<Mod>.Logger;
		P_6 = new DefaultInterpolatedStringHandler(39, 2);
		object value3 = (obj = new char[35]);
		P_5 = obj;
		((short[])P_5)[0] = 91;
		((short[])P_5)[1] = 67;
		((short[])P_5)[2] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[2] ^ 0x42);
		((short[])P_5)[3] = 115;
		((short[])P_5)[4] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[4] ^ 0xA);
		((short[])P_5)[5] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[5] ^ 0x73);
		((short[])P_5)[6] = 109;
		((short[])P_5)[7] = 65;
		((short[])P_5)[8] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[8] ^ 0x89);
		((short[])P_5)[9] = 116;
		((short[])P_5)[10] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[10] ^ 0xE7);
		((short[])P_5)[11] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[11] ^ 0xEF);
		((short[])P_5)[12] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[12] ^ 0xDC);
		((short[])P_5)[13] = 111;
		((short[])P_5)[14] = 100;
		((short[])P_5)[15] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[15] ^ 0xB1);
		((short[])P_5)[16] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[16] ^ 0xC);
		((short[])P_5)[17] = 93;
		((short[])P_5)[18] = 32;
		((short[])P_5)[19] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[19] ^ 0x91);
		((short[])P_5)[20] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[20] ^ 0xBB);
		((short[])P_5)[21] = 108;
		((short[])P_5)[22] = 101;
		((short[])P_5)[23] = 99;
		((short[])P_5)[24] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[24] ^ 0x39);
		((short[])P_5)[25] = 101;
		((short[])P_5)[26] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[26] ^ 0x2A);
		((short[])P_5)[27] = 32;
		((short[])P_5)[28] = 109;
		((short[])P_5)[29] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[29] ^ 0x86);
		((short[])P_5)[30] = 100;
		((short[])P_5)[31] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[31] ^ 0xFB);
		((short[])P_5)[32] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[32] ^ 0xA);
		((short[])P_5)[33] = 58;
		((short[])P_5)[34] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[34] ^ 0xE4);
		P_6.AppendLiteral(new string((char[]?)value3));
		P_6.AppendFormatted(P_3.Id);
		object value4 = (obj = new char[3]);
		P_5 = obj;
		((short[])P_5)[0] = 32;
		((short[])P_5)[1] = 45;
		((short[])P_5)[2] = 32;
		P_6.AppendLiteral(new string((char[]?)value4));
		P_6.AppendFormatted(P_3.DisplayName);
		object value5 = (obj = new char[1]);
		P_5 = obj;
		((short[])P_5)[0] = 46;
		P_6.AppendLiteral(new string((char[]?)value5));
		logger2.Msg(P_6.ToStringAndClear());
		P_1 = 0;
	}

	private unsafe static void ObjectAuditRuleContextMarshalException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		string text = P_7.Replace('\\', '/').ToLowerInvariant();
		P_8 = text;
		string text2 = P_8;
		object obj;
		object value = (obj = new char[4]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref getContainerIDDisposition.getErrorBeginChildren))[0] ^ 0x59);
		((short[])P_9)[1] = (short)(((byte*)Unsafe.AsPointer(ref getContainerIDDisposition.getErrorBeginChildren))[1] ^ 0xFE);
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref getContainerIDDisposition.getErrorBeginChildren))[2] ^ 0x87);
		((short[])P_9)[3] = 116;
		int num = ((!text2.EndsWith(new string((char[]?)value))) ? 1 : 0) * 6 + 365;
		P_0 = num;
	}

	private static void HostSecurityManagerLocalizedResources(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		DangerousAddRefSponsorshipTimeout(P_12);
		int num = P_10 + 1;
		P_10 = num;
		int num2 = ((P_10 < P_9.Length) ? 1 : 0) * -6 + 89;
		P_0 = num2;
	}

	private static bool setAttributesActor(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_1 = 0;
		return true;
	}

	private unsafe static Material appendNewLineBlt(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected Obj, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		Material val = P_5;
		float value = Mathf.Clamp01(P_11);
		string[] array = new string[2];
		object obj;
		object value2 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[0] ^ 0x3C);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[2] ^ 0x3D);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[3] ^ 0x81);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[4] ^ 7);
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 104;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref OkLdindR.IAssemblyEnumIsolatedStorageSecurityOptions))[10] ^ 0x6C);
		array[0] = new string((char[]?)value2);
		object value3 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[0] ^ 0xDA);
		((short[])P_3)[1] = 71;
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[3] ^ 0x17);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[4] ^ 0xF5);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = 105;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[7] ^ 0x7A);
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref IsSurrogatePairNeg.VariantProxyTypeName))[10] ^ 0x59);
		array[1] = new string((char[]?)value3);
		getPropertiesGCHandleType(val, value, array);
		ResolveDangerousGetRawExecutionContext(P_5, P_12, P_4);
		P_5.enableInstancing = false;
		P_5.doubleSidedGI = true;
		Material val2 = P_5;
		P_1 = 0;
		return val2;
	}

	private static bool syskindHashProperty(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = ((P_8 == null) ? 1 : 0) * 1 + 287;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void NativeExceptionMissingManifestResourceException(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		int num = ((P_8 != null) ? 1 : 0) * 1 + 446;
		P_0 = num;
	}

	private static bool TokenOriginGetFieldTypeAndNameFromXmlElement(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_1 = 0;
		return false;
	}

	private static bool setMethodNameUnwind(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_0 = 47;
		bool result = default;
		return result;
	}

	private static void NativeBufferTEraToken(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		P_1 = 0;
	}

	private unsafe static void IDeferredDisposableTokenPrimaryGroup(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		P_5 = P_3;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[44]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[0] ^ 0x6A);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[1] ^ 0xBB);
		((short[])P_6)[2] = 117;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[3] ^ 0x1F);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[4] ^ 0x4D);
		((short[])P_6)[5] = 111;
		((short[])P_6)[6] = 109;
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[7] ^ 0x70);
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[8] ^ 0x46);
		((short[])P_6)[9] = 116;
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[10] ^ 0x58);
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[11] ^ 0x14);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[12] ^ 0xF1);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[13] ^ 0x6D);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[14] ^ 0x1E);
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[15] ^ 0xCD);
		((short[])P_6)[16] = 108;
		((short[])P_6)[17] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[17] ^ 0x7E);
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[18] ^ 5);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[19] ^ 0x90);
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[20] ^ 0x24);
		((short[])P_6)[21] = 105;
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[22] ^ 0x12);
		((short[])P_6)[23] = 101;
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[24] ^ 0xBF);
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[25] ^ 0xAE);
		((short[])P_6)[26] = 116;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[27] ^ 0xDF);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[28] ^ 0x17);
		((short[])P_6)[29] = 114;
		((short[])P_6)[30] = 101;
		((short[])P_6)[31] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[31] ^ 0xC6);
		((short[])P_6)[32] = 116;
		((short[])P_6)[33] = 111;
		((short[])P_6)[34] = 114;
		((short[])P_6)[35] = 101;
		((short[])P_6)[36] = 32;
		((short[])P_6)[37] = 101;
		((short[])P_6)[38] = 110;
		((short[])P_6)[39] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[39] ^ 0x38);
		((short[])P_6)[40] = 114;
		((short[])P_6)[41] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[41] ^ 0x34);
		((short[])P_6)[42] = 58;
		((short[])P_6)[43] = (short)(((byte*)Unsafe.AsPointer(ref SequentialLayoutgetDescription.FNonBrowsableTypeAnalysis))[43] ^ 0x62);
		logger.Warning(new string((char[]?)value) + P_5.Message);
		P_1 = 1;
		P_2 = 511;
	}

	private static bool getSerializationFormatterGetEndComSlot(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_1 = 4;
		P_2 = 289;
		bool result = default;
		return result;
	}

	private unsafe static void CreateLinkMissingFieldException(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref FreeNamedDataSlotScheduledConcurrent.PrincipalDebuggableAttribute))[5] ^ 0xBA);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref FreeNamedDataSlotScheduledConcurrent.PrincipalDebuggableAttribute))[6] ^ 6);
		((short[])P_3)[7] = 101;
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 178;
		P_0 = num;
	}

	private unsafe static void IsVolatilesetDayNames(Material material, Material source)
	{
		int num = 159;
		int num2 = 159;
		num2 = 159;
		int num3 = default;
		object obj = default;
		Color val = default;
		string text = default;
		bool flag = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref val, ref text, ref flag, material, source);
		}
		num2 = 159;
	}

	private static void SetPathListISoapXsd(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		int num = ((!P_5) ? 1 : 0) * 9 + 238;
		P_0 = num;
	}

	private static void ReadToEndAsyncdGetDeclaredField(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		P_5.Mapper.UpdatePose();
		P_1 = 5;
		P_2 = 319;
	}

	private static Material RunningFirstTimeAMDesignator(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_5)) ? 1 : 0) * 1 + 200;
		P_0 = num;
		Material result = default;
		return result;
	}

	private unsafe static void CrossMachineCopyright(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[0] ^ 0x2B);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[1] ^ 0x2B);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[2] ^ 0x2D);
		((short[])P_3)[3] = 80;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[4] ^ 0xEE);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[5] ^ 0xC8);
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[7] ^ 0x6B);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[8] ^ 0xC8);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[9] ^ 0x27);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[10] ^ 0x8D);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[11] ^ 0xBF);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref BinderWindowsImpersonationContext.getTryOffsetEvidenceEnumerator))[12] ^ 0xAC);
		P_8.EnableKeyword(new string((char[]?)value));
		P_0 = 237;
	}

	private static void MetadataSectionDependentOSDataNativeRegisterRegister(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		string text = P_6[P_7];
		P_9 = text;
		int num = ((!P_11.HasProperty(P_9)) ? 1 : 0) * 1 + 484;
		P_0 = num;
	}

	private static void errgetCurrencyNegativePattern(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		P_3 = P_7;
		int num = 0;
		P_4 = num;
		P_0 = 460;
	}

	private static bool ControlDomainPolicyGetComSlotForMethodInfo(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator<Material> enumerator = ((Il2CppArrayBase<Material>)(object)P_7.sharedMaterials).GetEnumerator();
		P_8 = enumerator;
		P_0 = 281;
		bool result = default;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> YBLOB(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		int num = ((P_7 is TrailRenderer) ? 1 : 0) * 3 + 410;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static void ArrayWithOffsetReadFromUnderlyingStreamAsyncd(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = (ContextLevelActivatorMemberListType ? 1 : 0) * 1 + 10;
		P_0 = num;
	}

	private unsafe static Color SynchronizedServerContextSinkDuplicateEvidenceAction(Material material, Color fallback, params string[] propertyNames)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int num = 342;
		int num2 = 342;
		num2 = 342;
		Color result = default;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, material, fallback, propertyNames);
		}
		num2 = 342;
		return result;
	}

	private static bool EncodeOIDReverse(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		bool result = P_9;
		P_1 = 0;
		return result;
	}

	private static void ToTupleDebuggingModes(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		int num = ((!P_8.StartsWith(P_4)) ? 1 : 0) * 5 + 366;
		P_0 = num;
	}

	private static Transform DigestValueHasCustomAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		int num = P_3 + 1;
		P_3 = num;
		int num2 = ((P_3 < P_5.childCount) ? 1 : 0) * -5 + 532;
		P_0 = num2;
		Transform result = default;
		return result;
	}

	private static bool KeysOrderedInEachPartitionHasFlushedFinalBlock(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		int num = (AssetsController.IsLoaded ? 1 : 0) * 5 + 34;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void ResolveFieldAbs(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		float num = P_12 * CBCSponsorInfo.ScaleMultiplier;
		P_13 = num;
		P_7.transform.localScale = Vector3.one * P_13;
		P_11.Rebuild();
		P_11.UpdatePose();
		Instance logger = Melon<Mod>.Logger;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 4);
		P_14 = defaultInterpolatedStringHandler;
		object obj;
		object value = (obj = new char[33]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[0] ^ 8);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[1] ^ 0xA6);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[2] ^ 0x48);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[3] ^ 0x6F);
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[5] ^ 0xD8);
		((short[])P_4)[6] = 109;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[7] ^ 0xFD);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[8] ^ 0x7B);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[9] ^ 0x9B);
		((short[])P_4)[10] = 111;
		((short[])P_4)[11] = 114;
		((short[])P_4)[12] = 77;
		((short[])P_4)[13] = 111;
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[14] ^ 0x7E);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[15] ^ 7);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[16] ^ 0x1E);
		((short[])P_4)[17] = 93;
		((short[])P_4)[18] = 32;
		((short[])P_4)[19] = 83;
		((short[])P_4)[20] = 99;
		((short[])P_4)[21] = 97;
		((short[])P_4)[22] = 108;
		((short[])P_4)[23] = 101;
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[24] ^ 0xD6);
		((short[])P_4)[25] = 32;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[26] ^ 0x3D);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[27] ^ 0xE3);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[28] ^ 0xC5);
		((short[])P_4)[29] = 101;
		((short[])P_4)[30] = 108;
		((short[])P_4)[31] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[31] ^ 0xE4);
		((short[])P_4)[32] = 39;
		P_14.AppendLiteral(new string((char[]?)value));
		P_14.AppendFormatted(CBCSponsorInfo.DisplayName);
		object value2 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[0] ^ 0xAC);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[1] ^ 0x64);
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[3] ^ 0x79);
		((short[])P_4)[4] = 117;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[5] ^ 0x55);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[6] ^ 0xBC);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[7] ^ 0x1A);
		((short[])P_4)[8] = 97;
		((short[])P_4)[9] = 116;
		((short[])P_4)[10] = 105;
		((short[])P_4)[11] = 99;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[12] ^ 0xDC);
		P_14.AppendLiteral(new string((char[]?)value2));
		float value3 = P_12;
		object value4 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref MetadataEventKeywords.IMetadataSectionEntrySetIterationContext))[0] ^ 0xD1);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref MetadataEventKeywords.IMetadataSectionEntrySetIterationContext))[1] ^ 0x9A);
		P_14.AppendFormatted(value3, new string((char[]?)value4));
		object value5 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[0] ^ 0x4D);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[1] ^ 0x71);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[2] ^ 0x7D);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[3] ^ 0x4E);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[4] ^ 0x50);
		((short[])P_4)[5] = 116;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[6] ^ 0xFA);
		((short[])P_4)[7] = 112;
		((short[])P_4)[8] = 108;
		((short[])P_4)[9] = 105;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[10] ^ 0xA3);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[11] ^ 0x1A);
		((short[])P_4)[12] = 61;
		P_14.AppendLiteral(new string((char[]?)value5));
		float scaleMultiplier = CBCSponsorInfo.ScaleMultiplier;
		object value6 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = 70;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref PartialTrustVisibilityLevelgetWrapNonExceptionThrows.ICustomAttributeProviderINVOKEPROPERTYPUTREF))[1] ^ 0xFF);
		P_14.AppendFormatted(scaleMultiplier, new string((char[]?)value6));
		object value7 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[0] ^ 0x8F);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[1] ^ 0x5F);
		((short[])P_4)[2] = 102;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[3] ^ 0xCB);
		((short[])P_4)[4] = 110;
		((short[])P_4)[5] = 97;
		((short[])P_4)[6] = 108;
		((short[])P_4)[7] = 61;
		P_14.AppendLiteral(new string((char[]?)value7));
		float value8 = P_13;
		object value9 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getParamTypesRemoveAuditRuleAll.IMuiResourceTypeIdIntEntryDeployment))[0] ^ 0x90);
		((short[])P_4)[1] = 53;
		P_14.AppendFormatted(value8, new string((char[]?)value9));
		object value10 = (obj = new char[1]);
		P_4 = obj;
		((short[])P_4)[0] = 46;
		P_14.AppendLiteral(new string((char[]?)value10));
		logger.Msg(P_14.ToStringAndClear());
		P_1 = 4;
		P_2 = 118;
	}

	private static bool ICustomPropertyProviderSXX(ref int P_0, ref int P_1, ref int P_2)
	{
		bool contextLevelActivatorMemberListType = ContextLevelActivatorMemberListType;
		P_1 = 2;
		return contextLevelActivatorMemberListType;
	}

	private unsafe static void ToBaseCharArrayBind(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[36]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[0] ^ 0xEB);
		((short[])P_7)[1] = 67;
		((short[])P_7)[2] = 117;
		((short[])P_7)[3] = 115;
		((short[])P_7)[4] = 116;
		((short[])P_7)[5] = 111;
		((short[])P_7)[6] = 109;
		((short[])P_7)[7] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[7] ^ 0x1E);
		((short[])P_7)[8] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[8] ^ 0xB8);
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[9] ^ 0x45);
		((short[])P_7)[10] = 111;
		((short[])P_7)[11] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[11] ^ 0x7E);
		((short[])P_7)[12] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[12] ^ 0x35);
		((short[])P_7)[13] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[13] ^ 0x94);
		((short[])P_7)[14] = 100;
		((short[])P_7)[15] = 101;
		((short[])P_7)[16] = 108;
		((short[])P_7)[17] = 93;
		((short[])P_7)[18] = 32;
		((short[])P_7)[19] = 80;
		((short[])P_7)[20] = 114;
		((short[])P_7)[21] = 101;
		((short[])P_7)[22] = 102;
		((short[])P_7)[23] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[23] ^ 0x90);
		((short[])P_7)[24] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[24] ^ 0xE7);
		((short[])P_7)[25] = 32;
		((short[])P_7)[26] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[26] ^ 0xCF);
		((short[])P_7)[27] = 101;
		((short[])P_7)[28] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[28] ^ 0xE7);
		((short[])P_7)[29] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[29] ^ 0x1F);
		((short[])P_7)[30] = 101;
		((short[])P_7)[31] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[31] ^ 0x82);
		((short[])P_7)[32] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[32] ^ 0xC7);
		((short[])P_7)[33] = 114;
		((short[])P_7)[34] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[34] ^ 0xC5);
		((short[])P_7)[35] = (short)(((byte*)Unsafe.AsPointer(ref HaveHourInTypeVariableCountFlag.AllDataFileInfo))[35] ^ 0x10);
		string text = new string((char[]?)value);
		string name = ((Object)P_5).name;
		object value2 = (obj = new char[19]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[0] ^ 0x79);
		((short[])P_7)[1] = 32;
		((short[])P_7)[2] = 104;
		((short[])P_7)[3] = 97;
		((short[])P_7)[4] = 115;
		((short[])P_7)[5] = 32;
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[6] ^ 0x43);
		((short[])P_7)[7] = 111;
		((short[])P_7)[8] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[8] ^ 0xDB);
		((short[])P_7)[9] = 109;
		((short[])P_7)[10] = 97;
		((short[])P_7)[11] = 116;
		((short[])P_7)[12] = 101;
		((short[])P_7)[13] = 114;
		((short[])P_7)[14] = 105;
		((short[])P_7)[15] = 97;
		((short[])P_7)[16] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[16] ^ 0xC8);
		((short[])P_7)[17] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[17] ^ 0x80);
		((short[])P_7)[18] = (short)(((byte*)Unsafe.AsPointer(ref ClientChannelSinkStackgetXmlNsForClrTypeWithAssembly.CompatibleComparerRemotingParameterCachedData))[18] ^ 0x7B);
		logger.Warning(text + name + new string((char[]?)value2));
		P_0 = 437;
	}

	private unsafe static void EXCEPINFOParallelFor()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref SingleGetTotalMemory.GetSwitchNativeObjectSecurity);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 313;
		int num4 = 313;
		num4 = 313;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		int num27 = default;
		BindReferenceToAssemblygetItems bindReferenceToAssemblygetItems = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 732:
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
							num10 = *(int*)(ptr + 184 + num9 * 56 + 40 + num2);
							num11 = *(int*)(ptr + 184 + num9 * 56 + 32 + num2);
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
						int num13 = *(int*)(ptr + 184 + num12 * 56 + 16 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[6] == 1)
								{
									int num16 = (int)array[2];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 80 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 352 + num9 * 80 + 64 + num2);
											num7 = *(int*)(ptr + 352 + num9 * 80 + 48 + num2);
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
										num12 = *(int*)(ptr + 352 + num13 * 80 + 24 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[4];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[7];
									if (num19 != 0 && num19 != 2 && num19 == 1)
									{
										break;
									}
									int num20 = (int)array[2];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 80 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 352 + num9 * 80 + 64 + num2);
											num11 = *(int*)(ptr + 352 + num9 * 80 + 48 + num2);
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
										num13 = *(int*)(ptr + 352 + num12 * 80 + 24 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[4];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 48 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 56 + num2);
									if (4 != num8)
									{
										goto IL_05d8;
									}
									num7 = *(int*)(ptr + num6 + 32 + num2);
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
											num6 = *(int*)(ptr + num6 + 72 + num2);
											continue;
										}
									}
									goto IL_0640;
								}
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_0503;
							IL_05d8:
							if (2 != num8)
							{
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_075f;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[2] + 72 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 56 + num2);
							if (4 != num22)
							{
								goto IL_00a5;
							}
							num14 = *(int*)(ptr + num5 + 32 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[1]))
								{
									num5 = *(int*)(ptr + num5 + 72 + num2);
									continue;
								}
							}
							goto IL_0100;
						}
						goto IL_02bd;
						IL_02bd:
						array = (object[])array[4];
						ex = (Exception)array4[1];
						num23 = (int)array4[5];
						continue;
						IL_0640:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 80 + num2) + 72 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 88 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[6] = 0;
								array4[4] = array;
								array4[1] = ex;
								array4[5] = num15;
								array4[2] = num18;
								array4[7] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + 88 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 32 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 88 + num2);
								array4 = new object[8];
								array4[6] = 0;
								array4[4] = array;
								array4[1] = ex;
								array4[5] = num15;
								array4[2] = num9;
								array4[0] = num18;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 88 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 72 + num2);
						}
						break;
						IL_0100:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 80 + num2) + 72 + num2);
						num15 = (int)array4[5];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 88 + num2);
								ex2 = (Exception)array4[1];
								array = (object[])array[4];
								array5 = new object[8];
								array5[6] = 0;
								array5[4] = array;
								array5[1] = array4[1];
								array5[5] = (int)array4[5];
								array5[2] = num13;
								array5[7] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + 88 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 32 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 88 + num2);
								array = (object[])array[4];
								array5 = new object[8];
								array5[6] = 0;
								array5[4] = array;
								array5[1] = array4[1];
								array5[5] = (int)array4[5];
								array5[2] = num19;
								array5[0] = num13;
								array5[7] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 88 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 72 + num2);
						}
						break;
						IL_075f:
						num24 = *(int*)(ptr + num6 + 24 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[6] = 0;
						array4[4] = array;
						array4[1] = ex;
						array4[5] = num15;
						array4[2] = num6;
						array4[7] = 1;
						array = array4;
						num3 = *(int*)(ptr + num6 + 24 + num2);
						break;
						IL_0503:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 32 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 72 + num2);
						}
						num18 = *(int*)(ptr + num12 + 88 + num2);
						array4 = new object[8];
						array4[6] = 0;
						array4[4] = array;
						array4[1] = ex;
						array4[5] = num15;
						array4[2] = -1;
						array4[0] = -1;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + 88 + num2);
						break;
						IL_00a5:
						if (2 != num22)
						{
							goto IL_02bd;
						}
						num6 = *(int*)(ptr + num5 + 24 + num2);
						ex2 = (Exception)array4[1];
						array = (object[])array[4];
						array5 = new object[8];
						array5[6] = 0;
						array5[4] = array;
						array5[1] = array4[1];
						array5[5] = (int)array4[5];
						array5[2] = num5;
						array5[7] = 1;
						array = array5;
						num3 = *(int*)(ptr + num5 + 24 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 313;
						return;
					case 5:
					{
						num4 = 313;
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
							num7 = *(int*)(ptr + 184 + num6 * 56 + 40 + num2);
							num8 = *(int*)(ptr + 184 + num6 * 56 + 32 + num2);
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
						int num19 = *(int*)(ptr + 184 + num15 * 56 + 16 + num2);
						int num13 = num19;
						num8 = num28;
						num7 = 0;
						num6 = 2;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 184 + num5 * 56 + 40 + num2);
							num22 = *(int*)(ptr + 184 + num5 * 56 + 32 + num2);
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
						int num9 = *(int*)(ptr + 184 + num15 * 56 + 16 + num2);
						num19 = num9;
						num22 = num28;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 352 + num6 * 80 + 64 + num2);
							num8 = *(int*)(ptr + 352 + num6 * 80 + 48 + num2);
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
						int num10 = *(int*)(ptr + 352 + num15 * 80 + 24 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[6] != 1)
							{
								int num29 = (int)array[2];
								int num30;
								if (num13 == -1)
								{
									num30 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 80 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 352 + num6 * 80 + 64 + num2);
										num14 = *(int*)(ptr + 352 + num6 * 80 + 48 + num2);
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
									num15 = *(int*)(ptr + 352 + num10 * 80 + 24 + num2);
									num30 = num15;
								}
								if (num29 == num30)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 72 + num2);
											continue;
										}
										goto IL_0a16;
									}
									num3 = num28;
									break;
								}
								if ((int)array[2] == num9)
								{
									num3 = num28;
									break;
								}
								array = (object[])array[4];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 72 + num2);
									continue;
								}
								goto IL_0ae1;
							}
							num3 = num28;
							break;
							IL_0a16:
							num10 = *(int*)(ptr + num13 + 32 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 88 + num2);
								object[] array4 = new object[8];
								array4[6] = 1;
								array4[4] = array;
								array4[3] = num28;
								array4[2] = num10;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num10 + 88 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 72 + num2);
							continue;
							IL_0ae1:
							num14 = *(int*)(ptr + num13 + 32 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 88 + num2);
								object[] array4 = new object[8];
								array4[6] = 1;
								array4[4] = array;
								array4[3] = num28;
								array4[2] = num14;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num14 + 88 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 72 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref num27, ref bindReferenceToAssemblygetItems, ref ex3, ref defaultInterpolatedStringHandler, ref obj3);
						break;
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 732;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static List<getEncodedEnumTypeWaitCallback> TraceSynchronousWorkCompletionPARAMFLAGFRETVAL(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -7 + 415;
		P_0 = num2;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static void BeginGetResponseUnicodeClass(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Material val = P_13.LoadAsset<Material>(P_7);
		P_10 = val;
		int num = ((!((Object)(object)P_10 == (Object)null)) ? 1 : 0) * 1 + 368;
		P_0 = num;
	}

	private static void EventSourceAttributeChangePermissions(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Renderer val = P_3[P_4];
		P_5 = val;
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 6 + 431;
		P_0 = num;
	}

	private static Material ThisAssemblyManifestPath(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_10 != (Object)null)) ? 1 : 0) * 1 + 213;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void mreadOnlySystemTimeZonesgetNumberDecimalSeparator(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		BindReferenceToAssemblygetItems bindReferenceToAssemblygetItems = LargestWindowHeightGetInvalidFileNameChars[P_4];
		P_5 = bindReferenceToAssemblygetItems;
		int num = (DefaultKeySetReleaseTypeAttr(P_5) ? 1 : 0) * 1 + 315;
		P_0 = num;
	}

	private static string GetTypeTokenIsNaN(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		string name = ((Object)P_5).name;
		object obj;
		object value = (obj = new char[1]);
		P_3 = obj;
		((short[])P_3)[0] = 47;
		string text = name + new string((char[]?)value) + P_4;
		P_4 = text;
		Transform parent = P_5.parent;
		P_5 = parent;
		int num = (((Object)(object)P_5 != (Object)null) ? 1 : 0) * -2 + 550;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void IsNullTokengetManifestModule(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_6.HasProperty(P_5)) ? 1 : 0) * 1 + 449;
		P_0 = num;
	}

	private unsafe static bool IPropertyValueGREGORIANARABIC(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Material P_4)
	{
		string name = ((Object)P_4.shader).name;
		object obj;
		object value = (obj = new char[26]);
		P_3 = obj;
		((short[])P_3)[0] = 72;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[1] ^ 8);
		((short[])P_3)[2] = 100;
		((short[])P_3)[3] = 100;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[4] ^ 0x31);
		((short[])P_3)[5] = 110;
		((short[])P_3)[6] = 47;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[7] ^ 0xF8);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[8] ^ 0x16);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[9] ^ 0xA2);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[10] ^ 0xDC);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[11] ^ 0x9D);
		((short[])P_3)[12] = 110;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[13] ^ 0x91);
		((short[])P_3)[14] = 108;
		((short[])P_3)[15] = 69;
		((short[])P_3)[16] = 114;
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[17] ^ 0xC3);
		((short[])P_3)[18] = 111;
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[19] ^ 0x96);
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[20] ^ 0x3B);
		((short[])P_3)[21] = 104;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[22] ^ 0x58);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[23] ^ 0xB3);
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref rgvargSingleArray.EndGetResponseGetFieldDefProps))[24] ^ 0xE6);
		((short[])P_3)[25] = 114;
		bool result = !string.Equals(name, new string((char[]?)value), StringComparison.OrdinalIgnoreCase);
		P_1 = 0;
		return result;
	}

	private static void GetGenericMethodDefinitionSetLastAccessTimeUtc(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		int num = P_10 + 1;
		P_10 = num;
		int num2 = ((P_10 < P_9.Length) ? 1 : 0) * -6 + 89;
		P_0 = num2;
	}

	private static void MultiBytesetStripAfterObfuscation(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		IteratorOfTToIteratorAdapterGetDeclaredProperty();
		ContractPublicPropertyNameAttributePropSet();
		EXCEPINFOParallelFor();
		P_1 = 0;
	}

	private static void TaskToApmGetComponentPayloadPath(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5, ref DefaultInterpolatedStringHandler P_6, int P_7)
	{
		STOREASSEMBLYFILEGF sTOREASSEMBLYFILEGF = setUserQuotaClientSponsor(P_7);
		P_3 = sTOREASSEMBLYFILEGF;
		int num = ((P_3 != null) ? 1 : 0) * 1 + 20;
		P_0 = num;
	}

	private static Material XboxsetCalendar(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		P_1 = 0;
		return P_7;
	}

	private static void SetErrorgetIsString(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = (ContextLevelActivatorMemberListType ? 1 : 0) * 2 + 6;
		P_0 = num;
	}

	private static Transform GetArrayFilterNameIgnoreCase(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		P_1 = 0;
		return null;
	}

	private static void LunisolarCalendarGetHostEnumerator(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		P_5.Renderer.enabled = P_7 && P_5.WasEnabled;
		int num = (P_4.MoveNext() ? 1 : 0) * -4 + 424;
		P_0 = num;
	}

	private unsafe static float ParallelForReplicatingTaskProtectedResources(Material material, float fallback, params string[] propertyNames)
	{
		int num = 350;
		int num2 = 350;
		num2 = 350;
		float result = default;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, material, fallback, propertyNames);
		}
		num2 = 350;
		return result;
	}

	private static Transform getLocalSignatureMetadataTokenIFieldInfo(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		int num = ((P_5 < P_4.Length) ? 1 : 0) * -5 + 544;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static float getSaltArgArrayPlusOffTooSmall(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		P_3 = P_8;
		int num = 0;
		P_4 = num;
		P_0 = 356;
		float result = default;
		return result;
	}

	private static bool setPercentSymbolNotSupportedSortedListNestedWrite(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		AssetsController.Initialize();
		P_1 = 4;
		P_2 = 36;
		bool result = default;
		return result;
	}

	private static void ReadAllBytesIsControl(ref int P_0, ref int P_1, ref int P_2, ref object P_3, string P_4)
	{
		P_1 = 0;
	}

	private static string BufferHeightDsaKeyValue(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -6 + 66;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void GetMaxByteCountSystemCollectionsConcurrentProducerConsumerCollectionDebugView(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int customActorModelModel = CGUI.GetCustomActorModelModel();
		P_3 = customActorModelModel;
		int num = ((P_3 == SecurityTransparentAttributeApplicationDirectoryMembershipCondition) ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	private unsafe static Material UnknownValueDebugMessage(Material prefabMaterial)
	{
		int num = 138;
		int num2 = 138;
		num2 = 138;
		Material result = default;
		int num3 = default;
		Material val = default;
		object obj = default;
		Texture val2 = default;
		Texture val3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref val, ref obj, ref val2, ref val3, prefabMaterial);
		}
		num2 = 138;
		return result;
	}

	private unsafe static void IsHomogenousgetLocalType()
	{
		int num = 28;
		int num2 = 28;
		num2 = 28;
		int num3 = default;
		Scene val = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Scene, ref DefaultInterpolatedStringHandler, ref object, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref val, ref defaultInterpolatedStringHandler, ref obj);
		}
		num2 = 28;
	}

	private static STOREASSEMBLYFILEGF COMServerEntryAlreadyInstalled(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		STOREASSEMBLYFILEGF sTOREASSEMBLYFILEGF = P_3[P_4];
		P_5 = sTOREASSEMBLYFILEGF;
		int num = (((P_5.Id == P_6) ? 1 : 0) + -1) * -1 * 1 + 24;
		P_0 = num;
		STOREASSEMBLYFILEGF result = default;
		return result;
	}

	private static void MediaStopCanSkipCSEvaluation(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = LargestWindowHeightGetInvalidFileNameChars.Count - 1;
		P_3 = num;
		P_0 = 500;
	}

	private static void GetTimeOfLastChangeQueryValues(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		int num = (float.IsInfinity(P_12) ? 1 : 0) * 1 + 114;
		P_0 = num;
	}

	private static string getResourceTypeManifestResourcesDependencyCLRIReferenceImpl(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		P_4.Append(P_3[P_5]);
		int num = P_5 + 1;
		P_5 = num;
		P_0 = 401;
		string result = default;
		return result;
	}

	private static bool GetFileNameMicrosoftTelemetry(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -13 + 291;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private static void MemberCountRecordDelayedFixup(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Animator val = P_9[P_10];
		P_11 = val;
		int num = ((!HourPInvokeMap(P_11)) ? 1 : 0) * 3 + 84;
		P_0 = num;
	}

	private static void TypeDependencyAttributeAllowExponent(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 1 + 376;
		P_0 = num;
	}

	private static bool HasSameLocalValuesetwSession(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_1 = 3;
		bool result = default;
		return result;
	}

	private static Color getIsPropertySafeHeapHandleCache(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 349;
		P_0 = num;
		Color result = default;
		return result;
	}

	private static void ByteAssemblyKeyFileAttribute(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 452;
		P_0 = num2;
	}

	private static Texture StringBuildergetCharCapacity(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		P_3 = P_8;
		int num = 0;
		P_4 = num;
		P_0 = 340;
		Texture result = default;
		return result;
	}

	private static List<Material> OffsetAndRuleExport(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		((Component)P_8).gameObject.SetActive(true);
		P_8.enabled = true;
		P_8.forceRenderingOff = false;
		P_8.allowOcclusionWhenDynamic = false;
		P_8.shadowCastingMode = (ShadowCastingMode)1;
		P_8.receiveShadows = true;
		P_8.lightProbeUsage = (LightProbeUsage)1;
		P_8.reflectionProbeUsage = (ReflectionProbeUsage)1;
		Renderer val = P_8;
		SkinnedMeshRenderer val2 = (SkinnedMeshRenderer)((val is SkinnedMeshRenderer) ? val : null);
		P_9 = val2;
		int num = (((int)P_9 == 0) ? 1 : 0) * 1 + 127;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static void EndInvokegetConstructorArguments(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		P_4.a = 1f;
		Color color = P_4;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[0] ^ 0x34);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[5] ^ 0x84);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[6] ^ 0xA6);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ShortTimePatternsetParameters.ShortInlineIIsValueFaulted))[7] ^ 0x9A);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = 114;
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[0] ^ 0xC0);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[1] ^ 0x72);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[2] ^ 6);
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref PolicyStatementAttributegetMetadataToken.getIsAttachedGetIntArray))[4] ^ 0xD4);
		((short[])P_3)[5] = 114;
		array[1] = new string((char[]?)value2);
		LazyCancellationSEPLocalTimeMark(P_7, color, array);
		int num = ((P_8 != null) ? 1 : 0) * 1 + 166;
		P_0 = num;
	}

	private unsafe static Material MetadataSectionRequestedExecutionLevelCustomErrorsMode(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected Obj, but got Unknown
		//IL_03a6: Expected Obj, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected Obj, but got Unknown
		Material val = P_5;
		Texture val2 = P_8;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[0] ^ 0x5A);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[1] ^ 0x87);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[2] ^ 0xFC);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[3] ^ 0x75);
		((short[])P_3)[4] = 107;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[5] ^ 0x67);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getIsFullyTrustedAssemblyLoadEventArgs.EnableJITcompileTrackingFeature))[7] ^ 0x4B);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[0] ^ 0xF);
		((short[])P_3)[1] = 77;
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[3] ^ 0x73);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[4] ^ 0x8A);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[5] ^ 0xBB);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[6] ^ 0xFD);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[7] ^ 0x2A);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[8] ^ 0xDA);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[9] ^ 0x8D);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[10] ^ 0xF2);
		((short[])P_3)[11] = 111;
		((short[])P_3)[12] = 115;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[13] ^ 0xC9);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[14] ^ 0x99);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[15] ^ 0x6F);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref NoRootDirectoryForegroundGreen.DenyOnlyPrimaryGroupSidCallvirt))[16] ^ 0xF8);
		array[1] = new string((char[]?)value2);
		IsSuffixopAddition(val, val2, array);
		int num = ((!((Object)(object)P_9 != (Object)null)) ? 1 : 0) * 1 + 211;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void AddOtherMethodIsMethodDef(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		P_3 = P_11;
		int num = 0;
		P_4 = num;
		P_0 = 438;
	}

	private static bool scodeIteratorOfTToIteratorAdapter(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		ReadTimeoutsetDisallowBindingRedirects = false;
		AssetBundle bundle = AssetsController.GetBundle();
		P_8 = bundle;
		int num = ((!((Object)(object)P_8 == (Object)null)) ? 1 : 0) * 1 + 40;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void getDescriptionLayoutMask(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getAddressKindGetManifestResourceNames.ServerObjectTerminatorSinkGetTimeSpanArray))[4] ^ 0x15);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = 99;
		((short[])P_3)[7] = 101;
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 248;
		P_0 = num;
	}

	private static void CurrentIntoBufferDateEnd(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		int num = ((P_6 != null) ? 1 : 0) * 1 + 417;
		P_0 = num;
	}

	private static string ReadSingleStringComparer(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -6 + 66;
		P_0 = num2;
		string result = default;
		return result;
	}

	private static void setDateTimeFormatgetIsSet(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		int num = ((P_7 < 0) ? 1 : 0) * 1 + 503;
		P_0 = num;
	}

	private unsafe static void getNumberFormatgetLastWriteTimeUtc(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CultureListValidPerform.FUNCFLAGFNONBROWSABLEsetParamValues))[0] ^ 0xF3);
		((short[])P_3)[1] = 121;
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = 95;
		((short[])P_3)[4] = 104;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CultureListValidPerform.FUNCFLAGFNONBROWSABLEsetParamValues))[5] ^ 0x21);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 1 + 175;
		P_0 = num;
	}

	private unsafe static string DateTimeTokenFilterTypeName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		object obj;
		object value = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ArgIteratorIA.DeploymentIdBinaryObjectWithMapTyped))[0] ^ 0x16);
		((short[])P_3)[1] = 110;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 108;
		((short[])P_3)[4] = 108;
		((short[])P_3)[5] = 62;
		string result = new string((char[]?)value);
		P_1 = 0;
		return result;
	}

	private static bool getCurrentTimeZoneDNd(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 1 + 91;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void getIdentitygetOrder(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		P_1 = 1;
		P_2 = 511;
	}

	private unsafe static void GetDateTimeFormatsXmlElement(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004e: Expected Obj, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		getIsGuestCMSFILEHASHALGORITHM(P_6, restore: false);
		LargestWindowHeightGetInvalidFileNameChars.Add(new BindReferenceToAssemblygetItems(P_18, P_5, P_6, P_7, P_11, P_10));
		Instance logger = Melon<Mod>.Logger;
		P_17 = new DefaultInterpolatedStringHandler(93, 5);
		object obj;
		object value = (obj = new char[49]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[1] ^ 0x67);
		((short[])P_4)[2] = 117;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[3] ^ 0x38);
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[5] ^ 0xF4);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[6] ^ 0x88);
		((short[])P_4)[7] = 65;
		((short[])P_4)[8] = 99;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[9] ^ 0xA1);
		((short[])P_4)[10] = 111;
		((short[])P_4)[11] = 114;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[12] ^ 0x85);
		((short[])P_4)[13] = 111;
		((short[])P_4)[14] = 100;
		((short[])P_4)[15] = 101;
		((short[])P_4)[16] = 108;
		((short[])P_4)[17] = 93;
		((short[])P_4)[18] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[18] ^ 0xD2);
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[19] ^ 0x8A);
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[20] ^ 0xA0);
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[21] ^ 0xEC);
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[22] ^ 0x3B);
		((short[])P_4)[23] = 97;
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[24] ^ 0x2F);
		((short[])P_4)[25] = 101;
		((short[])P_4)[26] = 100;
		((short[])P_4)[27] = 32;
		((short[])P_4)[28] = 111;
		((short[])P_4)[29] = 114;
		((short[])P_4)[30] = 105;
		((short[])P_4)[31] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[31] ^ 0x9C);
		((short[])P_4)[32] = 105;
		((short[])P_4)[33] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[33] ^ 0x6D);
		((short[])P_4)[34] = 97;
		((short[])P_4)[35] = 108;
		((short[])P_4)[36] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[36] ^ 0x58);
		((short[])P_4)[37] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[37] ^ 0xD3);
		((short[])P_4)[38] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[38] ^ 0x5E);
		((short[])P_4)[39] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[39] ^ 0x90);
		((short[])P_4)[40] = 101;
		((short[])P_4)[41] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[41] ^ 0x7D);
		((short[])P_4)[42] = 32;
		((short[])P_4)[43] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[43] ^ 0x56);
		((short[])P_4)[44] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[44] ^ 0x3F);
		((short[])P_4)[45] = 116;
		((short[])P_4)[46] = (short)(((byte*)Unsafe.AsPointer(ref CharSizeMuiResourceTypeIdStringEntry.setControlPrincipalCheckSubTreeReadPermission))[46] ^ 0x9A);
		((short[])P_4)[47] = 32;
		((short[])P_4)[48] = 39;
		P_17.AppendLiteral(new string((char[]?)value));
		P_17.AppendFormatted(CBCSponsorInfo.DisplayName);
		object value2 = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = 39;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetEtwSessionPropertiesToTest.EndEntitysetApplicationEvidence))[1] ^ 0xCB);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetEtwSessionPropertiesToTest.EndEntitysetApplicationEvidence))[2] ^ 0xC6);
		((short[])P_4)[3] = 116;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetEtwSessionPropertiesToTest.EndEntitysetApplicationEvidence))[4] ^ 3);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetEtwSessionPropertiesToTest.EndEntitysetApplicationEvidence))[5] ^ 0x4E);
		P_17.AppendLiteral(new string((char[]?)value2));
		P_17.AppendFormatted(CspKeyContainerInfoJava(P_18));
		object value3 = (obj = new char[21]);
		P_4 = obj;
		((short[])P_4)[0] = 39;
		((short[])P_4)[1] = 46;
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[3] ^ 0x39);
		((short[])P_4)[4] = 114;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[5] ^ 0xCE);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[6] ^ 0x7F);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[7] ^ 0x19);
		((short[])P_4)[8] = 110;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[9] ^ 0x17);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[10] ^ 0xE3);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[11] ^ 0xD1);
		((short[])P_4)[12] = 101;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[13] ^ 0x9E);
		((short[])P_4)[14] = 100;
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[15] ^ 0x36);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[16] ^ 0xE4);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[17] ^ 0x1F);
		((short[])P_4)[18] = 114;
		((short[])P_4)[19] = 115;
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref ParallelOptionssetPadding.FailureGetDocument))[20] ^ 0x1F);
		P_17.AppendLiteral(new string((char[]?)value3));
		P_17.AppendFormatted(P_6.Count);
		object value4 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = 44;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[1] ^ 0xE5);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[2] ^ 0x86);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[3] ^ 0xDB);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[4] ^ 0x75);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[5] ^ 0x17);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref CookiePathObjectFlags.DSAFileSystemRights))[6] ^ 0x51);
		((short[])P_4)[7] = 61;
		P_17.AppendLiteral(new string((char[]?)value4));
		P_17.AppendFormatted(P_11.LinkCount);
		object value5 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref FHiddengetMinutes.BuiltinPerformanceMonitoringUsersSidIsFixedDateRule))[0] ^ 0xFF);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref FHiddengetMinutes.BuiltinPerformanceMonitoringUsersSidIsFixedDateRule))[1] ^ 0xE5);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref FHiddengetMinutes.BuiltinPerformanceMonitoringUsersSidIsFixedDateRule))[2] ^ 0xAA);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref FHiddengetMinutes.BuiltinPerformanceMonitoringUsersSidIsFixedDateRule))[3] ^ 0x11);
		((short[])P_4)[4] = 97;
		((short[])P_4)[5] = 108;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref FHiddengetMinutes.BuiltinPerformanceMonitoringUsersSidIsFixedDateRule))[6] ^ 0xE8);
		((short[])P_4)[7] = 61;
		P_17.AppendLiteral(new string((char[]?)value5));
		float x = P_7.transform.localScale.x;
		object value6 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref NoFlagsGetMinThreads.actionWaitOrTimerCallback))[0] ^ 0x3C);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref NoFlagsGetMinThreads.actionWaitOrTimerCallback))[1] ^ 0xDC);
		P_17.AppendFormatted(x, new string((char[]?)value6));
		object value7 = (obj = new char[1]);
		P_4 = obj;
		((short[])P_4)[0] = 46;
		P_17.AppendLiteral(new string((char[]?)value7));
		logger.Msg(P_17.ToStringAndClear());
		P_1 = 0;
	}

	private static Color SpinWaitGenericMethod(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Color P_7, string[] P_8)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!((Object)(object)P_6 == (Object)null)) ? 1 : 0) * 1 + 343;
		P_0 = num;
		Color result = default;
		return result;
	}

	private static void ILCallback(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		int num = (string.IsNullOrEmpty(P_4) ? 1 : 0) * 1 + 381;
		P_0 = num;
	}

	private static string setSelfAffectingThreadingIMPLTYPEFLAGS(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		string result = P_4;
		P_1 = 0;
		return result;
	}

	private static Transform getExtensionLegalBlockSizes(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Transform val = P_4;
		P_1 = 0;
		return val;
	}

	private unsafe static void IsCompatibilitySwitchSetHash(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Expected Obj, but got Unknown
		Material val = P_6[P_8];
		P_9 = val;
		Instance logger = Melon<Mod>.Logger;
		P_10 = new DefaultInterpolatedStringHandler(90, 5);
		object obj;
		object value = (obj = new char[45]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[0] ^ 0xE3);
		((short[])P_7)[1] = 67;
		((short[])P_7)[2] = 117;
		((short[])P_7)[3] = 115;
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[4] ^ 0xE7);
		((short[])P_7)[5] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[5] ^ 0x96);
		((short[])P_7)[6] = 109;
		((short[])P_7)[7] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[7] ^ 0x5D);
		((short[])P_7)[8] = 99;
		((short[])P_7)[9] = 116;
		((short[])P_7)[10] = 111;
		((short[])P_7)[11] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[11] ^ 0xDF);
		((short[])P_7)[12] = 77;
		((short[])P_7)[13] = 111;
		((short[])P_7)[14] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[14] ^ 0xC4);
		((short[])P_7)[15] = 101;
		((short[])P_7)[16] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[16] ^ 0x40);
		((short[])P_7)[17] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[17] ^ 0x14);
		((short[])P_7)[18] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[18] ^ 0xC7);
		((short[])P_7)[19] = 80;
		((short[])P_7)[20] = 114;
		((short[])P_7)[21] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[21] ^ 0x84);
		((short[])P_7)[22] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[22] ^ 0xA7);
		((short[])P_7)[23] = 97;
		((short[])P_7)[24] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[24] ^ 0x2B);
		((short[])P_7)[25] = 32;
		((short[])P_7)[26] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[26] ^ 0x1D);
		((short[])P_7)[27] = 105;
		((short[])P_7)[28] = 110;
		((short[])P_7)[29] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[29] ^ 0x5B);
		((short[])P_7)[30] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[30] ^ 0xF7);
		((short[])P_7)[31] = 110;
		((short[])P_7)[32] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[32] ^ 0x81);
		((short[])P_7)[33] = 58;
		((short[])P_7)[34] = 32;
		((short[])P_7)[35] = 114;
		((short[])P_7)[36] = 101;
		((short[])P_7)[37] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[37] ^ 0xF5);
		((short[])P_7)[38] = 100;
		((short[])P_7)[39] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[39] ^ 0x50);
		((short[])P_7)[40] = 114;
		((short[])P_7)[41] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeResize.getInnerExceptionGetObject))[41] ^ 0xC);
		((short[])P_7)[42] = 114;
		((short[])P_7)[43] = 61;
		((short[])P_7)[44] = 39;
		P_10.AppendLiteral(new string((char[]?)value));
		P_10.AppendFormatted(((Object)P_5).name);
		object value2 = (obj = new char[8]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[0] ^ 0xFE);
		((short[])P_7)[1] = 44;
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[2] ^ 0xBC);
		((short[])P_7)[3] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[3] ^ 0x55);
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[4] ^ 0x71);
		((short[])P_7)[5] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[5] ^ 0x27);
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[6] ^ 0xD7);
		((short[])P_7)[7] = (short)(((byte*)Unsafe.AsPointer(ref CryptoKeyAuditRuleINVOCATIONFLAGSCONSTRUCTORINVOKE.StringMakerAceFlags))[7] ^ 0xC7);
		P_10.AppendLiteral(new string((char[]?)value2));
		P_10.AppendFormatted(P_8);
		object value3 = (obj = new char[12]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref LdelemaWellKnownGroup.etwSessionFileSystemEnumerableIterator))[0] ^ 0x5E);
		((short[])P_7)[1] = 32;
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref LdelemaWellKnownGroup.etwSessionFileSystemEnumerableIterator))[2] ^ 0x6E);
		((short[])P_7)[3] = 97;
		((short[])P_7)[4] = 116;
		((short[])P_7)[5] = 101;
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref LdelemaWellKnownGroup.etwSessionFileSystemEnumerableIterator))[6] ^ 0x8B);
		((short[])P_7)[7] = 105;
		((short[])P_7)[8] = 97;
		((short[])P_7)[9] = 108;
		((short[])P_7)[10] = (short)(((byte*)Unsafe.AsPointer(ref LdelemaWellKnownGroup.etwSessionFileSystemEnumerableIterator))[10] ^ 0xA2);
		((short[])P_7)[11] = (short)(((byte*)Unsafe.AsPointer(ref LdelemaWellKnownGroup.etwSessionFileSystemEnumerableIterator))[11] ^ 0xD7);
		P_10.AppendLiteral(new string((char[]?)value3));
		object obj2 = (((int)P_9 != 0) ? ((Object)P_9).name : null);
		if (obj2 == null)
		{
			object value4 = (obj = new char[4]);
			P_7 = obj;
			((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref MACTripleDESVarpop.getCurrencyGroupSeparatorNeutralCultures))[0] ^ 0x1C);
			((short[])P_7)[1] = 117;
			((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref MACTripleDESVarpop.getCurrencyGroupSeparatorNeutralCultures))[2] ^ 0xCF);
			((short[])P_7)[3] = (short)(((byte*)Unsafe.AsPointer(ref MACTripleDESVarpop.getCurrencyGroupSeparatorNeutralCultures))[3] ^ 0xEC);
			obj2 = new string((char[]?)value4);
		}
		P_10.AppendFormatted((string?)obj2);
		object value5 = (obj = new char[11]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[0] ^ 0x25);
		((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[1] ^ 0x2F);
		((short[])P_7)[2] = 32;
		((short[])P_7)[3] = 115;
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[4] ^ 0xDA);
		((short[])P_7)[5] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[5] ^ 0xF3);
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[6] ^ 1);
		((short[])P_7)[7] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[7] ^ 0xB4);
		((short[])P_7)[8] = 114;
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[9] ^ 0x53);
		((short[])P_7)[10] = (short)(((byte*)Unsafe.AsPointer(ref EnvironmentPermissionTypedByRef.setDescriptionCreatorsSecurityInfo))[10] ^ 0xD7);
		P_10.AppendLiteral(new string((char[]?)value5));
		object obj3;
		if ((int)P_9 == 0)
		{
			obj3 = null;
		}
		else
		{
			Shader shader = P_9.shader;
			obj3 = ((shader != null) ? ((Object)shader).name : null);
		}
		if (obj3 == null)
		{
			object value6 = (obj = new char[4]);
			P_7 = obj;
			((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref KeyInfoElementTYPEFLAGFAGGREGATABLE.ParsingInfoVTVARIANT))[0] ^ 0x4F);
			((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref KeyInfoElementTYPEFLAGFAGGREGATABLE.ParsingInfoVTVARIANT))[1] ^ 0xFE);
			((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref KeyInfoElementTYPEFLAGFAGGREGATABLE.ParsingInfoVTVARIANT))[2] ^ 0x1E);
			((short[])P_7)[3] = 108;
			obj3 = new string((char[]?)value6);
		}
		P_10.AppendFormatted((string?)obj3);
		object value7 = (obj = new char[12]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref ProcessIDProjection.GetSexagenaryYeargetOpcode))[0] ^ 0xB7);
		((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref ProcessIDProjection.GetSexagenaryYeargetOpcode))[1] ^ 0xD1);
		((short[])P_7)[2] = 32;
		((short[])P_7)[3] = 98;
		((short[])P_7)[4] = 97;
		((short[])P_7)[5] = 115;
		((short[])P_7)[6] = (short)(((byte*)Unsafe.AsPointer(ref ProcessIDProjection.GetSexagenaryYeargetOpcode))[6] ^ 0xA4);
		((short[])P_7)[7] = 77;
		((short[])P_7)[8] = 97;
		((short[])P_7)[9] = 112;
		((short[])P_7)[10] = 61;
		((short[])P_7)[11] = 39;
		P_10.AppendLiteral(new string((char[]?)value7));
		P_10.AppendFormatted(ReadDataBinderState(P_9));
		object value8 = (obj = new char[2]);
		P_7 = obj;
		((short[])P_7)[0] = 39;
		((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref NormalGetHRForLastWinError.getRemoveMethodBodyEnd))[1] ^ 0x5D);
		P_10.AppendLiteral(new string((char[]?)value8));
		logger.Msg(P_10.ToStringAndClear());
		int num = P_8 + 1;
		P_8 = num;
		int num2 = ((P_8 < P_6.Length) ? 1 : 0) * -2 + 437;
		P_0 = num2;
	}

	private static Shader DynamicPartitionEnumeratorForIndexRangeAbstractDefinitionIdentity(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		int num = (P_8.MoveNext() ? 1 : 0) * -3 + 263;
		P_0 = num;
		Shader result = default;
		return result;
	}

	private static Material ResolveRefCMSASSEMBLYREFERENCEFLAG(ref int P_0, ref int P_1, ref int P_2, Material P_3)
	{
		Material result = DangerousGetRawExecutionContextNullSid(((Object)P_3).name);
		P_1 = 0;
		return result;
	}

	private static bool ChannelPrioritysetExclude(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		Renderer[] array = Il2CppArrayBase<Renderer>.op_Implicit(P_10.GetComponentsInChildren<Renderer>(true));
		P_4 = array;
		int num = ((P_4 == null) ? 1 : 0) * 1 + 275;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void EvidenceObjectQueueDebugView(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref FamANDAssemVTUI.TokenRestrictedSidsTimerQueue))[3] ^ 0xFE);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref FamANDAssemVTUI.TokenRestrictedSidsTimerQueue))[4] ^ 0xDE);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref FamANDAssemVTUI.TokenRestrictedSidsTimerQueue))[6] ^ 0xC1);
		((short[])P_3)[7] = 101;
		P_7.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[0] ^ 0x6A);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[3] ^ 0x30);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[4] ^ 0xA2);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[5] ^ 0x30);
		((short[])P_3)[6] = 101;
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 189;
		P_0 = num;
	}

	private static float IIDENTITYAUTHORITYDOESDEFINITIONMATCHREFERENCEFLAGSHeaderName(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 357;
		P_0 = num;
		float result = default;
		return result;
	}

	private static List<Material> AssemblyIsolationByUsergetIsInvalid(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		P_8.sharedMaterials = Il2CppReferenceArray<Material>.op_Implicit(P_12);
		int num = P_7 + 1;
		P_7 = num;
		int num2 = ((P_7 < P_6.Length) ? 1 : 0) * -12 + 137;
		P_0 = num2;
		List<Material> result = default;
		return result;
	}

	private unsafe static void LogMessageAddClassAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[1] ^ 0xD5);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[2] ^ 0xE4);
		((short[])P_3)[3] = 99;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[4] ^ 0xCF);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref InsertLineBreaksFaultCode.OpenPunctuationgetmessage))[5] ^ 0x74);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 191;
		P_0 = num;
	}

	private static void MulticastNotSupportedExceptionVariantBool(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		int num = ((P_7 != null) ? 1 : 0) * 1 + 464;
		P_0 = num;
	}

	private static List<Material> ModelgetMaximumSize(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Renderer val = P_6[P_7];
		P_8 = val;
		int num = (((Object)(object)P_8 == (Object)null) ? 1 : 0) * 9 + 126;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private static Shader IListWrapperEnumWrapperPrecondition(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!P_7.isSupported) ? 1 : 0) * 1 + 255;
		P_0 = num;
		Shader result = default;
		return result;
	}

	private unsafe static void INotifyCompletionSend(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAttributeMuiResourceTypeIdStringIntegerIdsSize.MuiResourceTypeIdStringIntegerIdsLinkedSlot))[1] ^ 0x2A);
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAttributeMuiResourceTypeIdStringIntegerIdsSize.MuiResourceTypeIdStringIntegerIdsLinkedSlot))[3] ^ 0x90);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAttributeMuiResourceTypeIdStringIntegerIdsSize.MuiResourceTypeIdStringIntegerIdsLinkedSlot))[4] ^ 0x71);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAttributeMuiResourceTypeIdStringIntegerIdsSize.MuiResourceTypeIdStringIntegerIdsLinkedSlot))[5] ^ 8);
		((short[])P_3)[6] = 101;
		P_8.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[2] ^ 0x44);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[3] ^ 0x8B);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[4] ^ 0xF2);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[5] ^ 0x2B);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[7] ^ 0xE7);
		((short[])P_3)[8] = 100;
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 243;
		P_0 = num;
	}

	private static void GetDisplayNameBodyEnd(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		((IDisposable)P_5/*cast due to constrained. prefix*/).Dispose();
		P_1 = 1;
	}

	private unsafe static void IContributeObjectSinkPurgeAudit(Renderer[] renderers)
	{
		int num = 427;
		int num2 = 427;
		num2 = 427;
		int num3 = default;
		Renderer[] array = default;
		int num4 = default;
		Renderer val = default;
		Material[] array2 = default;
		object obj = default;
		int num5 = default;
		Material val2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref val, ref array2, ref obj, ref num5, ref val2, ref defaultInterpolatedStringHandler, renderers);
		}
		num2 = 427;
	}

	private static Transform getPrioritySetParent(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_4.Length) ? 1 : 0) * -5 + 544;
		P_0 = num2;
		Transform result = default;
		return result;
	}

	private unsafe static bool WriteToremoveReflectionOnlyAssemblyResolve(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_10 = P_3;
		P_11 = new DefaultInterpolatedStringHandler(25, 1);
		object obj;
		object value = (obj = new char[25]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[0] ^ 0xB7);
		((short[])P_6)[1] = 101;
		((short[])P_6)[2] = 116;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[3] ^ 0x39);
		((short[])P_6)[4] = 108;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[5] ^ 0x80);
		((short[])P_6)[6] = 65;
		((short[])P_6)[7] = 115;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[8] ^ 0xCE);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[9] ^ 0xA8);
		((short[])P_6)[10] = 116;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[11] ^ 0xD1);
		((short[])P_6)[12] = 97;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[13] ^ 0xD5);
		((short[])P_6)[14] = 101;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[15] ^ 0x13);
		((short[])P_6)[16] = 32;
		((short[])P_6)[17] = 102;
		((short[])P_6)[18] = 97;
		((short[])P_6)[19] = 105;
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[20] ^ 0xF4);
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[21] ^ 0xDD);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[22] ^ 0xD3);
		((short[])P_6)[23] = 58;
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref POLICYSERVERADMINComment.ChannelgetIgnorePortablePDBsInStackTraces))[24] ^ 0x98);
		P_11.AppendLiteral(new string((char[]?)value));
		P_11.AppendFormatted(P_10);
		getOEMCodePageOnFinalRelease(P_11.ToStringAndClear());
		bool flag = false;
		P_7 = flag;
		P_1 = 4;
		P_2 = 55;
		bool result = default;
		return result;
	}

	private static Material SortedListEnumeratorManifestResourceInfo(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Material val = P_4;
		P_1 = 0;
		return val;
	}

	private unsafe static string ToArrayAllFiles(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Texture P_4, Material P_5)
	{
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Expected Obj, but got Unknown
		string[] array = new string[6];
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[0] ^ 0x64);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[1] ^ 0x72);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[2] ^ 0x33);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[3] ^ 0x8B);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[4] ^ 0x27);
		((short[])P_3)[5] = 77;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[6] ^ 0x70);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CodeGroupOptionalFieldAttribute.SEPTimeIsEntered))[7] ^ 0xC8);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[1] ^ 0xE2);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[2] ^ 0x34);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[3] ^ 0x98);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[4] ^ 0xAA);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[5] ^ 0xEC);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ArgumentInvalidRegistryOptionsCheckReferenceAssemblyAttribute.getOutArgsPermissionState))[6] ^ 0x8D);
		((short[])P_3)[7] = 120;
		array[1] = new string((char[]?)value2);
		object value3 = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[0] ^ 0x6E);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[2] ^ 0xAF);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[4] ^ 0x92);
		((short[])P_3)[5] = 67;
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[7] ^ 0x11);
		((short[])P_3)[8] = 111;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[9] ^ 0x57);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[10] ^ 0x7E);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[11] ^ 0x24);
		((short[])P_3)[12] = 120;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[13] ^ 0xB0);
		((short[])P_3)[14] = 117;
		((short[])P_3)[15] = 114;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAllowedcPropertiesToTest.bodyWithStateAndIndexgetWaitHandle))[16] ^ 0xCA);
		array[2] = new string((char[]?)value3);
		object value4 = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[0] ^ 0xD0);
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[2] ^ 0xF7);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[4] ^ 0x1C);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[5] ^ 0xF8);
		((short[])P_3)[6] = 111;
		((short[])P_3)[7] = 108;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[8] ^ 0x93);
		((short[])P_3)[9] = 114;
		((short[])P_3)[10] = 77;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref ActivationTypeIEnumSTORECATEGORYSUBCATEGORY.SaturdayTaskStops))[11] ^ 0xEA);
		((short[])P_3)[12] = 112;
		array[3] = new string((char[]?)value4);
		object value5 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 77;
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 110;
		((short[])P_3)[5] = 84;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref InvokeMethodTypeFormat.ICategoryMembershipEntrysetLeaseTime))[6] ^ 0x6E);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref InvokeMethodTypeFormat.ICategoryMembershipEntrysetLeaseTime))[7] ^ 0x88);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref InvokeMethodTypeFormat.ICategoryMembershipEntrysetLeaseTime))[8] ^ 1);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref InvokeMethodTypeFormat.ICategoryMembershipEntrysetLeaseTime))[9] ^ 0xDC);
		((short[])P_3)[10] = 114;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref InvokeMethodTypeFormat.ICategoryMembershipEntrysetLeaseTime))[11] ^ 0x71);
		array[4] = new string((char[]?)value5);
		object value6 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MetadataSectionContentTypeIDLFLAGFRETVAL.EnclosingMarkINVOKEPROPERTYPUT))[0] ^ 0x1F);
		((short[])P_3)[1] = 84;
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MetadataSectionContentTypeIDLFLAGFRETVAL.EnclosingMarkINVOKEPROPERTYPUT))[3] ^ 0x53);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref MetadataSectionContentTypeIDLFLAGFRETVAL.EnclosingMarkINVOKEPROPERTYPUT))[4] ^ 0x11);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MetadataSectionContentTypeIDLFLAGFRETVAL.EnclosingMarkINVOKEPROPERTYPUT))[5] ^ 0xE7);
		((short[])P_3)[6] = 114;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref MetadataSectionContentTypeIDLFLAGFRETVAL.EnclosingMarkINVOKEPROPERTYPUT))[7] ^ 0xC2);
		array[5] = new string((char[]?)value6);
		Texture val = InformationalWorkItem(P_5, array);
		P_4 = val;
		int num = (((Object)(object)P_4 != (Object)null) ? 1 : 0) * 1 + 441;
		P_0 = num;
		string result = default;
		return result;
	}

	private static string TypeLibTypeAttributeLogMessage(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string result = P_7;
		P_1 = 0;
		return result;
	}

	private static void ReliabilityContractAttributeSetCustomAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = (((P_3 < 0) ? 1 : 0) + -1) * -1 * -4 + 327;
		P_0 = num;
	}

	private static string DeserializeDate(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		string empty = string.Empty;
		P_1 = 0;
		return empty;
	}

	private static void EnumIntTypeInfoIsEqualDomainSid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		int num = (((Object)(object)P_5.Renderer == (Object)null) ? 1 : 0) * 1 + 422;
		P_0 = num;
	}

	private static string getTypeInformationProgIdAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		P_1 = 0;
		return null;
	}

	private unsafe static Material getAuditFlagsgetOffsetToStringData(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Expected Obj, but got Unknown
		//IL_0e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Expected Obj, but got Unknown
		Material val = COMExceptionSetMinThreads(P_7, P_8, P_9, P_10);
		P_4 = val;
		IsVolatilesetDayNames(P_4, P_7);
		Instance logger = Melon<Mod>.Logger;
		P_6 = new DefaultInterpolatedStringHandler(96, 6);
		object obj;
		object value = (obj = new char[45]);
		P_3 = obj;
		((short[])P_3)[0] = 91;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[1] ^ 0xCA);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[4] ^ 0x1E);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[6] ^ 0x98);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[7] ^ 0x77);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[11] ^ 0x23);
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[13] ^ 0x44);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[14] ^ 0xA);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[16] ^ 0x34);
		((short[])P_3)[17] = 93;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[18] ^ 0xFB);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[19] ^ 0x4B);
		((short[])P_3)[20] = 97;
		((short[])P_3)[21] = 116;
		((short[])P_3)[22] = 101;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[23] ^ 0x93);
		((short[])P_3)[24] = 105;
		((short[])P_3)[25] = 97;
		((short[])P_3)[26] = 108;
		((short[])P_3)[27] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[27] ^ 0x48);
		((short[])P_3)[28] = 114;
		((short[])P_3)[29] = 101;
		((short[])P_3)[30] = 97;
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[31] ^ 0xEF);
		((short[])P_3)[32] = 121;
		((short[])P_3)[33] = 58;
		((short[])P_3)[34] = 32;
		((short[])P_3)[35] = 114;
		((short[])P_3)[36] = 101;
		((short[])P_3)[37] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[37] ^ 0xB2);
		((short[])P_3)[38] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[38] ^ 0xC2);
		((short[])P_3)[39] = 101;
		((short[])P_3)[40] = 114;
		((short[])P_3)[41] = 101;
		((short[])P_3)[42] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[42] ^ 0x15);
		((short[])P_3)[43] = (short)(((byte*)Unsafe.AsPointer(ref wMinorVerNumIsIn.GetStringConstantCMSHASHTRANSFORMMANIFESTINVARIANT))[43] ^ 0x4E);
		((short[])P_3)[44] = 39;
		P_6.AppendLiteral(new string((char[]?)value));
		P_6.AppendFormatted(((Object)P_9).name);
		object value2 = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[0] ^ 0x82);
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[3] ^ 0xD1);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[4] ^ 0x44);
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[6] ^ 0x72);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref DocTypeUnk.InternalSinkdestination))[7] ^ 0x8B);
		P_6.AppendLiteral(new string((char[]?)value2));
		P_6.AppendFormatted(P_10);
		object value3 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref EnumComponentsBlockLongPaths.ExchangeSharedStatics))[0] ^ 0x92);
		((short[])P_3)[1] = 32;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = 111;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref EnumComponentsBlockLongPaths.ExchangeSharedStatics))[4] ^ 0x63);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = 99;
		((short[])P_3)[7] = 101;
		((short[])P_3)[8] = 61;
		((short[])P_3)[9] = 39;
		P_6.AppendLiteral(new string((char[]?)value3));
		object obj2 = ((P_7 != null) ? ((Object)P_7).name : null);
		if (obj2 == null)
		{
			object value4 = (obj = new char[4]);
			P_3 = obj;
			((short[])P_3)[0] = 110;
			((short[])P_3)[1] = 117;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ToLongTimeStringDisallowPublisherPolicy.AddClaimConstructorCallMessage))[2] ^ 0xCA);
			((short[])P_3)[3] = 108;
			obj2 = new string((char[]?)value4);
		}
		P_6.AppendFormatted((string?)obj2);
		object value5 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[1] ^ 0xD1);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[2] ^ 0x56);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[4] ^ 0xB4);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[6] ^ 0x38);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[7] ^ 0x9C);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[8] ^ 0xC7);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[9] ^ 0xB6);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getSecondDayOfYear.getCheckExecutionRightsSEPMinuteSuff))[10] ^ 0xBB);
		P_6.AppendLiteral(new string((char[]?)value5));
		Shader shader = P_4.shader;
		object obj3 = ((shader != null) ? ((Object)shader).name : null);
		if (obj3 == null)
		{
			object value6 = (obj = new char[4]);
			P_3 = obj;
			((short[])P_3)[0] = 110;
			((short[])P_3)[1] = 117;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CanonEmptyCAHolder.IsAsyncNTAccount))[2] ^ 0x85);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CanonEmptyCAHolder.IsAsyncNTAccount))[3] ^ 0xA7);
			obj3 = new string((char[]?)value6);
		}
		P_6.AppendFormatted((string?)obj3);
		object value7 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = 98;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[4] ^ 0xFA);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[5] ^ 0xC5);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[6] ^ 0xB2);
		((short[])P_3)[7] = 77;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[8] ^ 0x51);
		((short[])P_3)[9] = 112;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref queueShaForNonSecretPurposes.GetFieldFromHandleGetFieldName))[10] ^ 0x45);
		((short[])P_3)[11] = 39;
		P_6.AppendLiteral(new string((char[]?)value7));
		P_6.AppendFormatted(ReadDataBinderState(P_4));
		object value8 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 39;
		((short[])P_3)[1] = 44;
		((short[])P_3)[2] = 32;
		((short[])P_3)[3] = 113;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[4] ^ 0xCF);
		((short[])P_3)[5] = 101;
		((short[])P_3)[6] = 117;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[7] ^ 0x70);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref UnregisterIServerChannelSink.SByteArrayTypeInfoFromSerializedString))[8] ^ 0xC4);
		P_6.AppendLiteral(new string((char[]?)value8));
		P_6.AppendFormatted(P_4.renderQueue);
		object value9 = (obj = new char[1]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref NternalgetOSDescription.GenitiveValues))[0] ^ 0x78);
		P_6.AppendLiteral(new string((char[]?)value9));
		logger.Msg(P_6.ToStringAndClear());
		Material val2 = P_4;
		P_1 = 0;
		return val2;
	}

	private unsafe static void IsNullOrEmptyDescriptionMetadataEntry(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		ContextLevelActivatorMemberListType = false;
		SecurityTransparentAttributeApplicationDirectoryMembershipCondition = -1;
		CBCSponsorInfo = null;
		IDispatchImplAttributegetIsNestedPublic = null;
		BaseAddressFilePathgetDynamicBase = -1;
		IndexerGetDelegateCombine();
		sharedPStateFlagsMuiResourceTypeIdIntEntry();
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[28]);
		P_3 = obj;
		((short[])P_3)[0] = 91;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[2] ^ 0x87);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[3] ^ 0x2A);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[4] ^ 0xFB);
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[6] ^ 0x68);
		((short[])P_3)[7] = 65;
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = 114;
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = 111;
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[14] ^ 6);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[15] ^ 0xE9);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[16] ^ 0x6F);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[17] ^ 0x18);
		((short[])P_3)[18] = 32;
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[19] ^ 0xEE);
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[20] ^ 3);
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[21] ^ 0xDA);
		((short[])P_3)[22] = 97;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[23] ^ 0xC2);
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[24] ^ 0x51);
		((short[])P_3)[25] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[25] ^ 0x70);
		((short[])P_3)[26] = 100;
		((short[])P_3)[27] = (short)(((byte*)Unsafe.AsPointer(ref NumOverflowsetCurrencyDecimalSeparator.SetURIStructuralEqualityComparer))[27] ^ 0x73);
		logger.Msg(new string((char[]?)value));
		P_1 = 0;
	}

	private static string DaylightBiasBidiCategory(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((!(P_8 == P_4)) ? 1 : 0) * 1 + 63;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void DangerousAddRefSponsorshipTimeout(Transform thirdPerson)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref GetEnvoySinkCreatorOwnerSid.IteratorOfTToIteratorAdapterIDispatch);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 98;
		int num4 = 98;
		num4 = 98;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		object obj3 = default;
		Transform val = default;
		List<getEncodedEnumTypeWaitCallback> list = default;
		GameObject val2 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		List<Material> list2 = default;
		ActorModelBoneMapper actorModelBoneMapper = default;
		float num27 = default;
		float num28 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		Exception ex4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 730:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 4;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 320 + num9 * 80 + 64 + num2);
							num11 = *(int*)(ptr + 320 + num9 * 80 + 32 + num2);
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
						int num13 = *(int*)(ptr + 320 + num12 * 80 + 56 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[6] == 1)
								{
									int num16 = (int)array[7];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 48 + num2);
										num11 = 0;
										num10 = 4;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 720 + num9 * 72 + 56 + num2);
											num7 = *(int*)(ptr + 720 + num9 * 72 + 24 + num2);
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
										num12 = *(int*)(ptr + 720 + num13 * 72 + 48 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[3];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[4];
									if (num19 != 1 && num19 != 2 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[7];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 48 + num2);
										num7 = 0;
										num8 = 4;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 720 + num9 * 72 + 56 + num2);
											num11 = *(int*)(ptr + 720 + num9 * 72 + 24 + num2);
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
										num13 = *(int*)(ptr + 720 + num12 * 72 + 48 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[3];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 32 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 32 + num2);
									if (4 != num8)
									{
										goto IL_05d6;
									}
									num7 = *(int*)(ptr + num6 + 56 + num2);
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
											num6 = *(int*)(ptr + num6 + 16 + num2);
											continue;
										}
									}
									goto IL_063e;
								}
								num14 = *(int*)(ptr + num14 + 64 + num2);
								continue;
							}
							goto IL_0501;
							IL_05d6:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 64 + num2);
								continue;
							}
							goto IL_075d;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[7] + 16 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 32 + num2);
							if (4 != num22)
							{
								goto IL_00a9;
							}
							num14 = *(int*)(ptr + num5 + 56 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[0]))
								{
									num5 = *(int*)(ptr + num5 + 16 + num2);
									continue;
								}
							}
							goto IL_0104;
						}
						goto IL_02bb;
						IL_02bb:
						array = (object[])array[3];
						ex = (Exception)array4[0];
						num23 = (int)array4[1];
						continue;
						IL_063e:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 64 + num2) + 64 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 48 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[6] = 0;
								array4[3] = array;
								array4[0] = ex;
								array4[1] = num15;
								array4[7] = num18;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 48 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 56 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 48 + num2);
								array4 = new object[8];
								array4[6] = 0;
								array4[3] = array;
								array4[0] = ex;
								array4[1] = num15;
								array4[7] = num9;
								array4[5] = num18;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 48 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 64 + num2);
						}
						break;
						IL_0104:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 64 + num2) + 64 + num2);
						num15 = (int)array4[1];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 48 + num2);
								ex2 = (Exception)array4[0];
								array = (object[])array[3];
								array5 = new object[8];
								array5[6] = 0;
								array5[3] = array;
								array5[0] = array4[0];
								array5[1] = (int)array4[1];
								array5[7] = num13;
								array5[4] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 48 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 56 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 48 + num2);
								array = (object[])array[3];
								array5 = new object[8];
								array5[6] = 0;
								array5[3] = array;
								array5[0] = array4[0];
								array5[1] = (int)array4[1];
								array5[7] = num19;
								array5[5] = num13;
								array5[4] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 48 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 64 + num2);
						}
						break;
						IL_075d:
						num24 = *(int*)(ptr + num6 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[6] = 0;
						array4[3] = array;
						array4[0] = ex;
						array4[1] = num15;
						array4[7] = num6;
						array4[4] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + num2);
						break;
						IL_0501:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 56 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 64 + num2);
						}
						num18 = *(int*)(ptr + num12 + 48 + num2);
						array4 = new object[8];
						array4[6] = 0;
						array4[3] = array;
						array4[0] = ex;
						array4[1] = num15;
						array4[7] = -1;
						array4[5] = -1;
						array4[4] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 48 + num2);
						break;
						IL_00a9:
						if (1 != num22)
						{
							goto IL_02bb;
						}
						num6 = *(int*)(ptr + num5 + num2);
						ex2 = (Exception)array4[0];
						array = (object[])array[3];
						array5 = new object[8];
						array5[6] = 0;
						array5[3] = array;
						array5[0] = array4[0];
						array5[1] = (int)array4[1];
						array5[7] = num5;
						array5[4] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 98;
						return;
					case 4:
					{
						num4 = 98;
						int num14 = num26;
						int num29 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 4;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 320 + num6 * 80 + 64 + num2);
							num8 = *(int*)(ptr + 320 + num6 * 80 + 32 + num2);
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
						int num19 = *(int*)(ptr + 320 + num15 * 80 + 56 + num2);
						int num13 = num19;
						num8 = num29;
						num7 = 0;
						num6 = 4;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 320 + num5 * 80 + 64 + num2);
							num22 = *(int*)(ptr + 320 + num5 * 80 + 32 + num2);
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
						int num9 = *(int*)(ptr + 320 + num15 * 80 + 56 + num2);
						num19 = num9;
						num22 = num29;
						num14 = 0;
						num5 = 4;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 720 + num6 * 72 + 56 + num2);
							num8 = *(int*)(ptr + 720 + num6 * 72 + 24 + num2);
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
						int num10 = *(int*)(ptr + 720 + num15 * 72 + 48 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[6] != 1)
							{
								int num30 = (int)array[7];
								int num31;
								if (num13 == -1)
								{
									num31 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 48 + num2);
									num8 = 0;
									num7 = 4;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 720 + num6 * 72 + 56 + num2);
										num14 = *(int*)(ptr + 720 + num6 * 72 + 24 + num2);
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
									num15 = *(int*)(ptr + 720 + num10 * 72 + 48 + num2);
									num31 = num15;
								}
								if (num30 == num31)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 64 + num2);
											continue;
										}
										goto IL_0a0e;
									}
									num3 = num29;
									break;
								}
								if ((int)array[7] == num9)
								{
									num3 = num29;
									break;
								}
								array = (object[])array[3];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 64 + num2);
									continue;
								}
								goto IL_0ad9;
							}
							num3 = num29;
							break;
							IL_0a0e:
							num10 = *(int*)(ptr + num13 + 56 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 48 + num2);
								object[] array4 = new object[8];
								array4[6] = 1;
								array4[3] = array;
								array4[2] = num29;
								array4[7] = num10;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num10 + 48 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 64 + num2);
							continue;
							IL_0ad9:
							num14 = *(int*)(ptr + num13 + 56 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 48 + num2);
								object[] array4 = new object[8];
								array4[6] = 1;
								array4[3] = array;
								array4[2] = num29;
								array4[7] = num14;
								array4[4] = 2;
								array = array4;
								num3 = *(int*)(ptr + num14 + 48 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 64 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref obj3, ref val, ref list, ref val2, ref ex3, ref defaultInterpolatedStringHandler, ref list2, ref actorModelBoneMapper, ref num27, ref num28, ref defaultInterpolatedStringHandler2, ref ex4, ref defaultInterpolatedStringHandler3, ref defaultInterpolatedStringHandler4, thirdPerson);
						break;
					}
				}
			}
			catch (Exception ex5)
			{
				if (num25 != 1)
				{
					ex = ex5;
					num23 = -1;
					try001a_dispatch = 730;
					continue;
				}
				throw ex5;
			}
		}
	}

	private static void getStringSectiongetSpinCount(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		P_1 = 0;
	}

	private static void UpgraderangeSize(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Material[] array = Il2CppArrayBase<Material>.op_Implicit((Il2CppArrayBase<Material>)(object)P_5.sharedMaterials);
		P_6 = array;
		int num = ((P_6 == null) ? 1 : 0) * 1 + 432;
		P_0 = num;
	}

	private unsafe static Material EnvoySinksConvertAssemblyToTypeLib(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected Obj, but got Unknown
		//IL_02b1: Expected Obj, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected Obj, but got Unknown
		Material val = P_5;
		Texture val2 = P_7;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 66;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetSizeMaxsetMessageId.StoreSubcategoryEnumerationGetEventProps))[2] ^ 0x8A);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetSizeMaxsetMessageId.StoreSubcategoryEnumerationGetEventProps))[3] ^ 0x79);
		((short[])P_3)[4] = 112;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetSizeMaxsetMessageId.StoreSubcategoryEnumerationGetEventProps))[5] ^ 0x40);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetSizeMaxsetMessageId.StoreSubcategoryEnumerationGetEventProps))[6] ^ 0x30);
		((short[])P_3)[7] = 112;
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 78;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[2] ^ 0xB4);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[3] ^ 7);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[4] ^ 0xF0);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[5] ^ 0x9B);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[6] ^ 0x81);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[7] ^ 6);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[8] ^ 0x14);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref LdstrgetGenericTypeArguments.getIsThreadPoolThreadModeCNS))[9] ^ 6);
		array[1] = new string((char[]?)value2);
		IsSuffixopAddition(val, val2, array);
		Material val3 = P_5;
		object value3 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 78;
		((short[])P_3)[2] = 79;
		((short[])P_3)[3] = 82;
		((short[])P_3)[4] = 77;
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref FileDialogPermissiongetFieldHandle.FileSourceNamereadLen))[6] ^ 0xB4);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref FileDialogPermissiongetFieldHandle.FileSourceNamereadLen))[7] ^ 1);
		((short[])P_3)[8] = 65;
		((short[])P_3)[9] = 80;
		val3.EnableKeyword(new string((char[]?)value3));
		int num = ((!((Object)(object)P_8 != (Object)null)) ? 1 : 0) * 1 + 209;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static bool WrappersemaphoreLockTask(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static void getPropertiesGCHandleType(Material material, float value, params string[] propertyNames)
	{
		int num = 462;
		int num2 = 462;
		num2 = 462;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, material, propertyNames, value);
		}
		num2 = 462;
	}

	private static void ExceptionMessageKindObjectFlags(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		P_1 = 0;
	}

	private static void cbAlignmentsetText(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		P_1 = 0;
	}

	private static void SafeLsaReturnBufferHandleLabel(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 452;
		P_0 = num;
	}

	private static void FileStatusFlagssetPrimaryIdentitySelector(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = P_7 + 1;
		P_7 = num;
		int num2 = ((P_7 < P_6.Length) ? 1 : 0) * -4 + 480;
		P_0 = num2;
	}

	private unsafe static bool SHASetParameters(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[45]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[0] ^ 3);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[1] ^ 0xFF);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[2] ^ 0x18);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[3] ^ 0x91);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[4] ^ 0xAA);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[5] ^ 0xC0);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[6] ^ 0xC);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[7] ^ 0xEF);
		((short[])P_6)[8] = 99;
		((short[])P_6)[9] = 116;
		((short[])P_6)[10] = 111;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[11] ^ 0x65);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[12] ^ 0x3C);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[13] ^ 0xE3);
		((short[])P_6)[14] = 100;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[15] ^ 0x3A);
		((short[])P_6)[16] = 108;
		((short[])P_6)[17] = 93;
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[18] ^ 0x2F);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[19] ^ 0x22);
		((short[])P_6)[20] = 97;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[21] ^ 0x53);
		((short[])P_6)[22] = 116;
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[23] ^ 0x56);
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[24] ^ 0x6A);
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[25] ^ 0xF8);
		((short[])P_6)[26] = 32;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[27] ^ 0x37);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[28] ^ 0xC1);
		((short[])P_6)[29] = 114;
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[30] ^ 0x3C);
		((short[])P_6)[31] = 65;
		((short[])P_6)[32] = 115;
		((short[])P_6)[33] = 115;
		((short[])P_6)[34] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[34] ^ 0x67);
		((short[])P_6)[35] = 116;
		((short[])P_6)[36] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[36] ^ 0xA7);
		((short[])P_6)[37] = 117;
		((short[])P_6)[38] = 110;
		((short[])P_6)[39] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[39] ^ 0xB);
		((short[])P_6)[40] = 108;
		((short[])P_6)[41] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[41] ^ 0xA2);
		((short[])P_6)[42] = (short)(((byte*)Unsafe.AsPointer(ref IEntryPointEntryExchangeAuthority.PushrefNullStreamReader))[42] ^ 0xA);
		((short[])P_6)[43] = 46;
		((short[])P_6)[44] = 46;
		logger.Msg(new string((char[]?)value));
		ReadTimeoutsetDisallowBindingRedirects = true;
		P_1 = 0;
		return false;
	}

	private static void getWaitHandleFindName(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = ((P_7 < P_6.Length) ? 1 : 0) * -4 + 480;
		P_0 = num;
	}

	private static void WindowsRuntimeMarshalOption(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		P_1 = 0;
	}

	private static Shader XmlIgnoreMemberAttributeTYPEFLAGFHIDDEN(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		((IDisposable)P_8/*cast due to constrained. prefix*/).Dispose();
		P_1 = 3;
		Shader result = default;
		return result;
	}

	private static Material getHostExecutionContextManagerPrivilege(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		getFrameworkNameHexBinary[((Object)P_6).GetInstanceID()] = P_5;
		P_10.Add(P_5);
		Material val = P_5;
		P_1 = 0;
		return val;
	}

	private static void FUNCDESCComparer(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		P_1 = 0;
	}

	private unsafe static string CspKeyContainerInfoJava(Transform transform)
	{
		int num = 545;
		int num2 = 545;
		num2 = 545;
		string result = default;
		int num3 = default;
		object obj = default;
		string text = default;
		Transform val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref text, ref val, transform);
		}
		num2 = 545;
		return result;
	}

	private unsafe static string ActionYield(string value)
	{
		int num = 383;
		int num2 = 383;
		num2 = 383;
		string result = default;
		int num3 = default;
		object obj = default;
		StringBuilder stringBuilder = default;
		string text = default;
		int num4 = default;
		char c = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref stringBuilder, ref text, ref num4, ref c, value);
		}
		num2 = 383;
		return result;
	}

	private unsafe static void UnicodeByteArrayModuleVersionId(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		P_15 = P_3;
		GetDocumentAddDiscretionaryAcl(P_10);
		Object.Destroy((Object)(object)P_7);
		Instance logger = Melon<Mod>.Logger;
		P_16 = new DefaultInterpolatedStringHandler(47, 1);
		object obj;
		object value = (obj = new char[47]);
		P_4 = obj;
		((short[])P_4)[0] = 91;
		((short[])P_4)[1] = 67;
		((short[])P_4)[2] = 117;
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[5] ^ 0xA);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[6] ^ 0xED);
		((short[])P_4)[7] = 65;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[8] ^ 0x28);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[9] ^ 0xF1);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[10] ^ 0xA3);
		((short[])P_4)[11] = 114;
		((short[])P_4)[12] = 77;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[13] ^ 0x35);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[14] ^ 0x6D);
		((short[])P_4)[15] = 101;
		((short[])P_4)[16] = 108;
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[17] ^ 0x3E);
		((short[])P_4)[18] = 32;
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[19] ^ 0x3B);
		((short[])P_4)[20] = 111;
		((short[])P_4)[21] = 110;
		((short[])P_4)[22] = 101;
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[23] ^ 0x1C);
		((short[])P_4)[24] = 97;
		((short[])P_4)[25] = 112;
		((short[])P_4)[26] = 112;
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[27] ^ 0x90);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[28] ^ 0x80);
		((short[])P_4)[29] = 32;
		((short[])P_4)[30] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[30] ^ 0xF7);
		((short[])P_4)[31] = 114;
		((short[])P_4)[32] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[32] ^ 0x43);
		((short[])P_4)[33] = 97;
		((short[])P_4)[34] = 116;
		((short[])P_4)[35] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[35] ^ 0x56);
		((short[])P_4)[36] = 111;
		((short[])P_4)[37] = 110;
		((short[])P_4)[38] = 32;
		((short[])P_4)[39] = 102;
		((short[])P_4)[40] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[40] ^ 0x9A);
		((short[])P_4)[41] = 105;
		((short[])P_4)[42] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[42] ^ 0x15);
		((short[])P_4)[43] = 101;
		((short[])P_4)[44] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[44] ^ 0xC2);
		((short[])P_4)[45] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[45] ^ 0xCC);
		((short[])P_4)[46] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationBox.CalculateDelimiterOfDeploymentsBasedOnQuotaLinkedSlotVolatile))[46] ^ 0x99);
		P_16.AppendLiteral(new string((char[]?)value));
		P_16.AppendFormatted(P_15);
		logger.Error(P_16.ToStringAndClear());
		P_1 = 4;
		P_2 = 119;
	}

	private static bool TypeConstructorNamegetAsError(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		bool flag = true;
		P_6 = flag;
		P_1 = 4;
		P_2 = 497;
		bool result = default;
		return result;
	}

	private unsafe static bool bstrSourceModeJIS(STOREASSEMBLYFILEGF model)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref ExternalProcessMgmtDefaultThreadCurrentCulture.GetSigOfFieldDefStartDocument);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 31;
		int num4 = 31;
		num4 = 31;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		bool result = default;
		int num26 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		bool flag = default;
		AssetBundle val = default;
		string[] array6 = default;
		Exception ex4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		string text = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		Exception ex5 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = default;
		Renderer[] array7 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 734:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 6;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 480 + num9 * 64 + 16 + num2);
							num11 = *(int*)(ptr + 480 + num9 * 64 + 40 + num2);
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
						int num13 = *(int*)(ptr + 480 + num12 * 64 + 32 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[2] == 0)
								{
									int num16 = (int)array[4];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 8 + num2);
										num11 = 0;
										num10 = 6;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 928 + num9 * 48 + 16 + num2);
											num7 = *(int*)(ptr + 928 + num9 * 48 + 32 + num2);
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
										num12 = *(int*)(ptr + 928 + num13 * 48 + 24 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[5];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[1];
									if (num19 != 0 && num19 != 1 && num19 == 2)
									{
										break;
									}
									int num20 = (int)array[4];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 8 + num2);
										num7 = 0;
										num8 = 6;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 928 + num9 * 48 + 16 + num2);
											num11 = *(int*)(ptr + 928 + num9 * 48 + 32 + num2);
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
										num13 = *(int*)(ptr + 928 + num12 * 48 + 24 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[5];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 40 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 64 + num2);
									if (1 != num8)
									{
										goto IL_05d6;
									}
									num7 = *(int*)(ptr + num6 + 56 + num2);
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
											num6 = *(int*)(ptr + num6 + 72 + num2);
											continue;
										}
									}
									goto IL_063e;
								}
								num14 = *(int*)(ptr + num14 + 16 + num2);
								continue;
							}
							goto IL_0503;
							IL_05d6:
							if (3 != num8)
							{
								num14 = *(int*)(ptr + num14 + 16 + num2);
								continue;
							}
							goto IL_0759;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[4] + 72 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 64 + num2);
							if (1 != num22)
							{
								goto IL_00ab;
							}
							num14 = *(int*)(ptr + num5 + 56 + num2);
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
									num5 = *(int*)(ptr + num5 + 72 + num2);
									continue;
								}
							}
							goto IL_0106;
						}
						goto IL_02bf;
						IL_02bf:
						array = (object[])array[5];
						ex = (Exception)array4[3];
						num23 = (int)array4[7];
						continue;
						IL_063e:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 32 + num2) + 16 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 8 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[2] = 1;
								array4[5] = array;
								array4[3] = ex;
								array4[7] = num15;
								array4[4] = num18;
								array4[1] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + 8 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 32 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 8 + num2);
								array4 = new object[8];
								array4[2] = 1;
								array4[5] = array;
								array4[3] = ex;
								array4[7] = num15;
								array4[4] = num9;
								array4[0] = num18;
								array4[1] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 8 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 16 + num2);
						}
						break;
						IL_0106:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 32 + num2) + 16 + num2);
						num15 = (int)array4[7];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 8 + num2);
								ex2 = (Exception)array4[3];
								array = (object[])array[5];
								array5 = new object[8];
								array5[2] = 1;
								array5[5] = array;
								array5[3] = array4[3];
								array5[7] = (int)array4[7];
								array5[4] = num13;
								array5[1] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + 8 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 32 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 8 + num2);
								array = (object[])array[5];
								array5 = new object[8];
								array5[2] = 1;
								array5[5] = array;
								array5[3] = array4[3];
								array5[7] = (int)array4[7];
								array5[4] = num19;
								array5[0] = num13;
								array5[1] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 8 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 16 + num2);
						}
						break;
						IL_0759:
						num24 = *(int*)(ptr + num6 + 24 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[2] = 1;
						array4[5] = array;
						array4[3] = ex;
						array4[7] = num15;
						array4[4] = num6;
						array4[1] = 2;
						array = array4;
						num3 = *(int*)(ptr + num6 + 24 + num2);
						break;
						IL_0503:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 32 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 16 + num2);
						}
						num18 = *(int*)(ptr + num12 + 8 + num2);
						array4 = new object[8];
						array4[2] = 1;
						array4[5] = array;
						array4[3] = ex;
						array4[7] = num15;
						array4[4] = -1;
						array4[0] = -1;
						array4[1] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + 8 + num2);
						break;
						IL_00ab:
						if (3 != num22)
						{
							goto IL_02bf;
						}
						num6 = *(int*)(ptr + num5 + 24 + num2);
						ex2 = (Exception)array4[3];
						array = (object[])array[5];
						array5 = new object[8];
						array5[2] = 1;
						array5[5] = array;
						array5[3] = array4[3];
						array5[7] = (int)array4[7];
						array5[4] = num5;
						array5[1] = 2;
						array = array5;
						num3 = *(int*)(ptr + num5 + 24 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 31;
						return result;
					case 4:
					{
						num4 = 31;
						int num14 = num26;
						int num27 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 6;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 480 + num6 * 64 + 16 + num2);
							num8 = *(int*)(ptr + 480 + num6 * 64 + 40 + num2);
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
						int num19 = *(int*)(ptr + 480 + num15 * 64 + 32 + num2);
						int num13 = num19;
						num8 = num27;
						num7 = 0;
						num6 = 6;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 480 + num5 * 64 + 16 + num2);
							num22 = *(int*)(ptr + 480 + num5 * 64 + 40 + num2);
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
						int num9 = *(int*)(ptr + 480 + num15 * 64 + 32 + num2);
						num19 = num9;
						num22 = num27;
						num14 = 0;
						num5 = 6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 928 + num6 * 48 + 16 + num2);
							num8 = *(int*)(ptr + 928 + num6 * 48 + 32 + num2);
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
						int num10 = *(int*)(ptr + 928 + num15 * 48 + 24 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[2] != 0)
							{
								int num28 = (int)array[4];
								int num29;
								if (num13 == -1)
								{
									num29 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 8 + num2);
									num8 = 0;
									num7 = 6;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 928 + num6 * 48 + 16 + num2);
										num14 = *(int*)(ptr + 928 + num6 * 48 + 32 + num2);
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
									num15 = *(int*)(ptr + 928 + num10 * 48 + 24 + num2);
									num29 = num15;
								}
								if (num28 == num29)
								{
									num15 = num19;
									while (num15 != num13)
									{
										if (num15 != -1)
										{
											num15 = *(int*)(ptr + num15 + 16 + num2);
											continue;
										}
										goto IL_0a0f;
									}
									num3 = num27;
									break;
								}
								if ((int)array[4] == num9)
								{
									num3 = num27;
									break;
								}
								array = (object[])array[5];
								continue;
							}
							num22 = num19;
							while (num22 != num13)
							{
								if (num22 != -1)
								{
									num22 = *(int*)(ptr + num22 + 16 + num2);
									continue;
								}
								goto IL_0ad8;
							}
							num3 = num27;
							break;
							IL_0a0f:
							num10 = *(int*)(ptr + num13 + 32 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 8 + num2);
								object[] array4 = new object[8];
								array4[2] = 0;
								array4[5] = array;
								array4[6] = num27;
								array4[4] = num10;
								array4[1] = 1;
								array = array4;
								num3 = *(int*)(ptr + num10 + 8 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 16 + num2);
							continue;
							IL_0ad8:
							num14 = *(int*)(ptr + num13 + 32 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 8 + num2);
								object[] array4 = new object[8];
								array4[2] = 0;
								array4[5] = array;
								array4[6] = num27;
								array4[4] = num14;
								array4[1] = 1;
								array = array4;
								num3 = *(int*)(ptr + num14 + 8 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 16 + num2);
						}
						break;
					}
					default:
						result = ((delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref ex3, ref defaultInterpolatedStringHandler, ref obj3, ref flag, ref val, ref array6, ref ex4, ref defaultInterpolatedStringHandler2, ref text, ref defaultInterpolatedStringHandler3, ref ex5, ref defaultInterpolatedStringHandler4, ref array7, ref defaultInterpolatedStringHandler5, model);
						break;
					}
				}
			}
			catch (Exception ex6)
			{
				if (num25 != 1)
				{
					ex = ex6;
					num23 = -1;
					try001a_dispatch = 734;
					continue;
				}
				throw ex6;
			}
		}
	}

	private static void GetStubDataTplEtwProvider(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		Material current = P_5.Current;
		P_6 = current;
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 2 + 517;
		P_0 = num;
	}

	private static void ComparisonComparerFirstChanceExceptionEventArgs(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		int num = ((CBCSponsorInfo != null) ? 1 : 0) * 1 + 101;
		P_0 = num;
	}

	private static string ActivatedClientTypeEntryOff(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		string text = ActionYield(P_9);
		P_3 = text;
		int num = ((!string.IsNullOrEmpty(P_3)) ? 1 : 0) * 1 + 392;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void DebuggerTypeProxyAttributeRemoteShutdown(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		int num = (P_5.MoveNext() ? 1 : 0) * -4 + 520;
		P_0 = num;
	}

	private static Shader IVMyReaderWriterLock(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Shader val = P_7;
		P_1 = 0;
		return val;
	}

	public unsafe static void DisableCustomActorModel()
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 5;
	}

	private static void IntPtrArrayTypeInfoGetCultureInfo(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 461;
		P_0 = num2;
	}

	private static bool CriticalHandleCurrencyGroupSeparator(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		bool result = P_7;
		P_1 = 0;
		return result;
	}

	private static Texture getOptionalPermissionsSearchResultHandler(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Texture val = P_6;
		P_1 = 0;
		return val;
	}

	private static void MetaGetDoubleArray(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		P_1 = 0;
	}

	private unsafe static Material COMExceptionSetMinThreads(Material source, Shader fallbackShader, Renderer renderer, int slot)
	{
		int num = 206;
		int num2 = 206;
		num2 = 206;
		Material result = default;
		int num3 = default;
		object obj = default;
		Color val = default;
		Material val2 = default;
		Texture val3 = default;
		Texture val4 = default;
		Texture val5 = default;
		Texture val6 = default;
		Texture val7 = default;
		float num4 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, ref val, ref val2, ref val3, ref val4, ref val5, ref val6, ref val7, ref num4, source, fallbackShader, renderer, ref slot);
		}
		num2 = 206;
		return result;
	}

	private unsafe static void MetadataSectionEntryFieldIdNested(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5, ref DefaultInterpolatedStringHandler P_6, int P_7)
	{
		IndexerGetDelegateCombine();
		SecurityTransparentAttributeApplicationDirectoryMembershipCondition = P_3.Id;
		CBCSponsorInfo = P_3;
		IDispatchImplAttributegetIsNestedPublic = null;
		InlineStringFullVersion = false;
		ReadTimeoutsetDisallowBindingRedirects = false;
		BaseAddressFilePathgetDynamicBase = -1;
		sharedPStateFlagsMuiResourceTypeIdIntEntry();
		Instance logger = Melon<Mod>.Logger;
		P_6 = new DefaultInterpolatedStringHandler(39, 2);
		object obj;
		object value = (obj = new char[35]);
		P_5 = obj;
		((short[])P_5)[0] = 91;
		((short[])P_5)[1] = 67;
		((short[])P_5)[2] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[2] ^ 0x42);
		((short[])P_5)[3] = 115;
		((short[])P_5)[4] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[4] ^ 0xA);
		((short[])P_5)[5] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[5] ^ 0x73);
		((short[])P_5)[6] = 109;
		((short[])P_5)[7] = 65;
		((short[])P_5)[8] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[8] ^ 0x89);
		((short[])P_5)[9] = 116;
		((short[])P_5)[10] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[10] ^ 0xE7);
		((short[])P_5)[11] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[11] ^ 0xEF);
		((short[])P_5)[12] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[12] ^ 0xDC);
		((short[])P_5)[13] = 111;
		((short[])P_5)[14] = 100;
		((short[])P_5)[15] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[15] ^ 0xB1);
		((short[])P_5)[16] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[16] ^ 0xC);
		((short[])P_5)[17] = 93;
		((short[])P_5)[18] = 32;
		((short[])P_5)[19] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[19] ^ 0x91);
		((short[])P_5)[20] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[20] ^ 0xBB);
		((short[])P_5)[21] = 108;
		((short[])P_5)[22] = 101;
		((short[])P_5)[23] = 99;
		((short[])P_5)[24] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[24] ^ 0x39);
		((short[])P_5)[25] = 101;
		((short[])P_5)[26] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[26] ^ 0x2A);
		((short[])P_5)[27] = 32;
		((short[])P_5)[28] = 109;
		((short[])P_5)[29] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[29] ^ 0x86);
		((short[])P_5)[30] = 100;
		((short[])P_5)[31] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[31] ^ 0xFB);
		((short[])P_5)[32] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[32] ^ 0xA);
		((short[])P_5)[33] = 58;
		((short[])P_5)[34] = (short)(((byte*)Unsafe.AsPointer(ref BinderStateNonCanonicalData.CheckLevelIsUpper))[34] ^ 0xE4);
		P_6.AppendLiteral(new string((char[]?)value));
		P_6.AppendFormatted(P_3.Id);
		object value2 = (obj = new char[3]);
		P_5 = obj;
		((short[])P_5)[0] = 32;
		((short[])P_5)[1] = 45;
		((short[])P_5)[2] = 32;
		P_6.AppendLiteral(new string((char[]?)value2));
		P_6.AppendFormatted(P_3.DisplayName);
		object value3 = (obj = new char[1]);
		P_5 = obj;
		((short[])P_5)[0] = 46;
		P_6.AppendLiteral(new string((char[]?)value3));
		logger.Msg(P_6.ToStringAndClear());
		P_1 = 0;
	}

	private static bool EndGetResponseREVISIONNUMBER(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		string text = TKINDALIASSynchronization(P_9, P_18.PrefabName);
		P_12 = text;
		int num = ((!string.IsNullOrWhiteSpace(P_12)) ? 1 : 0) * 1 + 45;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void GetUserStoreForApplicationErrorWrapper(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		TryAddCountclsid[P_3] = P_5;
		int num = (string.IsNullOrEmpty(P_4) ? 1 : 0) * 1 + 381;
		P_0 = num;
	}

	private unsafe static void getIsGuestCMSFILEHASHALGORITHM(List<getEncodedEnumTypeWaitCallback> states, bool restore)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref setResponseXmlElementNamesetDisallowCodeDownload.FromBinaryMonthGenitiveNames);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 416;
		int num4 = 416;
		num4 = 416;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		List<getEncodedEnumTypeWaitCallback>.Enumerator enumerator = default;
		getEncodedEnumTypeWaitCallback getEncodedEnumTypeWaitCallback2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 1073:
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
							num10 = *(int*)(ptr + 128 + num9 * 56 + 16 + num2);
							num11 = *(int*)(ptr + 128 + num9 * 56 + num2);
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
						int num13 = *(int*)(ptr + 128 + num12 * 56 + 32 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[3] == 0)
								{
									int num16 = (int)array[4];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 48 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 296 + num9 * 64 + 24 + num2);
											num7 = *(int*)(ptr + 296 + num9 * 64 + num2);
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
										num12 = *(int*)(ptr + 296 + num13 * 64 + 32 + num2);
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
									int num19 = (int)array[6];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[4];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 48 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 296 + num9 * 64 + 24 + num2);
											num11 = *(int*)(ptr + 296 + num9 * 64 + num2);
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
										num13 = *(int*)(ptr + 296 + num12 * 64 + 32 + num2);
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
									if (1 != num8)
									{
										goto IL_071e;
									}
									num7 = *(int*)(ptr + num6 + 32 + num2);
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
											num6 = *(int*)(ptr + num6 + 56 + num2);
											continue;
										}
									}
									goto IL_0786;
								}
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_064f;
							IL_071e:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_08a5;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[4] + 56 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + num2);
							if (1 != num22)
							{
								goto IL_01fa;
							}
							num14 = *(int*)(ptr + num5 + 32 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[5]))
								{
									num5 = *(int*)(ptr + num5 + 56 + num2);
									continue;
								}
							}
							goto IL_0255;
						}
						goto IL_0412;
						IL_0412:
						array = (object[])array[0];
						ex = (Exception)array4[5];
						num23 = (int)array4[7];
						continue;
						IL_0786:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 24 + num2) + 24 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 48 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[3] = 1;
								array4[0] = array;
								array4[5] = ex;
								array4[7] = num15;
								array4[4] = num18;
								array4[6] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 48 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 32 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 48 + num2);
								array4 = new object[8];
								array4[3] = 1;
								array4[0] = array;
								array4[5] = ex;
								array4[7] = num15;
								array4[4] = num9;
								array4[2] = num18;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 48 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 24 + num2);
						}
						break;
						IL_0255:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 24 + num2) + 24 + num2);
						num15 = (int)array4[7];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 48 + num2);
								ex2 = (Exception)array4[5];
								array = (object[])array[0];
								array5 = new object[8];
								array5[3] = 1;
								array5[0] = array;
								array5[5] = array4[5];
								array5[7] = (int)array4[7];
								array5[4] = num13;
								array5[6] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 48 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 32 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 48 + num2);
								array = (object[])array[0];
								array5 = new object[8];
								array5[3] = 1;
								array5[0] = array;
								array5[5] = array4[5];
								array5[7] = (int)array4[7];
								array5[4] = num19;
								array5[2] = num13;
								array5[6] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 48 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 24 + num2);
						}
						break;
						IL_08a5:
						num24 = *(int*)(ptr + num6 + 40 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[3] = 1;
						array4[0] = array;
						array4[5] = ex;
						array4[7] = num15;
						array4[4] = num6;
						array4[6] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 40 + num2);
						break;
						IL_064f:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 32 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
						}
						num18 = *(int*)(ptr + num12 + 48 + num2);
						array4 = new object[8];
						array4[3] = 1;
						array4[0] = array;
						array4[5] = ex;
						array4[7] = num15;
						array4[4] = -1;
						array4[2] = -1;
						array4[6] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 48 + num2);
						break;
						IL_01fa:
						if (0 != num22)
						{
							goto IL_0412;
						}
						num6 = *(int*)(ptr + num5 + 40 + num2);
						ex2 = (Exception)array4[5];
						array = (object[])array[0];
						array5 = new object[8];
						array5[3] = 1;
						array5[0] = array;
						array5[5] = array4[5];
						array5[7] = (int)array4[7];
						array5[4] = num5;
						array5[6] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 40 + num2);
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
						num4 = 416;
						return;
					case 4:
						num4 = 416;
						if ((int)array[3] != 0)
						{
							num10 = (int)array[2];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 24 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[4] + 24 + num2) + 24 + num2);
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
									Exception ex3 = (Exception)array[5];
									num19 = *(int*)(ptr + num10 + 48 + num2);
									ex2 = ex3;
									array = (object[])array[0];
									object[] array4 = new object[8];
									array4[3] = 1;
									array4[0] = array;
									array4[5] = ex3;
									array4[4] = num10;
									array4[6] = 2;
									array = array4;
									num3 = *(int*)(ptr + num10 + 48 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 32 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 48 + num2);
									array[4] = num9;
									array[6] = 1;
									num3 = *(int*)(ptr + num9 + 48 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 24 + num2);
							}
							continue;
						}
						num14 = (int)array[1];
						array = (object[])array[0];
						num27 = num14;
						break;
					case 5:
						num4 = 416;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref enumerator, ref getEncodedEnumTypeWaitCallback2, states, restore);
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
						num7 = *(int*)(ptr + 128 + num6 * 56 + 16 + num2);
						num8 = *(int*)(ptr + 128 + num6 * 56 + num2);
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
					num19 = *(int*)(ptr + 128 + num15 * 56 + 32 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 128 + num5 * 56 + 16 + num2);
						num22 = *(int*)(ptr + 128 + num5 * 56 + num2);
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
					num9 = *(int*)(ptr + 128 + num15 * 56 + 32 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 296 + num6 * 64 + 24 + num2);
						num8 = *(int*)(ptr + 296 + num6 * 64 + num2);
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
					num10 = *(int*)(ptr + 296 + num15 * 64 + 32 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[3] != 0)
						{
							int num28 = (int)array[4];
							int num29;
							if (num13 == -1)
							{
								num29 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 48 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 296 + num6 * 64 + 24 + num2);
									num14 = *(int*)(ptr + 296 + num6 * 64 + num2);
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
								num15 = *(int*)(ptr + 296 + num10 * 64 + 32 + num2);
								num29 = num15;
							}
							if (num28 == num29)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 24 + num2);
										continue;
									}
									goto IL_0b50;
								}
								num3 = num27;
								break;
							}
							if ((int)array[4] == num9)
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
								num22 = *(int*)(ptr + num22 + 24 + num2);
								continue;
							}
							goto IL_0c1b;
						}
						num3 = num27;
						break;
						IL_0b50:
						num10 = *(int*)(ptr + num13 + 32 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 48 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[0] = array;
							array4[1] = num27;
							array4[4] = num10;
							array4[6] = 1;
							array = array4;
							num3 = *(int*)(ptr + num10 + 48 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 24 + num2);
						continue;
						IL_0c1b:
						num14 = *(int*)(ptr + num13 + 32 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 48 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[0] = array;
							array4[1] = num27;
							array4[4] = num14;
							array4[6] = 1;
							array = array4;
							num3 = *(int*)(ptr + num14 + 48 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 24 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 1073;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static STOREASSEMBLYFILEGF LocalSignatureMetadataTokenTrademark(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		P_1 = 0;
		return null;
	}

	private unsafe static void AuthenticationTypegetReturnType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, string P_4)
	{
		InlineStringFullVersion = true;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[19]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[0] ^ 0x34);
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[2] ^ 0xE4);
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[4] ^ 0xFD);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[5] ^ 0xC2);
		((short[])P_3)[6] = 109;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[7] ^ 0x1D);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[9] ^ 0xA6);
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = 114;
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[13] ^ 0x7D);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[14] ^ 0x75);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[16] ^ 0x66);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref VARKINDModeGB.LocalSidAnonymousSid))[17] ^ 0x28);
		((short[])P_3)[18] = 32;
		logger.Error(new string((char[]?)value) + P_4);
		P_1 = 0;
	}

	private unsafe static void MethodReturnSecurityRulesAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = (null ?? ((Object)P_7).name ?? string.Empty).ToLowerInvariant();
		P_5 = text;
		string text2 = P_5;
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 104;
		((short[])P_3)[1] = 97;
		((short[])P_3)[2] = 105;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref HasThisToDecimal.TaskWaitEndCanRead))[3] ^ 0xDD);
		int num = (text2.Contains(new string((char[]?)value)) ? 1 : 0) * 4 + 168;
		P_0 = num;
	}

	private unsafe static void CastersetFaultActor(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[0] ^ 0x30);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[1] ^ 0xAF);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[2] ^ 0x58);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[3] ^ 0xFB);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[4] ^ 0xFA);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[6] ^ 0x41);
		((short[])P_3)[7] = 121;
		((short[])P_3)[8] = 112;
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value);
		string text2;
		if (!P_6)
		{
			object value2 = (obj = new char[6]);
			P_3 = obj;
			((short[])P_3)[0] = 79;
			((short[])P_3)[1] = 112;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MoveBufferAreaMetadataToken.VTBOOLNonPublic))[2] ^ 0x53);
			((short[])P_3)[3] = 113;
			((short[])P_3)[4] = 117;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MoveBufferAreaMetadataToken.VTBOOLNonPublic))[5] ^ 0x66);
			text2 = new string((char[]?)value2);
		}
		else
		{
			object value3 = (obj = new char[17]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[0] ^ 0x5A);
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[1] ^ 0x5E);
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[2] ^ 0xC7);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[3] ^ 0x10);
			((short[])P_3)[4] = 115;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[5] ^ 0x86);
			((short[])P_3)[6] = 97;
			((short[])P_3)[7] = 114;
			((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[8] ^ 0xA7);
			((short[])P_3)[9] = 110;
			((short[])P_3)[10] = 116;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[11] ^ 0x58);
			((short[])P_3)[12] = 117;
			((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[13] ^ 0x62);
			((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[14] ^ 0x36);
			((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[15] ^ 0xB2);
			((short[])P_3)[16] = 116;
			text2 = new string((char[]?)value3);
		}
		P_7.SetOverrideTag(text, text2);
		object value4 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[0] ^ 0x98);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[1] ^ 0x4B);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[2] ^ 0x69);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[3] ^ 0x32);
		((short[])P_3)[4] = 70;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[5] ^ 8);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[6] ^ 0x3E);
		((short[])P_3)[7] = 69;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[8] ^ 0x46);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[9] ^ 0x36);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[10] ^ 0x81);
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[12] ^ 0xCB);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[13] ^ 0xF8);
		((short[])P_3)[14] = 84;
		((short[])P_3)[15] = 82;
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[18] ^ 0x48);
		((short[])P_3)[19] = 80;
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = 82;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[22] ^ 0xD7);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[23] ^ 0x65);
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[24] ^ 0xB1);
		P_7.DisableKeyword(new string((char[]?)value4));
		P_7.renderQueue = (P_6 ? 2450 : 2000);
		P_7.enableInstancing = true;
		P_7.doubleSidedGI = true;
		P_1 = 0;
	}

	private static void LPWStrgetSkipVerification(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		getAddMethodMbcsString.Add(P_10);
		RemoveSurrogateFileAssociationEntry(((Object)P_10).name, P_10);
		RemoveSurrogateFileAssociationEntry(Path.GetFileNameWithoutExtension(P_7), P_10);
		P_1 = 4;
		P_2 = 371;
	}

	private static STOREASSEMBLYFILEGF GacMembershipConditionToSingle(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		STOREASSEMBLYFILEGF result = P_5;
		P_1 = 0;
		return result;
	}

	private static Texture guidsetDelegate(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		int num = ((!((Object)(object)P_7 == (Object)null)) ? 1 : 0) * 1 + 334;
		P_0 = num;
		Texture result = default;
		return result;
	}

	private static string setEventHandleExceptionHandlingClauses(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		string text = P_3.Substring(P_6, P_5 - P_6).TrimStart('0');
		P_7 = text;
		StringBuilder stringBuilder = P_4;
		string value;
		if (!string.IsNullOrEmpty(P_7))
		{
			value = P_7;
		}
		else
		{
			object obj;
			object value2 = (obj = new char[1]);
			P_8 = obj;
			((short[])P_8)[0] = 48;
			value = new string((char[]?)value2);
		}
		stringBuilder.Append(value);
		int num = ((P_5 < P_3.Length) ? 1 : 0) * -8 + 402;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void IsInfinityDefineGlobalVariable(SkinnedMeshRenderer renderer)
	{
		int num = 293;
		int num2 = 293;
		num2 = 293;
		int num3 = default;
		Bounds val = default;
		Vector3 val2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref val, ref val2, renderer);
		}
		num2 = 293;
	}

	private static void charPosGetPInvokeMap(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		List<getEncodedEnumTypeWaitCallback>.Enumerator enumerator = P_6.GetEnumerator();
		P_4 = enumerator;
		P_0 = 419;
	}

	private static void IntTypeInfoBuiltinPowerUsersSid(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		((Behaviour)P_6).enabled = false;
		P_6.runtimeAnimatorController = null;
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_4.Length) ? 1 : 0) * -4 + 305;
		P_0 = num2;
	}

	private static void IChannelDataStoreTypeAccessException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		BindReferenceToAssemblygetItems bindReferenceToAssemblygetItems = LargestWindowHeightGetInvalidFileNameChars[P_7];
		P_4 = bindReferenceToAssemblygetItems;
		P_0 = 506;
	}

	private static void JapaneseLunisolarCalendarActivationTypeName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		P_7.enableInstancing = true;
		P_7.doubleSidedGI = true;
		P_1 = 0;
	}

	private static void UniqueNullSid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_14.MaterialFolder)) ? 1 : 0) * 1 + 361;
		P_0 = num;
	}

	private unsafe static Transform RevokeObjectBoundReadOnlyDictionaryKeyEnumerator(Transform parent, string childName)
	{
		int num = 523;
		int num2 = 523;
		num2 = 523;
		Transform result = default;
		int num3 = default;
		int num4 = default;
		Transform val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref num4, ref val, parent, childName);
		}
		num2 = 523;
		return result;
	}

	private unsafe static Material AuditSuccessCMSSECTIONIDREGISTRYKEYSECTION(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected Obj, but got Unknown
		Material val = P_5;
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[1] ^ 0xA0);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[2] ^ 0xF5);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[6] ^ 0x8D);
		((short[])P_3)[7] = 105;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[8] ^ 0x75);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[15]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[1] ^ 0xD5);
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[4] ^ 0xF1);
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[6] ^ 0xC);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[7] ^ 0x6E);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 70;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[10] ^ 0xFB);
		((short[])P_3)[11] = 99;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[12] ^ 0xD1);
		((short[])P_3)[13] = 111;
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[14] ^ 0x50);
		array[1] = new string((char[]?)value2);
		float value3 = Mathf.Clamp01(ParallelForReplicatingTaskProtectedResources(P_12, 0f, array));
		string[] array2 = new string[1];
		object value4 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[0] ^ 0x2F);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[1] ^ 0x46);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[2] ^ 0xCF);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[6] ^ 0x63);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[7] ^ 0xD5);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[8] ^ 0x78);
		array2[0] = new string((char[]?)value4);
		getPropertiesGCHandleType(val, value3, array2);
		string[] array3 = new string[2];
		object value5 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 109;
		((short[])P_3)[3] = 111;
		((short[])P_3)[4] = 111;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 104;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = 115;
		array3[0] = new string((char[]?)value5);
		object value6 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[1] ^ 0x2A);
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[3] ^ 0x2E);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[4] ^ 0x1B);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[6] ^ 0xFB);
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[8] ^ 0xAB);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[9] ^ 0x8D);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[10] ^ 0x14);
		array3[1] = new string((char[]?)value6);
		float num = ParallelForReplicatingTaskProtectedResources(P_12, 0.35f, array3);
		P_11 = num;
		int num2 = ((!((Object)(object)P_12 != (Object)null)) ? 1 : 0) * 2 + 215;
		P_0 = num2;
		Material result = default;
		return result;
	}

	private static void STAGetOrAdd(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		P_3 = P_8;
		int num = 0;
		P_4 = num;
		P_0 = 451;
	}

	private unsafe static void lastCultureNamegetProperties(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[1] ^ 0x1A);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[2] ^ 0xFC);
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[5] ^ 0xAB);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref RemoteShutdownFImmediateBind.SizeConstsetParamNames))[6] ^ 0xAD);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 250;
		P_0 = num;
	}

	private static void SoapNameBlockSizeValue(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		P_1 = 0;
	}

	private static string OSXIMethodMessage(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		P_5 = P_11;
		int num = 0;
		P_6 = num;
		P_0 = 72;
		string result = default;
		return result;
	}

	private static void DividesetAll(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = LargestWindowHeightGetInvalidFileNameChars.Count - 1;
		P_3 = num;
		P_0 = 326;
	}

	private unsafe static bool getElementTypeCompare(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		Transform val = P_3;
		object obj;
		object value = (obj = new char[4]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getTryLengthGetter.EventProviderWriterEqual))[0] ^ 0x4C);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getTryLengthGetter.EventProviderWriterEqual))[1] ^ 0x81);
		((short[])P_4)[2] = 111;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getTryLengthGetter.EventProviderWriterEqual))[3] ^ 0xE3);
		bool result = (Object)(object)SpecifyKindMaxCharCount(val, new string((char[]?)value)) != (Object)null;
		P_1 = 0;
		return result;
	}

	private static bool InternalElementTypeEgetUtcTicks(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		P_1 = 0;
		return false;
	}

	private static void CriticalHandleZeroOrMinusOneIsInvalidPropertyBuilder(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		int num = ((P_5 != null) ? 1 : 0) * 1 + 81;
		P_0 = num;
	}

	private static void GetExtensionStatusLevel(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		string text = P_5[P_6];
		P_7 = text;
		int num = (string.IsNullOrWhiteSpace(P_7) ? 1 : 0) * 7 + 364;
		P_0 = num;
	}

	private static void SecurityContextGroupSid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		Transform transform = ((Component)P_11).transform;
		P_12 = transform;
		int num = (IConnectionPointTreatControlCAsInput(P_12) ? 1 : 0) * 2 + 85;
		P_0 = num;
	}

	private static void IReadOnlyDictionaryToIMapViewAdapterObjectUser(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		P_1 = 0;
	}

	private static Transform getErrorsUCOMIReflect(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Transform val = P_4[P_5];
		P_6 = val;
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 2 + 540;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private unsafe static void getSourceInterfaceAboveNormal(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[0] ^ 8);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[1] ^ 0x86);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[2] ^ 0xD2);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[6] ^ 0xF9);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[7] ^ 0xCF);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getLatencyModeChineseLunisolarCalendar.HasKeyGetIDispatchForObject))[8] ^ 0xFC);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 245;
		P_0 = num;
	}

	private unsafe static void KernelObjectgetSettings(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[51]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[0] ^ 0x80);
		((short[])P_9)[1] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[1] ^ 0x5C);
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[2] ^ 0xFB);
		((short[])P_9)[3] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[3] ^ 0x78);
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[4] ^ 0xC6);
		((short[])P_9)[5] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[5] ^ 0x16);
		((short[])P_9)[6] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[6] ^ 0x22);
		((short[])P_9)[7] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[7] ^ 0x68);
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[8] ^ 0x68);
		((short[])P_9)[9] = 116;
		((short[])P_9)[10] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[10] ^ 0xB8);
		((short[])P_9)[11] = 114;
		((short[])P_9)[12] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[12] ^ 0xDE);
		((short[])P_9)[13] = 111;
		((short[])P_9)[14] = 100;
		((short[])P_9)[15] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[15] ^ 0xBD);
		((short[])P_9)[16] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[16] ^ 0xCB);
		((short[])P_9)[17] = 93;
		((short[])P_9)[18] = 32;
		((short[])P_9)[19] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[19] ^ 0xD8);
		((short[])P_9)[20] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[20] ^ 0x5D);
		((short[])P_9)[21] = 110;
		((short[])P_9)[22] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[22] ^ 0xB9);
		((short[])P_9)[23] = 108;
		((short[])P_9)[24] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[24] ^ 0x8F);
		((short[])P_9)[25] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[25] ^ 3);
		((short[])P_9)[26] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[26] ^ 0x10);
		((short[])P_9)[27] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[27] ^ 0xCA);
		((short[])P_9)[28] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[28] ^ 0xB7);
		((short[])P_9)[29] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[29] ^ 0x7B);
		((short[])P_9)[30] = 114;
		((short[])P_9)[31] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[31] ^ 0xF);
		((short[])P_9)[32] = 97;
		((short[])P_9)[33] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[33] ^ 0xB1);
		((short[])P_9)[34] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[34] ^ 0xE8);
		((short[])P_9)[35] = 114;
		((short[])P_9)[36] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[36] ^ 0x77);
		((short[])P_9)[37] = 116;
		((short[])P_9)[38] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[38] ^ 0xDC);
		((short[])P_9)[39] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[39] ^ 0xB8);
		((short[])P_9)[40] = 110;
		((short[])P_9)[41] = 101;
		((short[])P_9)[42] = 100;
		((short[])P_9)[43] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[43] ^ 0x54);
		((short[])P_9)[44] = 110;
		((short[])P_9)[45] = 117;
		((short[])P_9)[46] = 108;
		((short[])P_9)[47] = 108;
		((short[])P_9)[48] = 58;
		((short[])P_9)[49] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[49] ^ 0x76);
		((short[])P_9)[50] = (short)(((byte*)Unsafe.AsPointer(ref ArraySortHelperDateTimeResult.getTodayParamNames))[50] ^ 0xF5);
		string text = new string((char[]?)value);
		string text2 = P_7;
		object value2 = (obj = new char[2]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyInformationcVars.AggregateDictionaryMuiResourceTypeIdIntIntegerIdsSize))[0] ^ 0x2D);
		((short[])P_9)[1] = 46;
		logger.Warning(text + text2 + new string((char[]?)value2));
		P_1 = 4;
		P_2 = 371;
	}

	private static void DictionaryEntrysetDisallowBindingRedirects(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Scene activeScene = SceneManager.GetActiveScene();
		P_3 = activeScene;
		int num = (((P_3.handle == GetExceptionPointersIBindableIterable) ? 1 : 0) + -1) * -1 * 1 + 29;
		P_0 = num;
	}

	private unsafe static void SetRootObjectStaticIndexRangePartitioner(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		Transform val = P_12;
		object obj;
		object value = (obj = new char[23]);
		P_8 = obj;
		((short[])P_8)[0] = 83;
		((short[])P_8)[1] = 105;
		((short[])P_8)[2] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[2] ^ 0x52);
		((short[])P_8)[3] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[3] ^ 0x2D);
		((short[])P_8)[4] = 117;
		((short[])P_8)[5] = 115;
		((short[])P_8)[6] = 95;
		((short[])P_8)[7] = 67;
		((short[])P_8)[8] = 117;
		((short[])P_8)[9] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[9] ^ 0xEB);
		((short[])P_8)[10] = 116;
		((short[])P_8)[11] = 111;
		((short[])P_8)[12] = 109;
		((short[])P_8)[13] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[13] ^ 0x2E);
		((short[])P_8)[14] = 99;
		((short[])P_8)[15] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[15] ^ 0xF1);
		((short[])P_8)[16] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[16] ^ 0x4A);
		((short[])P_8)[17] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[17] ^ 0xE8);
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[18] ^ 0xBF);
		((short[])P_8)[19] = 111;
		((short[])P_8)[20] = 100;
		((short[])P_8)[21] = (short)(((byte*)Unsafe.AsPointer(ref BrtrueSProcessorValid.JAPANESELUNISOLARgetIsMetric))[21] ^ 0x8D);
		((short[])P_8)[22] = 108;
		int num = (((Object)(object)RevokeObjectBoundReadOnlyDictionaryKeyEnumerator(val, new string((char[]?)value)) != (Object)null) ? 1 : 0) * 1 + 86;
		P_0 = num;
	}

	private static bool IsHeldgetPreviousApplicationIdentity(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -13 + 291;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Material StoreCategoryEnumerationAclRevisionDS(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_9 != (Object)null)) ? 1 : 0) * 1 + 211;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void ArgumentOutOfRangeInvalidThresholdSetFlags(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		P_6 = P_12;
		int num = 0;
		P_7 = num;
		P_0 = 486;
	}

	private unsafe static bool getIsByRefGetTypeLibName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		object obj;
		object value = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 80;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref getAsRDigitShapes.ShortEnumEqualityComparerLeftWindows))[1] ^ 0x5E);
		((short[])P_6)[2] = 101;
		((short[])P_6)[3] = 102;
		((short[])P_6)[4] = 97;
		((short[])P_6)[5] = 98;
		((short[])P_6)[6] = 32;
		((short[])P_6)[7] = 39;
		string text = new string((char[]?)value);
		string text2 = P_12;
		object value2 = (obj = new char[29]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[0] ^ 0x67);
		((short[])P_6)[1] = 32;
		((short[])P_6)[2] = 104;
		((short[])P_6)[3] = 97;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[4] ^ 0xB6);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[5] ^ 0xAC);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[6] ^ 0xB3);
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[8] ^ 0xDD);
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[9] ^ 0xAA);
		((short[])P_6)[10] = 101;
		((short[])P_6)[11] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[11] ^ 0xDA);
		((short[])P_6)[12] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[12] ^ 0xF6);
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[13] ^ 0x6F);
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[14] ^ 0x93);
		((short[])P_6)[15] = 101;
		((short[])P_6)[16] = 114;
		((short[])P_6)[17] = 32;
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[18] ^ 0x61);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[19] ^ 0xEF);
		((short[])P_6)[20] = 109;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[21] ^ 0xF5);
		((short[])P_6)[22] = 111;
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[23] ^ 0xF5);
		((short[])P_6)[24] = 101;
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[25] ^ 0x1F);
		((short[])P_6)[26] = 116;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[27] ^ 0x62);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref HebrewCalendarDisableFilter.MethodInfosetBufferHeight))[28] ^ 0x36);
		getOEMCodePageOnFinalRelease(text + text2 + new string((char[]?)value2));
		IDispatchImplAttributegetIsNestedPublic = null;
		P_1 = 0;
		return false;
	}

	private unsafe static void SendDemanded(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[0] ^ 0x6A);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[3] ^ 0x30);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[4] ^ 0xA2);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetInstanceHashHelpers.ResourceEnumeratorByteArray))[5] ^ 0x30);
		((short[])P_3)[6] = 101;
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 189;
		P_0 = num;
	}

	private unsafe static void NotSupportedSortedListNestedWriteTail(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		P_11 = P_3;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[51]);
		P_9 = obj;
		((short[])P_9)[0] = 91;
		((short[])P_9)[1] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[1] ^ 0xE5);
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[2] ^ 0xFA);
		((short[])P_9)[3] = 115;
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[4] ^ 0x7A);
		((short[])P_9)[5] = 111;
		((short[])P_9)[6] = 109;
		((short[])P_9)[7] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[7] ^ 0xBE);
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[8] ^ 0xC0);
		((short[])P_9)[9] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[9] ^ 0xE4);
		((short[])P_9)[10] = 111;
		((short[])P_9)[11] = 114;
		((short[])P_9)[12] = 77;
		((short[])P_9)[13] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[13] ^ 0xFF);
		((short[])P_9)[14] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[14] ^ 0x59);
		((short[])P_9)[15] = 101;
		((short[])P_9)[16] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[16] ^ 0x7A);
		((short[])P_9)[17] = 93;
		((short[])P_9)[18] = 32;
		((short[])P_9)[19] = 70;
		((short[])P_9)[20] = 97;
		((short[])P_9)[21] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[21] ^ 0x28);
		((short[])P_9)[22] = 108;
		((short[])P_9)[23] = 101;
		((short[])P_9)[24] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[24] ^ 0xC3);
		((short[])P_9)[25] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[25] ^ 0x4A);
		((short[])P_9)[26] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[26] ^ 0x6A);
		((short[])P_9)[27] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[27] ^ 0x59);
		((short[])P_9)[28] = 32;
		((short[])P_9)[29] = 108;
		((short[])P_9)[30] = 111;
		((short[])P_9)[31] = 97;
		((short[])P_9)[32] = 100;
		((short[])P_9)[33] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[33] ^ 0x34);
		((short[])P_9)[34] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[34] ^ 0x37);
		((short[])P_9)[35] = 117;
		((short[])P_9)[36] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[36] ^ 8);
		((short[])P_9)[37] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[37] ^ 0xB4);
		((short[])P_9)[38] = 108;
		((short[])P_9)[39] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[39] ^ 0xAC);
		((short[])P_9)[40] = 32;
		((short[])P_9)[41] = 109;
		((short[])P_9)[42] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[42] ^ 0x84);
		((short[])P_9)[43] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[43] ^ 4);
		((short[])P_9)[44] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[44] ^ 0x2C);
		((short[])P_9)[45] = 114;
		((short[])P_9)[46] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[46] ^ 0xFC);
		((short[])P_9)[47] = 97;
		((short[])P_9)[48] = 108;
		((short[])P_9)[49] = (short)(((byte*)Unsafe.AsPointer(ref setServerIdentityObjectGrantedSet.ReleaseWriterLockSetCanceled))[49] ^ 0xB1);
		((short[])P_9)[50] = 39;
		string text = new string((char[]?)value);
		string text2 = P_7;
		object value2 = (obj = new char[3]);
		P_9 = obj;
		((short[])P_9)[0] = 39;
		((short[])P_9)[1] = 58;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref getRenewalTimePadRight.ConvertTimeDoNotIgnoreWhiteSpaces))[2] ^ 0x10);
		logger.Warning(text + text2 + new string((char[]?)value2) + P_11.Message);
		P_1 = 4;
		P_2 = 371;
	}

	private static void FrameworkDescriptionGenericTypeParameterBuilder(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		int num = ((P_11 != null) ? 1 : 0) * 1 + 428;
		P_0 = num;
	}

	private static bool getMinSizeIsLower(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		int num = ((!((Object)(object)IDispatchImplAttributegetIsNestedPublic == (Object)null)) ? 1 : 0) * 1 + 50;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void LockCookieImpersonationLevel(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		P_6.SetTexture(P_5, P_7);
		P_1 = 0;
	}

	private static bool setNegativeInfinitySymbolGetUninitializedObject(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		int num = ((!((Object)(object)IDispatchImplAttributegetIsNestedPublic != (Object)null)) ? 1 : 0) * 1 + 32;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static bool ResourceManagerNeutralResourceAttributeMissingAbbreviatedMonthGenitiveNames(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		P_13 = new DefaultInterpolatedStringHandler(66, 2);
		object obj;
		object value = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 80;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref IComparerTypeId.getDynamicBaseopInequality))[1] ^ 0x42);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref IComparerTypeId.getDynamicBaseopInequality))[2] ^ 0xB8);
		((short[])P_6)[3] = 102;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref IComparerTypeId.getDynamicBaseopInequality))[4] ^ 0xE1);
		((short[])P_6)[5] = 98;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref IComparerTypeId.getDynamicBaseopInequality))[6] ^ 0x5B);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref IComparerTypeId.getDynamicBaseopInequality))[7] ^ 0xAF);
		P_13.AppendLiteral(new string((char[]?)value));
		P_13.AppendFormatted(P_18.PrefabName);
		object value2 = (obj = new char[50]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[0] ^ 0x52);
		((short[])P_6)[1] = 32;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[2] ^ 0xB4);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[3] ^ 0xBA);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[4] ^ 0xB8);
		((short[])P_6)[5] = 32;
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[6] ^ 0xCF);
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[8] ^ 0xC8);
		((short[])P_6)[9] = 32;
		((short[])P_6)[10] = 102;
		((short[])P_6)[11] = 111;
		((short[])P_6)[12] = 117;
		((short[])P_6)[13] = 110;
		((short[])P_6)[14] = 100;
		((short[])P_6)[15] = 46;
		((short[])P_6)[16] = 32;
		((short[])P_6)[17] = 69;
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[18] ^ 0x1C);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[19] ^ 0xB4);
		((short[])P_6)[20] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[20] ^ 0xA1);
		((short[])P_6)[21] = 99;
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[22] ^ 0x5F);
		((short[])P_6)[23] = 101;
		((short[])P_6)[24] = 100;
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[25] ^ 0x29);
		((short[])P_6)[26] = 65;
		((short[])P_6)[27] = 115;
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[28] ^ 0x6E);
		((short[])P_6)[29] = 101;
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[30] ^ 0xFD);
		((short[])P_6)[31] = 115;
		((short[])P_6)[32] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[32] ^ 0x3D);
		((short[])P_6)[33] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[33] ^ 0x19);
		((short[])P_6)[34] = 105;
		((short[])P_6)[35] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[35] ^ 0xE0);
		((short[])P_6)[36] = 105;
		((short[])P_6)[37] = 117;
		((short[])P_6)[38] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[38] ^ 0xB8);
		((short[])P_6)[39] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[39] ^ 0xFF);
		((short[])P_6)[40] = 50;
		((short[])P_6)[41] = 47;
		((short[])P_6)[42] = 80;
		((short[])P_6)[43] = 114;
		((short[])P_6)[44] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[44] ^ 0x1C);
		((short[])P_6)[45] = 102;
		((short[])P_6)[46] = 97;
		((short[])P_6)[47] = 98;
		((short[])P_6)[48] = (short)(((byte*)Unsafe.AsPointer(ref ICustomMarshalerFinish.ProcessorArchitectureaddReflectionOnlyAssemblyResolve))[48] ^ 0xAA);
		((short[])P_6)[49] = 47;
		P_13.AppendLiteral(new string((char[]?)value2));
		P_13.AppendFormatted(P_18.PrefabName);
		object value3 = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = 46;
		((short[])P_6)[1] = 112;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref BodyEndRefFlags.IgnoreWidthReAllocHGlobal))[2] ^ 0x15);
		((short[])P_6)[3] = 101;
		((short[])P_6)[4] = 102;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref BodyEndRefFlags.IgnoreWidthReAllocHGlobal))[5] ^ 0xD3);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref BodyEndRefFlags.IgnoreWidthReAllocHGlobal))[6] ^ 0xB9);
		((short[])P_6)[7] = 46;
		P_13.AppendLiteral(new string((char[]?)value3));
		getOEMCodePageOnFinalRelease(P_13.ToStringAndClear());
		P_1 = 0;
		return false;
	}

	private static string getAttributeStringgetSkipVerificationInFullTrust(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		string name = ((Object)P_6).name;
		P_4 = name;
		Transform parent = P_6.parent;
		P_5 = parent;
		P_0 = 549;
		string result = default;
		return result;
	}

	private static void KeyedHashAlgorithmcbSize(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		P_3 = P_7;
		int num = 0;
		P_4 = num;
		P_0 = 469;
	}

	private unsafe static Shader EventWaitHandlePOLICYCREATEPRIVILEGE()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref GetDecimalDigitValueMediaNext.TypeRefInsufficientMemoryException);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 252;
		int num4 = 252;
		num4 = 252;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		Shader result = default;
		int num26 = default;
		object obj3 = default;
		string[] array6 = default;
		int num27 = default;
		Shader val = default;
		List<Material>.Enumerator enumerator = default;
		Material val2 = default;
		Shader val3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 1077:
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
							num10 = *(int*)(ptr + 160 + num9 * 40 + 24 + num2);
							num11 = *(int*)(ptr + 160 + num9 * 40 + 16 + num2);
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
						int num13 = *(int*)(ptr + 160 + num12 * 40 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[4] == 1)
								{
									int num16 = (int)array[0];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 64 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 280 + num9 * 80 + 48 + num2);
											num7 = *(int*)(ptr + 280 + num9 * 80 + 32 + num2);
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
										num12 = *(int*)(ptr + 280 + num13 * 80 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[3];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[7];
									if (num19 != 0 && num19 != 1 && num19 == 2)
									{
										break;
									}
									int num20 = (int)array[0];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 64 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 280 + num9 * 80 + 48 + num2);
											num11 = *(int*)(ptr + 280 + num9 * 80 + 32 + num2);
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
										num13 = *(int*)(ptr + 280 + num12 * 80 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[3];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 32 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 40 + num2);
									if (3 != num8)
									{
										goto IL_0725;
									}
									num7 = *(int*)(ptr + num6 + num2);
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
											num6 = *(int*)(ptr + num6 + 64 + num2);
											continue;
										}
									}
									goto IL_078a;
								}
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_0653;
							IL_0725:
							if (2 != num8)
							{
								num14 = *(int*)(ptr + num14 + 40 + num2);
								continue;
							}
							goto IL_08a6;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[0] + 64 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 40 + num2);
							if (3 != num22)
							{
								goto IL_0204;
							}
							num14 = *(int*)(ptr + num5 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[5]))
								{
									num5 = *(int*)(ptr + num5 + 64 + num2);
									continue;
								}
							}
							goto IL_025c;
						}
						goto IL_0416;
						IL_0416:
						array = (object[])array[3];
						ex = (Exception)array4[5];
						num23 = (int)array4[6];
						continue;
						IL_078a:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 48 + num2) + 40 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 72 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[4] = 0;
								array4[3] = array;
								array4[5] = ex;
								array4[6] = num15;
								array4[0] = num18;
								array4[7] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + 72 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 72 + num2);
								array4 = new object[8];
								array4[4] = 0;
								array4[3] = array;
								array4[5] = ex;
								array4[6] = num15;
								array4[0] = num9;
								array4[2] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 72 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 40 + num2);
						}
						break;
						IL_025c:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 48 + num2) + 40 + num2);
						num15 = (int)array4[6];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 72 + num2);
								ex2 = (Exception)array4[5];
								array = (object[])array[3];
								array5 = new object[8];
								array5[4] = 0;
								array5[3] = array;
								array5[5] = array4[5];
								array5[6] = (int)array4[6];
								array5[0] = num13;
								array5[7] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + 72 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 72 + num2);
								array = (object[])array[3];
								array5 = new object[8];
								array5[4] = 0;
								array5[3] = array;
								array5[5] = array4[5];
								array5[6] = (int)array4[6];
								array5[0] = num19;
								array5[2] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 72 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 40 + num2);
						}
						break;
						IL_08a6:
						num24 = *(int*)(ptr + num6 + 56 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[4] = 0;
						array4[3] = array;
						array4[5] = ex;
						array4[6] = num15;
						array4[0] = num6;
						array4[7] = 2;
						array = array4;
						num3 = *(int*)(ptr + num6 + 56 + num2);
						break;
						IL_0653:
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
							num13 = *(int*)(ptr + num13 + 40 + num2);
						}
						num18 = *(int*)(ptr + num12 + 72 + num2);
						array4 = new object[8];
						array4[4] = 0;
						array4[3] = array;
						array4[5] = ex;
						array4[6] = num15;
						array4[0] = -1;
						array4[2] = -1;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + 72 + num2);
						break;
						IL_0204:
						if (2 != num22)
						{
							goto IL_0416;
						}
						num6 = *(int*)(ptr + num5 + 56 + num2);
						ex2 = (Exception)array4[5];
						array = (object[])array[3];
						array5 = new object[8];
						array5[4] = 0;
						array5[3] = array;
						array5[5] = array4[5];
						array5[6] = (int)array4[6];
						array5[0] = num5;
						array5[7] = 2;
						array = array5;
						num3 = *(int*)(ptr + num5 + 56 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					int num28;
					int num19;
					int num9;
					int num15;
					int num10;
					int num22;
					int num14;
					switch (num4)
					{
					case 0:
						num4 = 252;
						return result;
					case 3:
						num4 = 252;
						if ((int)array[4] != 1)
						{
							num10 = (int)array[2];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 48 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[0] + 48 + num2) + 40 + num2);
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
									Exception ex3 = (Exception)array[5];
									num19 = *(int*)(ptr + num10 + 72 + num2);
									ex2 = ex3;
									array = (object[])array[3];
									object[] array4 = new object[8];
									array4[4] = 0;
									array4[3] = array;
									array4[5] = ex3;
									array4[0] = num10;
									array4[7] = 0;
									array = array4;
									num3 = *(int*)(ptr + num10 + 72 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 72 + num2);
									array[0] = num9;
									array[7] = 1;
									num3 = *(int*)(ptr + num9 + 72 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 40 + num2);
							}
							continue;
						}
						num14 = (int)array[1];
						array = (object[])array[3];
						num28 = num14;
						break;
					case 4:
						num4 = 252;
						num9 = num26;
						num28 = num9;
						break;
					default:
						result = ((delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref obj3, ref array6, ref num27, ref val, ref enumerator, ref val2, ref val3);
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
						num7 = *(int*)(ptr + 160 + num6 * 40 + 24 + num2);
						num8 = *(int*)(ptr + 160 + num6 * 40 + 16 + num2);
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
					num19 = *(int*)(ptr + 160 + num15 * 40 + num2);
					int num13 = num19;
					num8 = num28;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 160 + num5 * 40 + 24 + num2);
						num22 = *(int*)(ptr + 160 + num5 * 40 + 16 + num2);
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
					num9 = *(int*)(ptr + 160 + num15 * 40 + num2);
					num19 = num9;
					num22 = num28;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 280 + num6 * 80 + 48 + num2);
						num8 = *(int*)(ptr + 280 + num6 * 80 + 32 + num2);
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
					num10 = *(int*)(ptr + 280 + num15 * 80 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[4] != 1)
						{
							int num29 = (int)array[0];
							int num30;
							if (num13 == -1)
							{
								num30 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 64 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 280 + num6 * 80 + 48 + num2);
									num14 = *(int*)(ptr + 280 + num6 * 80 + 32 + num2);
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
								num15 = *(int*)(ptr + 280 + num10 * 80 + num2);
								num30 = num15;
							}
							if (num29 == num30)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 40 + num2);
										continue;
									}
									goto IL_0b51;
								}
								num3 = num28;
								break;
							}
							if ((int)array[0] == num9)
							{
								num3 = num28;
								break;
							}
							array = (object[])array[3];
							continue;
						}
						num22 = num19;
						while (num22 != num13)
						{
							if (num22 != -1)
							{
								num22 = *(int*)(ptr + num22 + 40 + num2);
								continue;
							}
							goto IL_0c19;
						}
						num3 = num28;
						break;
						IL_0b51:
						num10 = *(int*)(ptr + num13 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 72 + num2);
							object[] array4 = new object[8];
							array4[4] = 1;
							array4[3] = array;
							array4[1] = num28;
							array4[0] = num10;
							array4[7] = 1;
							array = array4;
							num3 = *(int*)(ptr + num10 + 72 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 40 + num2);
						continue;
						IL_0c19:
						num14 = *(int*)(ptr + num13 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 72 + num2);
							object[] array4 = new object[8];
							array4[4] = 1;
							array4[3] = array;
							array4[1] = num28;
							array4[0] = num14;
							array4[7] = 1;
							array = array4;
							num3 = *(int*)(ptr + num14 + 72 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 40 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 1077;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void DescriptionGetXmlTypeForInteropType(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, Texture P_7, string[] P_8)
	{
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 2 + 444;
		P_0 = num;
	}

	private static void getExceptionFallbacksetAllowMultiple(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		int num = (((P_4 < 0) ? 1 : 0) + -1) * -1 * -7 + 321;
		P_0 = num;
	}

	private static void PortablePdbWaiting(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		Object.Destroy((Object)(object)P_6);
		int num = (P_5.MoveNext() ? 1 : 0) * -4 + 520;
		P_0 = num;
	}

	private static string RequestedExecutionLevelAssemblyReferenceDependentAssemblyFlags(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		char c = P_5[P_6];
		P_7 = c;
		int num = ((!char.IsLetterOrDigit(P_7)) ? 1 : 0) * 1 + 387;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void FlushAsyncgetIsGenericPar(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref TraceLoggingDataCollectorReferenceTypeConstraint.LegalBlockSizesPermissionSet))[0] ^ 0x41);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref TraceLoggingDataCollectorReferenceTypeConstraint.LegalBlockSizesPermissionSet))[1] ^ 0xEE);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref TraceLoggingDataCollectorReferenceTypeConstraint.LegalBlockSizesPermissionSet))[5] ^ 0x2C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref TraceLoggingDataCollectorReferenceTypeConstraint.LegalBlockSizesPermissionSet))[6] ^ 0x72);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref TraceLoggingDataCollectorReferenceTypeConstraint.LegalBlockSizesPermissionSet))[7] ^ 0xCE);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 239;
		P_0 = num;
	}

	private unsafe static void precisionTokenType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getClassNamememidConstructor.NumberBufferToDecimalNegativeInfinitySymbol))[0] ^ 0x8A);
		((short[])P_3)[1] = 97;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getClassNamememidConstructor.NumberBufferToDecimalNegativeInfinitySymbol))[3] ^ 0xDB);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 3 + 169;
		P_0 = num;
	}

	private unsafe static bool RevertPermitOnlySupportUrl(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		object obj;
		object value = (obj = new char[29]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[0] ^ 0x26);
		((short[])P_6)[1] = 111;
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[2] ^ 0x9E);
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[3] ^ 0x46);
		((short[])P_6)[4] = 65;
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[5] ^ 0xA6);
		((short[])P_6)[6] = 115;
		((short[])P_6)[7] = 101;
		((short[])P_6)[8] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[8] ^ 0xF6);
		((short[])P_6)[9] = 32;
		((short[])P_6)[10] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[10] ^ 0x47);
		((short[])P_6)[11] = 101;
		((short[])P_6)[12] = 116;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[13] ^ 0xE0);
		((short[])P_6)[14] = 114;
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[15] ^ 0x9B);
		((short[])P_6)[16] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[16] ^ 0x97);
		((short[])P_6)[17] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[17] ^ 0xA8);
		((short[])P_6)[18] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[18] ^ 0x15);
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[19] ^ 0xEE);
		((short[])P_6)[20] = 117;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[21] ^ 0xEE);
		((short[])P_6)[22] = 108;
		((short[])P_6)[23] = 32;
		((short[])P_6)[24] = 102;
		((short[])P_6)[25] = 111;
		((short[])P_6)[26] = 114;
		((short[])P_6)[27] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[27] ^ 0x3A);
		((short[])P_6)[28] = (short)(((byte*)Unsafe.AsPointer(ref ForEachImport.getManifestHashGetPermission))[28] ^ 0xCD);
		string text = new string((char[]?)value);
		string text2 = P_12;
		object value2 = (obj = new char[2]);
		P_6 = obj;
		((short[])P_6)[0] = 39;
		((short[])P_6)[1] = 46;
		getOEMCodePageOnFinalRelease(text + text2 + new string((char[]?)value2));
		P_1 = 0;
		return false;
	}

	private static Texture getStateIConnectionPoint(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_7.HasProperty(P_5)) ? 1 : 0) * 2 + 337;
		P_0 = num;
		Texture result = default;
		return result;
	}

	private unsafe static void StringTypeInfoGetMachineStoreForDomain(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref LiveActivitiesManualResetEvent.ResourceScopeIDispatchConstantAttribute))[0] ^ 0x99);
		((short[])P_3)[1] = 65;
		((short[])P_3)[2] = 76;
		((short[])P_3)[3] = 80;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref LiveActivitiesManualResetEvent.ResourceScopeIDispatchConstantAttribute))[4] ^ 0xA9);
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = 69;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref LiveActivitiesManualResetEvent.ResourceScopeIDispatchConstantAttribute))[8] ^ 0x90);
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref LiveActivitiesManualResetEvent.ResourceScopeIDispatchConstantAttribute))[10] ^ 0x67);
		((short[])P_3)[11] = 79;
		((short[])P_3)[12] = 78;
		P_8.DisableKeyword(new string((char[]?)value));
		int num = ((!P_5) ? 1 : 0) * 9 + 238;
		P_0 = num;
	}

	private static void TSDynamicResolver(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		int num = ((P_10 < P_9.Length) ? 1 : 0) * -6 + 89;
		P_0 = num;
	}

	private static Transform SEPSecondSuffComDefaultInterfaceAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!string.Equals(((Object)P_4).name, P_6, StringComparison.OrdinalIgnoreCase)) ? 1 : 0) * 1 + 529;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static void getPssKeyContainerPermissionAccessEntryEnumerator(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		int num = ((P_7 != null) ? 1 : 0) * 1 + 455;
		P_0 = num;
	}

	private static void LeftAltPressedSerializationObjectManager(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Vector2 textureScale = P_10.GetTextureScale(P_8);
		P_3 = textureScale;
		Vector2 textureOffset = P_10.GetTextureOffset(P_8);
		P_4 = textureOffset;
		bool flag = true;
		P_5 = flag;
		P_0 = 480;
	}

	private static Material IMPFASTFLOWVARFLAGFREQUESTEDIT(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref Material P_4, string P_5)
	{
		string text = ActionYield(P_5);
		P_3 = text;
		int num = (string.IsNullOrEmpty(P_3) ? 1 : 0) * 3 + 202;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void AddAssemblyEvidenceStubHelpers(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		P_1 = 4;
		P_2 = 522;
	}

	private static void OptionsAssemblyDefaultAliasAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		P_1 = 0;
	}

	private static void BeginReadInvalidOperationException(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_4.Length) ? 1 : 0) * -4 + 305;
		P_0 = num2;
	}

	private unsafe static void LazyCancellationSEPLocalTimeMark(Material material, Color color, params string[] propertyNames)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int num = 453;
		int num2 = 453;
		num2 = 453;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, material, propertyNames, color);
		}
		num2 = 453;
	}

	private static void CurrencyPositivePatternAddString(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = ((P_12 != null) ? 1 : 0) * 1 + 474;
		P_0 = num;
	}

	private unsafe static void TEraTokensetTreatControlCAsInput(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[2] ^ 0x44);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[3] ^ 0x8B);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[4] ^ 0xF2);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[5] ^ 0x2B);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref setAssemblyNameTimeZoneInfoComparer.IsInheritedCodePageEncoding))[7] ^ 0xE7);
		((short[])P_3)[8] = 100;
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 243;
		P_0 = num;
	}

	private static float BinaryReaderUCOMIEnumerable(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		float result = P_6.GetFloat(P_5);
		P_1 = 0;
		return result;
	}

	private static Transform NegativeSignCheckSubTreeReadPermission(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		P_1 = 0;
		return null;
	}

	private unsafe static void ModifierSymbolStreamingContextStates(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref RegistryKeyResolveNamespace.setPriorityNotVisibleByDefault))[0] ^ 0x96);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = 99;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref RegistryKeyResolveNamespace.setPriorityNotVisibleByDefault))[7] ^ 1);
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 187;
		P_0 = num;
	}

	private static float getMinorRevisiongetFirstPermissionThatFailed(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 357;
		P_0 = num2;
		float result = default;
		return result;
	}

	private static Material EventLevelAceFlags(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		Material val = InspectableArraySameMachine(P_7, null);
		P_3 = val;
		int num = ((!((Object)(object)P_3 == (Object)null)) ? 1 : 0) * 1 + 139;
		P_0 = num;
		Material result = default;
		return result;
	}

	private unsafe static void BootstrapContextassemblyName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 68;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref InitializeArrayFormatBadDateTimeCalendar.DeleteTimersetLabel))[3] ^ 0xF8);
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref InitializeArrayFormatBadDateTimeCalendar.DeleteTimersetLabel))[8] ^ 0x2B);
		P_7.SetFloat(new string((char[]?)value), 0f);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[0] ^ 0x30);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[1] ^ 0xAF);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[2] ^ 0x58);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[3] ^ 0xFB);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[4] ^ 0xFA);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref EventProviderFormatBadDateTimeCalendar.ActivityControlLUNARETOKOR))[6] ^ 0x41);
		((short[])P_3)[7] = 121;
		((short[])P_3)[8] = 112;
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value2);
		string text2;
		if (!P_6)
		{
			object value3 = (obj = new char[6]);
			P_3 = obj;
			((short[])P_3)[0] = 79;
			((short[])P_3)[1] = 112;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MoveBufferAreaMetadataToken.VTBOOLNonPublic))[2] ^ 0x53);
			((short[])P_3)[3] = 113;
			((short[])P_3)[4] = 117;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MoveBufferAreaMetadataToken.VTBOOLNonPublic))[5] ^ 0x66);
			text2 = new string((char[]?)value3);
		}
		else
		{
			object value4 = (obj = new char[17]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[0] ^ 0x5A);
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[1] ^ 0x5E);
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[2] ^ 0xC7);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[3] ^ 0x10);
			((short[])P_3)[4] = 115;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[5] ^ 0x86);
			((short[])P_3)[6] = 97;
			((short[])P_3)[7] = 114;
			((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[8] ^ 0xA7);
			((short[])P_3)[9] = 110;
			((short[])P_3)[10] = 116;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[11] ^ 0x58);
			((short[])P_3)[12] = 117;
			((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[13] ^ 0x62);
			((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[14] ^ 0x36);
			((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref MatchExactVersionGetMaxCharCount.CurrentCultureEndNoGCRegionStatus))[15] ^ 0xB2);
			((short[])P_3)[16] = 116;
			text2 = new string((char[]?)value4);
		}
		P_7.SetOverrideTag(text, text2);
		object value5 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[0] ^ 0x98);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[1] ^ 0x4B);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[2] ^ 0x69);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[3] ^ 0x32);
		((short[])P_3)[4] = 70;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[5] ^ 8);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[6] ^ 0x3E);
		((short[])P_3)[7] = 69;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[8] ^ 0x46);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[9] ^ 0x36);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[10] ^ 0x81);
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[12] ^ 0xCB);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[13] ^ 0xF8);
		((short[])P_3)[14] = 84;
		((short[])P_3)[15] = 82;
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[18] ^ 0x48);
		((short[])P_3)[19] = 80;
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = 82;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[22] ^ 0xD7);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[23] ^ 0x65);
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref getIsValueTypeCreateFlags.GetSizeMaxsetNaNSymbol))[24] ^ 0xB1);
		P_7.DisableKeyword(new string((char[]?)value5));
		P_7.renderQueue = (P_6 ? 2450 : 2000);
		P_7.enableInstancing = true;
		P_7.doubleSidedGI = true;
		P_1 = 0;
	}

	private static string AutoResetEventResourceManagerFoundResourceSetInCache(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref Transform P_5, Transform P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = (((Object)(object)P_5 != (Object)null) ? 1 : 0) * -2 + 550;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void UCOMIEnumVARIANTmethodName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		Animator[] array = P_5;
		P_9 = array;
		int num = 0;
		P_10 = num;
		P_0 = 88;
	}

	private static void GetEncodingNeverCloseOverNull(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		IsHomogenousgetLocalType();
		int num = (bstrSourceModeJIS(CBCSponsorInfo) ? 1 : 0) * 1 + 17;
		P_0 = num;
	}

	private static void MVIDgetParamTypes(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 3 + 219;
		P_0 = num;
	}

	private static void wFuncFlagsSpecifyKind(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_8.Length) ? 1 : 0) * -4 + 312;
		P_0 = num2;
	}

	private unsafe static void RegistrationServicesEmitWriteLine(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[0] ^ 0xF3);
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = 110;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[3] ^ 3);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[4] ^ 0xE);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[5] ^ 0xA2);
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref RemotingServicesTokenInformationClass.PureAttributeStrongNameFreeBuffer))[7] ^ 0xF0);
		((short[])P_3)[8] = 112;
		((short[])P_3)[9] = 101;
		string text = new string((char[]?)value);
		string text2;
		if (!P_4)
		{
			object value2 = (obj = new char[6]);
			P_3 = obj;
			((short[])P_3)[0] = 79;
			((short[])P_3)[1] = 112;
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[2] ^ 0x82);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[3] ^ 0x5D);
			((short[])P_3)[4] = 117;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getNamespaceIntSizedArray.CreateGlobalFunctionsGetUrlsForObject))[5] ^ 0x76);
			text2 = new string((char[]?)value2);
		}
		else
		{
			object value3 = (obj = new char[17]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[0] ^ 0xFE);
			((short[])P_3)[1] = 114;
			((short[])P_3)[2] = 97;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[3] ^ 0x13);
			((short[])P_3)[4] = 115;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[5] ^ 0x77);
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[6] ^ 0x66);
			((short[])P_3)[7] = 114;
			((short[])P_3)[8] = 101;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[9] ^ 0x9C);
			((short[])P_3)[10] = 116;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[11] ^ 0x92);
			((short[])P_3)[12] = 117;
			((short[])P_3)[13] = 116;
			((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[14] ^ 0x8E);
			((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref getFullTypeNamePrepareConstrainedRegionsNoOP.getBinderHasNeutralResources))[15] ^ 0x57);
			((short[])P_3)[16] = 116;
			text2 = new string((char[]?)value3);
		}
		P_8.SetOverrideTag(text, text2);
		object value4 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[0] ^ 0x4A);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 85;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[3] ^ 0xF3);
		((short[])P_3)[4] = 70;
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[6] ^ 0x12);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[7] ^ 0x79);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[8] ^ 0x62);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[9] ^ 0x61);
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[12] ^ 0xE4);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[13] ^ 0xA8);
		((short[])P_3)[14] = 84;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[15] ^ 0xA6);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[16] ^ 0x4F);
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[18] ^ 0xCE);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[19] ^ 0xB9);
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = 82;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[22] ^ 0xB4);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref WritableTypeCreateActContextFromCategoryInstance.viewEnableEvent))[23] ^ 0xB6);
		((short[])P_3)[24] = 84;
		P_8.DisableKeyword(new string((char[]?)value4));
		P_8.renderQueue = (P_4 ? 2450 : 2000);
		P_1 = 0;
	}

	private unsafe static void EndfilterPinvokeOLE(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref object P_4)
	{
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		object value = (obj = new char[23]);
		P_3 = obj;
		((short[])P_3)[0] = 83;
		((short[])P_3)[1] = 105;
		((short[])P_3)[2] = 114;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 117;
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = 95;
		((short[])P_3)[7] = 67;
		((short[])P_3)[8] = 117;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = 116;
		((short[])P_3)[11] = 111;
		((short[])P_3)[12] = 109;
		((short[])P_3)[13] = 65;
		((short[])P_3)[14] = 99;
		((short[])P_3)[15] = 116;
		((short[])P_3)[16] = 111;
		((short[])P_3)[17] = 114;
		((short[])P_3)[18] = 77;
		((short[])P_3)[19] = 111;
		((short[])P_3)[20] = 100;
		((short[])P_3)[21] = 101;
		((short[])P_3)[22] = 108;
		LiveActivitiesPackForNative = new string((char[]?)value);
		STOREASSEMBLYFILEGF[] array = new STOREASSEMBLYFILEGF[3];
		object obj2;
		object value2 = (obj2 = new char[4]);
		P_4 = obj2;
		((short[])P_4)[0] = 78;
		((short[])P_4)[1] = 111;
		((short[])P_4)[2] = 110;
		((short[])P_4)[3] = 101;
		array[0] = new STOREASSEMBLYFILEGF(0, new string((char[]?)value2), null, null, 1f, Vector3.zero, Vector3.zero);
		object value3 = (obj2 = new char[12]);
		P_4 = obj2;
		((short[])P_4)[0] = 72;
		((short[])P_4)[1] = 97;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[2] ^ 0x45);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[3] ^ 0x56);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[4] ^ 0xF9);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[5] ^ 0x94);
		((short[])P_4)[6] = 101;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[7] ^ 0x9F);
		((short[])P_4)[8] = 77;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsByValuesetAsI.getTypedValueGetId))[9] ^ 0x98);
		((short[])P_4)[10] = 107;
		((short[])P_4)[11] = 117;
		string displayName = new string((char[]?)value3);
		object value4 = (obj2 = new char[4]);
		P_4 = obj2;
		((short[])P_4)[0] = 77;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref PaGetBits.DefineEventCData))[1] ^ 0x35);
		((short[])P_4)[2] = 107;
		((short[])P_4)[3] = 117;
		string prefabName = new string((char[]?)value4);
		object value5 = (obj2 = new char[31]);
		P_4 = obj2;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[0] ^ 0xB4);
		((short[])P_4)[1] = 115;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[2] ^ 0x33);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[3] ^ 0xA3);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[4] ^ 0xAB);
		((short[])P_4)[5] = 115;
		((short[])P_4)[6] = 47;
		((short[])P_4)[7] = 83;
		((short[])P_4)[8] = 105;
		((short[])P_4)[9] = 114;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[10] ^ 0xF7);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[11] ^ 5);
		((short[])P_4)[12] = 115;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[13] ^ 0xDD);
		((short[])P_4)[14] = 50;
		((short[])P_4)[15] = 47;
		((short[])P_4)[16] = 77;
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[17] ^ 0x9A);
		((short[])P_4)[18] = 116;
		((short[])P_4)[19] = 101;
		((short[])P_4)[20] = 114;
		((short[])P_4)[21] = 105;
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[22] ^ 0x32);
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[23] ^ 0xCD);
		((short[])P_4)[24] = 115;
		((short[])P_4)[25] = 47;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[26] ^ 0x3F);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[27] ^ 0xD1);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref SqmFReverseBind.ResourceTypeIdIntLdelemU))[28] ^ 0xB6);
		((short[])P_4)[29] = 117;
		((short[])P_4)[30] = 47;
		array[1] = new STOREASSEMBLYFILEGF(1, displayName, prefabName, new string((char[]?)value5), 1.35f, Vector3.zero, Vector3.zero);
		object value6 = (obj2 = new char[4]);
		P_4 = obj2;
		((short[])P_4)[0] = 83;
		((short[])P_4)[1] = 97;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getIsNetFxLegacySecurityPolicygetPermissionSet.TuesdayCurrentUICulture))[2] ^ 0xD1);
		((short[])P_4)[3] = 97;
		string displayName2 = new string((char[]?)value6);
		object value7 = (obj2 = new char[4]);
		P_4 = obj2;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getVersionStringInsufficientMemoryException.getPercentDecimalSeparatorTimeSpanResult))[0] ^ 0x6B);
		((short[])P_4)[1] = 97;
		((short[])P_4)[2] = 121;
		((short[])P_4)[3] = 97;
		string prefabName2 = new string((char[]?)value7);
		object value8 = (obj2 = new char[31]);
		P_4 = obj2;
		((short[])P_4)[0] = 65;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[1] ^ 0x7A);
		((short[])P_4)[2] = 115;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[3] ^ 0x99);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[4] ^ 0xB3);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[5] ^ 0x4C);
		((short[])P_4)[6] = 47;
		((short[])P_4)[7] = 83;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[8] ^ 0xE2);
		((short[])P_4)[9] = 114;
		((short[])P_4)[10] = 105;
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[11] ^ 0xED);
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[12] ^ 0xEC);
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[13] ^ 0xC7);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[14] ^ 0x98);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[15] ^ 0x23);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[16] ^ 0xDA);
		((short[])P_4)[17] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[17] ^ 0x58);
		((short[])P_4)[18] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[18] ^ 0xB3);
		((short[])P_4)[19] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[19] ^ 0x14);
		((short[])P_4)[20] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[20] ^ 0xE6);
		((short[])P_4)[21] = 105;
		((short[])P_4)[22] = 97;
		((short[])P_4)[23] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[23] ^ 0xB8);
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[24] ^ 0x23);
		((short[])P_4)[25] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[25] ^ 0xC1);
		((short[])P_4)[26] = 83;
		((short[])P_4)[27] = 97;
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[28] ^ 0x15);
		((short[])P_4)[29] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[29] ^ 0xED);
		((short[])P_4)[30] = (short)(((byte*)Unsafe.AsPointer(ref getKeyContainerNameCurrent.IsStateAvailableDispose))[30] ^ 0x49);
		array[2] = new STOREASSEMBLYFILEGF(2, displayName2, prefabName2, new string((char[]?)value8), 1f, Vector3.zero, Vector3.zero);
		AssemblyDirectoryPropertyToken = array;
		LargestWindowHeightGetInvalidFileNameChars = new List<BindReferenceToAssemblygetItems>();
		TryAddCountclsid = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
		getAddMethodMbcsString = new List<Material>();
		getFrameworkNameHexBinary = new Dictionary<int, Material>();
		BaseAddressFilePathgetDynamicBase = -1;
		GetExceptionPointersIBindableIterable = int.MinValue;
		SecurityTransparentAttributeApplicationDirectoryMembershipCondition = -1;
		P_1 = 0;
	}

	private static List<getEncodedEnumTypeWaitCallback> FileLocationVisualizerTypeName(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		int num = ((P_7 is LineRenderer) ? 1 : 0) * 2 + 411;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static Texture GuaranteeSizeConvOvfI(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -5 + 341;
		P_0 = num2;
		Texture result = default;
		return result;
	}

	private unsafe static void SEPDaySuffDeclaredEvents(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[1] ^ 0xB0);
		((short[])P_3)[2] = 76;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[3] ^ 0xE8);
		((short[])P_3)[4] = 72;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[5] ^ 0xEF);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[6] ^ 0xF7);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[7] ^ 0x79);
		((short[])P_3)[8] = 83;
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[10] ^ 0xDA);
		((short[])P_3)[11] = 79;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref CommonObjectSecuritygetTargetTypeName.getInterfaceTypeTotalSeconds))[12] ^ 0x2D);
		int num = (P_6.IsKeywordEnabled(new string((char[]?)value)) ? 1 : 0) * 1 + 220;
		P_0 = num;
	}

	private static List<getEncodedEnumTypeWaitCallback> ComponentRelativePathNonUniqueAuthority(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		Renderer[] array = Il2CppArrayBase<Renderer>.op_Implicit(((Component)P_8).GetComponentsInChildren<Renderer>(true));
		P_4 = array;
		int num = ((P_4 != null) ? 1 : 0) * 1 + 406;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static string SeekgetSkipVerification(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = (((P_5 < P_3.Length) ? 1 : 0) + -1) * -1 * 1 + 399;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void RemoveOnResourceManagerGetSatelliteAssemblySucceeded(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		int frameCount = Time.frameCount;
		P_4 = frameCount;
		int num = ((BaseAddressFilePathgetDynamicBase < 0) ? 1 : 0) * 2 + 75;
		P_0 = num;
	}

	private static STOREASSEMBLYFILEGF setFileEventSource(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 27;
		P_0 = num2;
		STOREASSEMBLYFILEGF result = default;
		return result;
	}

	private unsafe static void EraInfoXmlAttribute(Material source, Material target, params string[] propertyNames)
	{
		int num = 471;
		int num2 = 471;
		num2 = 471;
		int num3 = default;
		Vector2 val = default;
		Vector2 val2 = default;
		bool flag = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		string text2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref val, ref val2, ref flag, ref array, ref num4, ref text, ref text2, source, target, propertyNames);
		}
		num2 = 471;
	}

	private static void ContinuationWrapperThreadStaticAttribute(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		CodeXmlNamespaceForClrTypeNamespaceGetUnicode(P_3);
		int num = P_3 - 1;
		P_3 = num;
		int num2 = (((P_3 < 0) ? 1 : 0) + -1) * -1 * -4 + 327;
		P_0 = num2;
	}

	private unsafe static void getOEMCodePageOnFinalRelease(string message)
	{
		int num = 551;
		int num2 = 551;
		num2 = 551;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, string, void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref obj, message);
		}
		num2 = 551;
	}

	private static Transform Converterencoding(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		P_1 = 0;
		return null;
	}

	private static void StateManagerRunningStateEncoderNLS(ref int P_0, ref int P_1, ref int P_2, ref Renderer[] P_3, ref int P_4, ref Renderer P_5, ref Material[] P_6, ref object P_7, ref int P_8, ref Material P_9, ref DefaultInterpolatedStringHandler P_10, Renderer[] P_11)
	{
		P_1 = 0;
	}

	private static void MetadataSectionHashAlgorithmInstalledWinCultures(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		P_0 = 112;
	}

	private static bool AppendStringEnumFields(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		bool flag = true;
		P_9 = flag;
		P_1 = 4;
		P_2 = 292;
		bool result = default;
		return result;
	}

	private unsafe static Material InspectableArraySameMachine(Material prefabMaterial, Renderer renderer)
	{
		int num = 196;
		int num2 = 196;
		num2 = 196;
		Material result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Material, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, prefabMaterial);
		}
		num2 = 196;
		return result;
	}

	private static bool WriteIListWrapper(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		((IDisposable)P_4/*cast due to constrained. prefix*/).Dispose();
		P_1 = 3;
		bool result = default;
		return result;
	}

	private static string getDefaultRequestSetUndefined(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string text = P_5[P_6];
		P_9 = text;
		int num = (string.IsNullOrWhiteSpace(P_9) ? 1 : 0) * 3 + 68;
		P_0 = num;
		string result = default;
		return result;
	}

	private unsafe static void CurrentStateXContentType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		string text = P_5;
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ExecuteCodeWithGuaranteedCleanupgetInstances.getLicenseFileFastResourceComparer))[0] ^ 0x7D);
		((short[])P_3)[1] = 105;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ExecuteCodeWithGuaranteedCleanupgetInstances.getLicenseFileFastResourceComparer))[2] ^ 0x4A);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ExecuteCodeWithGuaranteedCleanupgetInstances.getLicenseFileFastResourceComparer))[3] ^ 0xE0);
		((short[])P_3)[4] = 108;
		((short[])P_3)[5] = 105;
		((short[])P_3)[6] = 103;
		((short[])P_3)[7] = 104;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ExecuteCodeWithGuaranteedCleanupgetInstances.getLicenseFileFastResourceComparer))[8] ^ 0x65);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 2 + 174;
		P_0 = num;
	}

	private unsafe static bool GetOptionalCustomModifierscFileNameeFixedBuffer(GameObject instance)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref TypeHandlesetString.getSafeWaitHandleEventDispatcher);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 272;
		int num4 = 272;
		num4 = 272;
		int try0023_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		bool result = default;
		int num26 = default;
		Renderer[] array6 = default;
		Renderer[] array7 = default;
		int num27 = default;
		Renderer val = default;
		IEnumerator<Material> enumerator = default;
		bool flag = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0023_dispatch)
				{
				case 1080:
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
							num10 = *(int*)(ptr + 144 + num9 * 72 + 48 + num2);
							num11 = *(int*)(ptr + 144 + num9 * 72 + num2);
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
						int num13 = *(int*)(ptr + 144 + num12 * 72 + 56 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
								{
									int num16 = (int)array[6];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 72 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 360 + num9 * 80 + 56 + num2);
											num7 = *(int*)(ptr + 360 + num9 * 80 + num2);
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
										num12 = *(int*)(ptr + 360 + num13 * 80 + 64 + num2);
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
									int num19 = (int)array[7];
									if (num19 != 1 && num19 != 2 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[6];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 72 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 360 + num9 * 80 + 56 + num2);
											num11 = *(int*)(ptr + 360 + num9 * 80 + num2);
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
										num13 = *(int*)(ptr + 360 + num12 * 80 + 64 + num2);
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
									if (3 != num8)
									{
										goto IL_0725;
									}
									num7 = *(int*)(ptr + num6 + 48 + num2);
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
											num6 = *(int*)(ptr + num6 + 32 + num2);
											continue;
										}
									}
									goto IL_078d;
								}
								num14 = *(int*)(ptr + num14 + 56 + num2);
								continue;
							}
							goto IL_0656;
							IL_0725:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 56 + num2);
								continue;
							}
							goto IL_08ac;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[6] + 32 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + num2);
							if (3 != num22)
							{
								goto IL_0203;
							}
							num14 = *(int*)(ptr + num5 + 48 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[1]))
								{
									num5 = *(int*)(ptr + num5 + 32 + num2);
									continue;
								}
							}
							goto IL_025e;
						}
						goto IL_0419;
						IL_0419:
						array = (object[])array[0];
						ex = (Exception)array4[1];
						num23 = (int)array4[4];
						continue;
						IL_078d:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 40 + num2) + 56 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 56 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[0] = array;
								array4[1] = ex;
								array4[4] = num15;
								array4[6] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 56 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 64 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 56 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[0] = array;
								array4[1] = ex;
								array4[4] = num15;
								array4[6] = num9;
								array4[3] = num18;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 56 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 56 + num2);
						}
						break;
						IL_025e:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 40 + num2) + 56 + num2);
						num15 = (int)array4[4];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 56 + num2);
								ex2 = (Exception)array4[1];
								array = (object[])array[0];
								array5 = new object[8];
								array5[5] = 0;
								array5[0] = array;
								array5[1] = array4[1];
								array5[4] = (int)array4[4];
								array5[6] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 56 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 64 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 56 + num2);
								array = (object[])array[0];
								array5 = new object[8];
								array5[5] = 0;
								array5[0] = array;
								array5[1] = array4[1];
								array5[4] = (int)array4[4];
								array5[6] = num19;
								array5[3] = num13;
								array5[7] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 56 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 56 + num2);
						}
						break;
						IL_08ac:
						num24 = *(int*)(ptr + num6 + 8 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[0] = array;
						array4[1] = ex;
						array4[4] = num15;
						array4[6] = num6;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 8 + num2);
						break;
						IL_0656:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 64 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 56 + num2);
						}
						num18 = *(int*)(ptr + num12 + 56 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[0] = array;
						array4[1] = ex;
						array4[4] = num15;
						array4[6] = -1;
						array4[3] = -1;
						array4[7] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 56 + num2);
						break;
						IL_0203:
						if (0 != num22)
						{
							goto IL_0419;
						}
						num6 = *(int*)(ptr + num5 + 8 + num2);
						ex2 = (Exception)array4[1];
						array = (object[])array[0];
						array5 = new object[8];
						array5[5] = 0;
						array5[0] = array;
						array5[1] = array4[1];
						array5[4] = (int)array4[4];
						array5[6] = num5;
						array5[7] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 8 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					int num28;
					int num19;
					int num9;
					int num15;
					int num10;
					int num22;
					int num14;
					switch (num4)
					{
					case 0:
						num4 = 272;
						return result;
					case 3:
						num4 = 272;
						if ((int)array[5] != 1)
						{
							num10 = (int)array[3];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 40 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[6] + 40 + num2) + 56 + num2);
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
									Exception ex3 = (Exception)array[1];
									num19 = *(int*)(ptr + num10 + 56 + num2);
									ex2 = ex3;
									array = (object[])array[0];
									object[] array4 = new object[8];
									array4[5] = 0;
									array4[0] = array;
									array4[1] = ex3;
									array4[6] = num10;
									array4[7] = 1;
									array = array4;
									num3 = *(int*)(ptr + num10 + 56 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 64 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 56 + num2);
									array[6] = num9;
									array[7] = 2;
									num3 = *(int*)(ptr + num9 + 56 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 56 + num2);
							}
							continue;
						}
						num14 = (int)array[2];
						array = (object[])array[0];
						num28 = num14;
						break;
					case 4:
						num4 = 272;
						num9 = num26;
						num28 = num9;
						break;
					default:
						result = ((delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)EndOfLineGetField[num3])(ref num3, ref num4, ref num26, ex2, ref array6, ref array7, ref num27, ref val, ref enumerator, ref flag, instance);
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
						num7 = *(int*)(ptr + 144 + num6 * 72 + 48 + num2);
						num8 = *(int*)(ptr + 144 + num6 * 72 + num2);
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
					num19 = *(int*)(ptr + 144 + num15 * 72 + 56 + num2);
					int num13 = num19;
					num8 = num28;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 144 + num5 * 72 + 48 + num2);
						num22 = *(int*)(ptr + 144 + num5 * 72 + num2);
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
					num9 = *(int*)(ptr + 144 + num15 * 72 + 56 + num2);
					num19 = num9;
					num22 = num28;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 360 + num6 * 80 + 56 + num2);
						num8 = *(int*)(ptr + 360 + num6 * 80 + num2);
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
					num10 = *(int*)(ptr + 360 + num15 * 80 + 64 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[5] != 1)
						{
							int num29 = (int)array[6];
							int num30;
							if (num13 == -1)
							{
								num30 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 72 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 360 + num6 * 80 + 56 + num2);
									num14 = *(int*)(ptr + 360 + num6 * 80 + num2);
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
								num15 = *(int*)(ptr + 360 + num10 * 80 + 64 + num2);
								num30 = num15;
							}
							if (num29 == num30)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 56 + num2);
										continue;
									}
									goto IL_0b55;
								}
								num3 = num28;
								break;
							}
							if ((int)array[6] == num9)
							{
								num3 = num28;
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
								num22 = *(int*)(ptr + num22 + 56 + num2);
								continue;
							}
							goto IL_0c20;
						}
						num3 = num28;
						break;
						IL_0b55:
						num10 = *(int*)(ptr + num13 + 64 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 56 + num2);
							object[] array4 = new object[8];
							array4[5] = 1;
							array4[0] = array;
							array4[2] = num28;
							array4[6] = num10;
							array4[7] = 2;
							array = array4;
							num3 = *(int*)(ptr + num10 + 56 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 56 + num2);
						continue;
						IL_0c20:
						num14 = *(int*)(ptr + num13 + 64 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 56 + num2);
							object[] array4 = new object[8];
							array4[5] = 1;
							array4[0] = array;
							array4[2] = num28;
							array4[6] = num14;
							array4[7] = 2;
							array = array4;
							num3 = *(int*)(ptr + num14 + 56 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 56 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0023_dispatch = 1080;
					continue;
				}
				throw ex4;
			}
		}
	}

	private unsafe static void LdstrEventRegistrationTokenList(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[2];
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[0] ^ 0x2D);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[1] ^ 0x44);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[2] ^ 0x46);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[3] ^ 0xAD);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[4] ^ 0x1E);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[6] ^ 0x35);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[7] ^ 0x40);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[8] ^ 0xA7);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref TokenCapabilitiesIsDefaultAppDomain.ConcatPrimarySid))[9] ^ 0x3C);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DangerousGetHandleTypeLibFuncAttribute.IEnumUnknownContractInvariantMethodAttribute))[0] ^ 0xFB);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref DangerousGetHandleTypeLibFuncAttribute.IEnumUnknownContractInvariantMethodAttribute))[1] ^ 0x48);
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref DangerousGetHandleTypeLibFuncAttribute.IEnumUnknownContractInvariantMethodAttribute))[3] ^ 0x12);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref DangerousGetHandleTypeLibFuncAttribute.IEnumUnknownContractInvariantMethodAttribute))[4] ^ 0xAB);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = 101;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref DangerousGetHandleTypeLibFuncAttribute.IEnumUnknownContractInvariantMethodAttribute))[8] ^ 0xBA);
		((short[])P_3)[9] = 116;
		array[1] = new string((char[]?)value2);
		bool flag = ParallelForReplicatingTaskProtectedResources(P_6, 0f, array) > 0.5f;
		P_4 = flag;
		int num = ((P_7.a < 0.999f) ? 1 : 0) * 5 + 223;
		P_0 = num;
	}

	private static List<Material> PositiveInfinitySymbolgetMajorRevision(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		int num = ((P_13 < P_10.Length) ? 1 : 0) * -2 + 134;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static void getDayNamesTypeIdentifierAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 68;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getExistsGetValue.DeleteDirectoryOwner))[3] ^ 0x3B);
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 193;
		P_0 = num;
	}

	private static void DidNotExistRevertPermitOnly(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		HashSet<int> hashSet = new HashSet<int>();
		P_4 = hashSet;
		List<Material>.Enumerator enumerator = P_8.GetEnumerator();
		P_5 = enumerator;
		P_0 = 515;
	}

	private static bool BackgroundYellowModuleHandle(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		List<BindReferenceToAssemblygetItems>.Enumerator enumerator = LargestWindowHeightGetInvalidFileNameChars.GetEnumerator();
		P_4 = enumerator;
		P_0 = 489;
		bool result = default;
		return result;
	}

	private static float OnePARAMFLAGFOPT(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, float P_7, string[] P_8)
	{
		P_1 = 0;
		return P_7;
	}

	private static void StreamTokenReaderCompatibilitySwitch(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = (P_5 ? 1 : 0) * 1 + 481;
		P_0 = num;
	}

	private static void processorCountMvidValueSize(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		P_1 = 0;
	}

	private static string AsDispatchroot(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string result = P_9;
		P_1 = 0;
		return result;
	}

	private static void ITypeCompgetAttributeType(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		LargestWindowHeightGetInvalidFileNameChars.Clear();
		P_1 = 0;
	}

	private static string GetAllFuncCustDataNumberListCodes(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = P_5 + 1;
		P_5 = num;
		int num2 = (((P_5 < P_3.Length) ? 1 : 0) + -1) * -1 * 1 + 399;
		P_0 = num2;
		string result = default;
		return result;
	}

	private unsafe static void EuropeanNumberStackCrawlMarkHandle(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[0] ^ 0x4F);
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = 87;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[3] ^ 8);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[5] ^ 0x52);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref MaximumAgeUnitCreateComInstanceFrom.getCryptoKeyRightsWaitOrTimerCallback))[6] ^ 0x71);
		int num = ((!P_7.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 180;
		P_0 = num;
	}

	private unsafe static void OnValueChangedgetBodyName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		Instance logger = Melon<Mod>.Logger;
		P_12 = new DefaultInterpolatedStringHandler(61, 2);
		object obj;
		object value = (obj = new char[47]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[0] ^ 0xB5);
		((short[])P_9)[1] = 67;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[2] ^ 0xB1);
		((short[])P_9)[3] = 115;
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[4] ^ 0xC3);
		((short[])P_9)[5] = 111;
		((short[])P_9)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[6] ^ 0x4A);
		((short[])P_9)[7] = 65;
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[8] ^ 0x3C);
		((short[])P_9)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[9] ^ 0x54);
		((short[])P_9)[10] = 111;
		((short[])P_9)[11] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[11] ^ 0xB8);
		((short[])P_9)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[12] ^ 0xF4);
		((short[])P_9)[13] = 111;
		((short[])P_9)[14] = 100;
		((short[])P_9)[15] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[15] ^ 0x58);
		((short[])P_9)[16] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[16] ^ 0x68);
		((short[])P_9)[17] = 93;
		((short[])P_9)[18] = 32;
		((short[])P_9)[19] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[19] ^ 0x82);
		((short[])P_9)[20] = 97;
		((short[])P_9)[21] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[21] ^ 0x49);
		((short[])P_9)[22] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[22] ^ 0x21);
		((short[])P_9)[23] = 114;
		((short[])P_9)[24] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[24] ^ 0xA1);
		((short[])P_9)[25] = 97;
		((short[])P_9)[26] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[26] ^ 0x57);
		((short[])P_9)[27] = 32;
		((short[])P_9)[28] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[28] ^ 0xC0);
		((short[])P_9)[29] = 105;
		((short[])P_9)[30] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[30] ^ 0x3A);
		((short[])P_9)[31] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[31] ^ 0x9E);
		((short[])P_9)[32] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[32] ^ 0x1A);
		((short[])P_9)[33] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[33] ^ 0xDF);
		((short[])P_9)[34] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[34] ^ 0xD3);
		((short[])P_9)[35] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[35] ^ 0);
		((short[])P_9)[36] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[36] ^ 7);
		((short[])P_9)[37] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[37] ^ 0x43);
		((short[])P_9)[38] = 105;
		((short[])P_9)[39] = 108;
		((short[])P_9)[40] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[40] ^ 0xB7);
		((short[])P_9)[41] = 32;
		((short[])P_9)[42] = 102;
		((short[])P_9)[43] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[43] ^ 0x15);
		((short[])P_9)[44] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[44] ^ 0x52);
		((short[])P_9)[45] = (short)(((byte*)Unsafe.AsPointer(ref GetAssemblyEnumeratorTransliteratedEnglish.LdcISEventSourceActivity))[45] ^ 0xD1);
		((short[])P_9)[46] = 39;
		P_12.AppendLiteral(new string((char[]?)value));
		P_12.AppendFormatted(P_14.DisplayName);
		object value2 = (obj = new char[3]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref HopToThreadPoolAwaitableOpCodeType.NullableComparerOpenStandardOutput))[0] ^ 0xBB);
		((short[])P_9)[1] = 58;
		((short[])P_9)[2] = (short)(((byte*)Unsafe.AsPointer(ref HopToThreadPoolAwaitableOpCodeType.NullableComparerOpenStandardOutput))[2] ^ 0xD4);
		P_12.AppendLiteral(new string((char[]?)value2));
		P_12.AppendFormatted(getAddMethodMbcsString.Count);
		object value3 = (obj = new char[11]);
		P_9 = obj;
		((short[])P_9)[0] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[0] ^ 0x8E);
		((short[])P_9)[1] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[1] ^ 0x93);
		((short[])P_9)[2] = 97;
		((short[])P_9)[3] = 116;
		((short[])P_9)[4] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[4] ^ 0x33);
		((short[])P_9)[5] = 114;
		((short[])P_9)[6] = 105;
		((short[])P_9)[7] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[7] ^ 0xA1);
		((short[])P_9)[8] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[8] ^ 0x9B);
		((short[])P_9)[9] = (short)(((byte*)Unsafe.AsPointer(ref PermissionTokenTypegetAreAuditRulesProtected.getYearMonthPatternIStoreBindingResultBoundVersion))[9] ^ 0xD);
		((short[])P_9)[10] = 46;
		P_12.AppendLiteral(new string((char[]?)value3));
		logger.Msg(P_12.ToStringAndClear());
		P_1 = 0;
	}

	private static bool BuiltinIncomingForestTrustBuildersSidgetCdfIdentity(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((P_7.sharedMaterials == null) ? 1 : 0) * 9 + 280;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static List<Material> RSALaunchMail(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		int num = ((P_7 < P_6.Length) ? 1 : 0) * -12 + 137;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static void AppDomainHandlegetShouldExitCurrentIteration(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref PortMaximumAge.JapaneseLunisolarCalendarRootScope))[1] ^ 0x8C);
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref PortMaximumAge.JapaneseLunisolarCalendarRootScope))[5] ^ 0xD3);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref PortMaximumAge.JapaneseLunisolarCalendarRootScope))[6] ^ 0x27);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref PortMaximumAge.JapaneseLunisolarCalendarRootScope))[7] ^ 0xE0);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref PortMaximumAge.JapaneseLunisolarCalendarRootScope))[8] ^ 4);
		P_7.SetFloat(new string((char[]?)value), 10f);
		object value2 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 82;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[2] ^ 0xEE);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[3] ^ 0xE6);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[4] ^ 0x4A);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[7] ^ 0xE4);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[8] ^ 0x6B);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[9] ^ 0xF1);
		string text = new string((char[]?)value2);
		object value3 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 84;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[1] ^ 0xE7);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 110;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[4] ^ 0xD3);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[5] ^ 0xEB);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[7] ^ 0x8E);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[8] ^ 0x60);
		((short[])P_3)[9] = 110;
		((short[])P_3)[10] = 116;
		P_7.SetOverrideTag(text, new string((char[]?)value3));
		object value4 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[0] ^ 0xBC);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 85;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[3] ^ 0xA9);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[4] ^ 0x4D);
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[6] ^ 0xE8);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[7] ^ 0x74);
		((short[])P_3)[8] = 95;
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[12] ^ 0xB7);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[13] ^ 0xE5);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[14] ^ 6);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[15] ^ 0x2C);
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[18] ^ 0xCF);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[19] ^ 0xF7);
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[21] ^ 0x63);
		((short[])P_3)[22] = 69;
		((short[])P_3)[23] = 78;
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[24] ^ 0xA3);
		P_7.EnableKeyword(new string((char[]?)value4));
		P_7.renderQueue = 3000;
		P_0 = 195;
	}

	private static List<Material> GetGenericMethodDefinitionSEPTime(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		int num = ((P_10.Length != 0) ? 1 : 0) * 1 + 130;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private static Transform RecycleGetCreationTimeUtc(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		Transform[] array = P_3;
		P_4 = array;
		int num = 0;
		P_5 = num;
		P_0 = 543;
		Transform result = default;
		return result;
	}

	private unsafe static void ErrorCallbackGetTypeInfoOfGuid(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 111;
		((short[])P_3)[5] = 102;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref AddDeclarativeSecurityGetLogicalDrives.CheckAccessOnOverrideGetSourceStartEnd))[6] ^ 0x84);
		int num = ((!P_8.HasProperty(new string((char[]?)value))) ? 1 : 0) * 1 + 233;
		P_0 = num;
	}

	private static void BinaryConverterNative(ref int P_0, ref int P_1, ref int P_2, ref int P_3)
	{
		int num = (((P_3 < 0) ? 1 : 0) + -1) * -1 * -2 + 501;
		P_0 = num;
	}

	private static bool SynchronousAsyncResultfAnonymousType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		P_0 = 493;
		bool result = default;
		return result;
	}

	private static void AlreadyInstalledEnforceJapaneseEraYearRanges(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		int num = ((P_7 < LargestWindowHeightGetInvalidFileNameChars.Count) ? 1 : 0) * 1 + 504;
		P_0 = num;
	}

	private static void CrossProcessLineNo(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref HashSet<int> P_4, ref List<Material>.Enumerator P_5, ref Material P_6, ref int P_7, List<Material> P_8)
	{
		P_0 = 519;
	}

	private static Material EnumAppPathInlineBrTarget(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		int num = ((!GACStrongNameKeyGenEx(P_7)) ? 1 : 0) * 1 + 154;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static Texture POLICYLOOKUPNAMESDateTimeTypeInfo(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -5 + 341;
		P_0 = num;
		Texture result = default;
		return result;
	}

	private static void VolumeDownGetUnderlyingType(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		P_1 = 0;
	}

	private static void opEqualityClaimsIdentity(ref int P_0, ref int P_1, ref int P_2, ref Bounds P_3, ref Vector3 P_4, SkinnedMeshRenderer P_5)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = P_5.sharedMesh.bounds;
		P_3 = bounds;
		Vector3 size = P_3.size;
		P_4 = size;
		int num = (((!(P_4.sqrMagnitude >= 0.001f)) ? 1 : 0) + -1) * -1 * 1 + 297;
		P_0 = num;
	}

	private unsafe static void ExportParametersTYPELIBATTR(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		P_6 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_7 = new DefaultInterpolatedStringHandler(39, 1);
		object obj;
		object value = (obj = new char[39]);
		P_8 = obj;
		((short[])P_8)[0] = 91;
		((short[])P_8)[1] = 67;
		((short[])P_8)[2] = 117;
		((short[])P_8)[3] = 115;
		((short[])P_8)[4] = 116;
		((short[])P_8)[5] = 111;
		((short[])P_8)[6] = 109;
		((short[])P_8)[7] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[7] ^ 0xD4);
		((short[])P_8)[8] = 99;
		((short[])P_8)[9] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[9] ^ 0x46);
		((short[])P_8)[10] = 111;
		((short[])P_8)[11] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[11] ^ 0x99);
		((short[])P_8)[12] = 77;
		((short[])P_8)[13] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[13] ^ 0x72);
		((short[])P_8)[14] = 100;
		((short[])P_8)[15] = 101;
		((short[])P_8)[16] = 108;
		((short[])P_8)[17] = 93;
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[18] ^ 0xB2);
		((short[])P_8)[19] = 80;
		((short[])P_8)[20] = 111;
		((short[])P_8)[21] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[21] ^ 0xDC);
		((short[])P_8)[22] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[22] ^ 0xAA);
		((short[])P_8)[23] = 32;
		((short[])P_8)[24] = 117;
		((short[])P_8)[25] = 112;
		((short[])P_8)[26] = 100;
		((short[])P_8)[27] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[27] ^ 2);
		((short[])P_8)[28] = 116;
		((short[])P_8)[29] = 101;
		((short[])P_8)[30] = 32;
		((short[])P_8)[31] = 102;
		((short[])P_8)[32] = 97;
		((short[])P_8)[33] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[33] ^ 0x5A);
		((short[])P_8)[34] = 108;
		((short[])P_8)[35] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[35] ^ 0xE7);
		((short[])P_8)[36] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[36] ^ 0x71);
		((short[])P_8)[37] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[37] ^ 0xBE);
		((short[])P_8)[38] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetGetFieldDefProps.ScopeCompilerMarshalOverride))[38] ^ 0x3B);
		P_7.AppendLiteral(new string((char[]?)value));
		P_7.AppendFormatted(P_6);
		logger.Error(P_7.ToStringAndClear());
		CodeXmlNamespaceForClrTypeNamespaceGetUnicode(P_4);
		P_1 = 5;
		P_2 = 319;
	}

	private static void ShouldExitCurrentIterationUnsafeQueueNativeOverlapped(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = ((P_7 < P_6.Length) ? 1 : 0) * -4 + 487;
		P_0 = num;
	}

	private unsafe static void opImplicitIsFamilyOrAssembly(ref int P_0, ref int P_1, ref int P_2, ref Scene P_3, ref DefaultInterpolatedStringHandler P_4, ref object P_5)
	{
		IndexerGetDelegateCombine();
		GetExceptionPointersIBindableIterable = P_3.handle;
		BaseAddressFilePathgetDynamicBase = -1;
		Instance logger = Melon<Mod>.Logger;
		P_4 = new DefaultInterpolatedStringHandler(46, 2);
		object obj;
		object value = (obj = new char[35]);
		P_5 = obj;
		((short[])P_5)[0] = 91;
		((short[])P_5)[1] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[1] ^ 0xFD);
		((short[])P_5)[2] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[2] ^ 0x2A);
		((short[])P_5)[3] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[3] ^ 0xA9);
		((short[])P_5)[4] = 116;
		((short[])P_5)[5] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[5] ^ 0x46);
		((short[])P_5)[6] = 109;
		((short[])P_5)[7] = 65;
		((short[])P_5)[8] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[8] ^ 0xBC);
		((short[])P_5)[9] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[9] ^ 0x89);
		((short[])P_5)[10] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[10] ^ 0xAC);
		((short[])P_5)[11] = 114;
		((short[])P_5)[12] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[12] ^ 0xD8);
		((short[])P_5)[13] = 111;
		((short[])P_5)[14] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[14] ^ 0x37);
		((short[])P_5)[15] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[15] ^ 0xD8);
		((short[])P_5)[16] = 108;
		((short[])P_5)[17] = 93;
		((short[])P_5)[18] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[18] ^ 0x86);
		((short[])P_5)[19] = 83;
		((short[])P_5)[20] = 99;
		((short[])P_5)[21] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[21] ^ 0x77);
		((short[])P_5)[22] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[22] ^ 0xF5);
		((short[])P_5)[23] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[23] ^ 0x84);
		((short[])P_5)[24] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[24] ^ 0xDB);
		((short[])P_5)[25] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[25] ^ 0x98);
		((short[])P_5)[26] = 104;
		((short[])P_5)[27] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[27] ^ 0x94);
		((short[])P_5)[28] = 110;
		((short[])P_5)[29] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[29] ^ 0x69);
		((short[])P_5)[30] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[30] ^ 0x71);
		((short[])P_5)[31] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[31] ^ 0x6F);
		((short[])P_5)[32] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[32] ^ 0xE0);
		((short[])P_5)[33] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[33] ^ 8);
		((short[])P_5)[34] = (short)(((byte*)Unsafe.AsPointer(ref getProxyTypeNameGetSortKey.SetValueDirectReleaseReaderLock))[34] ^ 0xC6);
		P_4.AppendLiteral(new string((char[]?)value));
		P_4.AppendFormatted(P_3.name);
		object value2 = (obj = new char[10]);
		P_5 = obj;
		((short[])P_5)[0] = (short)(((byte*)Unsafe.AsPointer(ref OnlyReferenceRegisteredGCHandleType.ServerFaultGetActivationContextData))[0] ^ 0x76);
		((short[])P_5)[1] = 44;
		((short[])P_5)[2] = 32;
		((short[])P_5)[3] = (short)(((byte*)Unsafe.AsPointer(ref OnlyReferenceRegisteredGCHandleType.ServerFaultGetActivationContextData))[3] ^ 0xF0);
		((short[])P_5)[4] = 97;
		((short[])P_5)[5] = 110;
		((short[])P_5)[6] = 100;
		((short[])P_5)[7] = (short)(((byte*)Unsafe.AsPointer(ref OnlyReferenceRegisteredGCHandleType.ServerFaultGetActivationContextData))[7] ^ 0xE5);
		((short[])P_5)[8] = 101;
		((short[])P_5)[9] = (short)(((byte*)Unsafe.AsPointer(ref OnlyReferenceRegisteredGCHandleType.ServerFaultGetActivationContextData))[9] ^ 0xEF);
		P_4.AppendLiteral(new string((char[]?)value2));
		P_4.AppendFormatted(P_3.handle);
		object value3 = (obj = new char[1]);
		P_5 = obj;
		((short[])P_5)[0] = 46;
		P_4.AppendLiteral(new string((char[]?)value3));
		logger.Msg(P_4.ToStringAndClear());
		P_1 = 0;
	}

	private static string RevisionNumbergetXmlSegment(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		string result = P_4.ToString();
		P_1 = 0;
		return result;
	}

	private unsafe static string DictionaryBaseTM(string value)
	{
		int num = 391;
		int num2 = 391;
		num2 = 391;
		string result = default;
		int num3 = default;
		string text = default;
		StringBuilder stringBuilder = default;
		int num4 = default;
		int num5 = default;
		string text2 = default;
		object obj = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref text, ref stringBuilder, ref num4, ref num5, ref text2, ref obj, value);
		}
		num2 = 391;
		return result;
	}

	private static Shader RemoveTypeUnwrap(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		P_1 = 0;
		return null;
	}

	private static STOREASSEMBLYFILEGF MakeDataTypePrinter(ref int P_0, ref int P_1, ref int P_2, ref STOREASSEMBLYFILEGF[] P_3, ref int P_4, ref STOREASSEMBLYFILEGF P_5, int P_6)
	{
		int num = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 27;
		P_0 = num;
		STOREASSEMBLYFILEGF result = default;
		return result;
	}

	private unsafe static Material IsolatedStoragePermissionAttributeIetfLanguageTag(ref int P_0, ref int P_1, ref int P_2, ref Material P_3, ref object P_4, ref Texture P_5, ref Texture P_6, Material P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Expected Obj, but got Unknown
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ed: Expected Obj, but got Unknown
		Material val = P_3;
		string[] array = new string[6];
		object obj;
		object value = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref InverseQSEPPm.AssemblyKeyNameAttributesetZone))[0] ^ 0xB9);
		((short[])P_4)[1] = 66;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref InverseQSEPPm.AssemblyKeyNameAttributesetZone))[2] ^ 0x13);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref InverseQSEPPm.AssemblyKeyNameAttributesetZone))[3] ^ 0xB3);
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 77;
		((short[])P_4)[6] = 97;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref InverseQSEPPm.AssemblyKeyNameAttributesetZone))[7] ^ 0x8F);
		array[0] = new string((char[]?)value);
		object value2 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref UIntArrayInterface.KerbLogonSubmitTypeStelemI))[0] ^ 0x1C);
		((short[])P_4)[1] = 77;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref UIntArrayInterface.KerbLogonSubmitTypeStelemI))[2] ^ 0xD5);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref UIntArrayInterface.KerbLogonSubmitTypeStelemI))[3] ^ 0x36);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref UIntArrayInterface.KerbLogonSubmitTypeStelemI))[4] ^ 0xC2);
		((short[])P_4)[5] = 84;
		((short[])P_4)[6] = 101;
		((short[])P_4)[7] = 120;
		array[1] = new string((char[]?)value2);
		object value3 = (obj = new char[17]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[0] ^ 4);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[1] ^ 0x7B);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[2] ^ 0x57);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[3] ^ 0x68);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[4] ^ 0x29);
		((short[])P_4)[5] = 67;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[6] ^ 0x5A);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[7] ^ 0x78);
		((short[])P_4)[8] = 111;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[9] ^ 0x7A);
		((short[])P_4)[10] = 84;
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[11] ^ 0x15);
		((short[])P_4)[12] = 120;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[13] ^ 0x5F);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[14] ^ 1);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref AccessRuleHeaderHandler.ICustomPropertyProviderImplIHashElementEntry))[15] ^ 0x6D);
		((short[])P_4)[16] = 101;
		array[2] = new string((char[]?)value3);
		object value4 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = 95;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[1] ^ 0x50);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[2] ^ 0x33);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[3] ^ 0x5B);
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[5] ^ 0x28);
		((short[])P_4)[6] = 111;
		((short[])P_4)[7] = 108;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[8] ^ 0xAA);
		((short[])P_4)[9] = 114;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref getCategoryMembershipSectionLdflda.ProductFormatGenericParam))[10] ^ 5);
		((short[])P_4)[11] = 97;
		((short[])P_4)[12] = 112;
		array[3] = new string((char[]?)value4);
		object value5 = (obj = new char[12]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref VolatileReadValidKeySize.CompilationRelaxationsAttributeWriteThrough))[0] ^ 0xB1);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref VolatileReadValidKeySize.CompilationRelaxationsAttributeWriteThrough))[1] ^ 0xC1);
		((short[])P_4)[2] = 97;
		((short[])P_4)[3] = 105;
		((short[])P_4)[4] = 110;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref VolatileReadValidKeySize.CompilationRelaxationsAttributeWriteThrough))[5] ^ 0x94);
		((short[])P_4)[6] = 101;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref VolatileReadValidKeySize.CompilationRelaxationsAttributeWriteThrough))[7] ^ 0xC7);
		((short[])P_4)[8] = 116;
		((short[])P_4)[9] = 117;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref VolatileReadValidKeySize.CompilationRelaxationsAttributeWriteThrough))[10] ^ 0xA7);
		((short[])P_4)[11] = 101;
		array[4] = new string((char[]?)value5);
		object value6 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref XdrStringMachineKeyset.ArgumentInvalidOffLenIsNestedFamANDAssem))[0] ^ 0xFD);
		((short[])P_4)[1] = 84;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref XdrStringMachineKeyset.ArgumentInvalidOffLenIsNestedFamANDAssem))[2] ^ 0xD1);
		((short[])P_4)[3] = 120;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref XdrStringMachineKeyset.ArgumentInvalidOffLenIsNestedFamANDAssem))[4] ^ 0x43);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref XdrStringMachineKeyset.ArgumentInvalidOffLenIsNestedFamANDAssem))[5] ^ 0x8A);
		((short[])P_4)[6] = 114;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref XdrStringMachineKeyset.ArgumentInvalidOffLenIsNestedFamANDAssem))[7] ^ 0x45);
		array[5] = new string((char[]?)value6);
		Texture val2 = InformationalWorkItem(val, array);
		P_5 = val2;
		string[] array2 = new string[6];
		object value7 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = 95;
		((short[])P_4)[1] = 66;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref GREGORIANUSThreadingModel.LunisolarCalendarAsyncTaskCache))[2] ^ 0xF4);
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref GREGORIANUSThreadingModel.LunisolarCalendarAsyncTaskCache))[4] ^ 0x27);
		((short[])P_4)[5] = 77;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref GREGORIANUSThreadingModel.LunisolarCalendarAsyncTaskCache))[6] ^ 0x3D);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref GREGORIANUSThreadingModel.LunisolarCalendarAsyncTaskCache))[7] ^ 0x32);
		array2[0] = new string((char[]?)value7);
		object value8 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = 95;
		((short[])P_4)[1] = 77;
		((short[])P_4)[2] = 97;
		((short[])P_4)[3] = 105;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref DisconnectedObjectgetCanTransformMultipleBlocks.CommonProgramFilesXManagedToNativeComInteropStubAttribute))[4] ^ 0xBE);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref DisconnectedObjectgetCanTransformMultipleBlocks.CommonProgramFilesXManagedToNativeComInteropStubAttribute))[5] ^ 0x17);
		((short[])P_4)[6] = 101;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref DisconnectedObjectgetCanTransformMultipleBlocks.CommonProgramFilesXManagedToNativeComInteropStubAttribute))[7] ^ 0x6A);
		array2[1] = new string((char[]?)value8);
		object value9 = (obj = new char[17]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[0] ^ 0x5F);
		((short[])P_4)[1] = 66;
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[2] ^ 0xBA);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[3] ^ 0x4F);
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 67;
		((short[])P_4)[6] = 111;
		((short[])P_4)[7] = 108;
		((short[])P_4)[8] = 111;
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[9] ^ 0x9E);
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[10] ^ 0xDB);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[11] ^ 0x4B);
		((short[])P_4)[12] = 120;
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[13] ^ 0x3F);
		((short[])P_4)[14] = 117;
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref SerializationEntryBeep.getLocalVariablesY))[15] ^ 0x54);
		((short[])P_4)[16] = 101;
		array2[2] = new string((char[]?)value9);
		object value10 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref COREFILENOTFOUNDAddHostEvidence.getExternalThreadinggetCultureInfo))[0] ^ 0x47);
		((short[])P_4)[1] = 66;
		((short[])P_4)[2] = 97;
		((short[])P_4)[3] = 115;
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 67;
		((short[])P_4)[6] = 111;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref COREFILENOTFOUNDAddHostEvidence.getExternalThreadinggetCultureInfo))[7] ^ 0xC5);
		((short[])P_4)[8] = 111;
		((short[])P_4)[9] = 114;
		((short[])P_4)[10] = 77;
		((short[])P_4)[11] = 97;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref COREFILENOTFOUNDAddHostEvidence.getExternalThreadinggetCultureInfo))[12] ^ 1);
		array2[3] = new string((char[]?)value10);
		object value11 = (obj = new char[12]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReportGuidArrayTypeInfo.EnumInstallationReferencesMakeString))[0] ^ 0xBB);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReportGuidArrayTypeInfo.EnumInstallationReferencesMakeString))[1] ^ 0x64);
		((short[])P_4)[2] = 97;
		((short[])P_4)[3] = 105;
		((short[])P_4)[4] = 110;
		((short[])P_4)[5] = 84;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref ReportGuidArrayTypeInfo.EnumInstallationReferencesMakeString))[6] ^ 0xE4);
		((short[])P_4)[7] = 120;
		((short[])P_4)[8] = 116;
		((short[])P_4)[9] = 117;
		((short[])P_4)[10] = 114;
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref ReportGuidArrayTypeInfo.EnumInstallationReferencesMakeString))[11] ^ 0xB8);
		array2[4] = new string((char[]?)value11);
		object value12 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[0] ^ 0x39);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[1] ^ 0x44);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[2] ^ 0x47);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[3] ^ 0x72);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[4] ^ 0x69);
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[5] ^ 0xE4);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getSchedulerPairgetXmlNsForClrType.GetDomainAssemblyReferenceDependentAssemblyHashElements))[6] ^ 0x22);
		((short[])P_4)[7] = 101;
		array2[5] = new string((char[]?)value12);
		Texture val3 = InformationalWorkItem(P_7, array2);
		P_6 = val3;
		int num = ((!((Object)(object)P_5 == (Object)null)) ? 1 : 0) * 2 + 141;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static bool StartDTDSubsetgetMemberType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		Renderer[] array = P_4;
		P_5 = array;
		int num = 0;
		P_6 = num;
		P_0 = 290;
		bool result = default;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> getTransformNamesSilverlight(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		List<getEncodedEnumTypeWaitCallback> result = P_3;
		P_1 = 0;
		return result;
	}

	private unsafe static string DecryptValueRegistryPermissionAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		string text = P_7.Replace('\\', '/').ToLowerInvariant();
		P_8 = text;
		string text2 = P_8;
		object obj;
		object value = (obj = new char[1]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getHasShutdownStartedVisualizerTypeName.VTVECTORNumberFormatInfo))[0] ^ 0xBF);
		int num = (text2.EndsWith(new string((char[]?)value) + P_4) ? 1 : 0) * 1 + 62;
		P_0 = num;
		string result = default;
		return result;
	}

	private static bool UnknowngetTrackResurrection(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		bool result = P_6;
		P_1 = 0;
		return result;
	}

	private static string TimeOfDaygetCalendarType(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref StringBuilder P_4, ref string P_5, ref int P_6, ref char P_7, string P_8)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -4 + 390;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void setSaltIncreaseQuota(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Length) ? 1 : 0) * -4 + 470;
		P_0 = num2;
	}

	private static void SpacingCombiningMarkExecuteWorkItem(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, float P_8)
	{
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_6.HasProperty(P_5)) ? 1 : 0) * 1 + 467;
		P_0 = num;
	}

	private static List<Material> IMPLTYPEFLAGSRemotingProfilerEvent(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		List<Material> result = P_3;
		P_1 = 0;
		return result;
	}

	private static List<Material> FunctionPtrNext(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		Renderer[] array = P_5;
		P_6 = array;
		int num = 0;
		P_7 = num;
		P_0 = 136;
		List<Material> result = default;
		return result;
	}

	private static Material LinuxsetHex(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_8 != (Object)null)) ? 1 : 0) * 1 + 209;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void MessageSurrogateElementType(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		P_1 = 0;
	}

	private unsafe static void GetClassLayoutConvertTypeLibToAssembly(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref StoreTransactionOperationVTBLOB.NotVisibleByDefaultValueClassMarshaler))[1] ^ 0x10);
		((short[])P_3)[2] = 114;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref StoreTransactionOperationVTBLOB.NotVisibleByDefaultValueClassMarshaler))[3] ^ 6);
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref StoreTransactionOperationVTBLOB.NotVisibleByDefaultValueClassMarshaler))[6] ^ 6);
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		P_7.SetFloat(new string((char[]?)value), 1f);
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 68;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getExistsGetValue.DeleteDirectoryOwner))[3] ^ 0x3B);
		((short[])P_3)[4] = 66;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 100;
		int num = ((!P_7.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 193;
		P_0 = num;
	}

	private static void setDisallowApplicationBaseProbingPacket(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		string text = P_6[P_7];
		P_8 = text;
		int num = ((!P_10.HasProperty(P_8)) ? 1 : 0) * 1 + 477;
		P_0 = num;
	}

	private unsafe static Material setStackTraceMessageEnum(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref Material P_5, ref Texture P_6, ref Texture P_7, ref Texture P_8, ref Texture P_9, ref Texture P_10, ref float P_11, Material P_12, Shader P_13, Renderer P_14, ref int P_15)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Expected Obj, but got Unknown
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Expected Obj, but got Unknown
		Material val = P_5;
		Texture val2 = P_10;
		string[] array = new string[1];
		object obj;
		object value = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 69;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[2] ^ 0x40);
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[4] ^ 0x6E);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = 105;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[7] ^ 0x7A);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[8] ^ 0x2C);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[9] ^ 0xCF);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref WorldSidSubject.ConvertTimeToUtcBgeUnS))[10] ^ 0xA9);
		((short[])P_3)[11] = 112;
		array[0] = new string((char[]?)value);
		IsSuffixopAddition(val, val2, array);
		Material val3 = P_5;
		Color white = Color.white;
		string[] array2 = new string[2];
		object value2 = (obj = new char[14]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[0] ^ 0xA4);
		((short[])P_3)[1] = 69;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[2] ^ 0x2C);
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[5] ^ 0x7C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[6] ^ 0x8C);
		((short[])P_3)[7] = 111;
		((short[])P_3)[8] = 110;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[9] ^ 0x7B);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref DataCryptoKeySecurity.MathTraceLoggingTypeInfo))[10] ^ 0x9F);
		((short[])P_3)[11] = 108;
		((short[])P_3)[12] = 111;
		((short[])P_3)[13] = 114;
		array2[0] = new string((char[]?)value2);
		object value3 = (obj = new char[15]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[0] ^ 0x29);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[1] ^ 0xD2);
		((short[])P_3)[2] = 109;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[3] ^ 0x36);
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[6] ^ 0x23);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[7] ^ 0x92);
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 70;
		((short[])P_3)[10] = 97;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[11] ^ 0xF9);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref ToUIntCAPTCASearcher.HasNeutralResourcesCspAlgorithmType))[12] ^ 0x64);
		((short[])P_3)[13] = 111;
		((short[])P_3)[14] = 114;
		array2[1] = new string((char[]?)value3);
		Color color = SynchronizedServerContextSinkDuplicateEvidenceAction(P_12, white, array2);
		string[] array3 = new string[1];
		object value4 = (obj = new char[14]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[0] ^ 0x97);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[1] ^ 0xC1);
		((short[])P_3)[2] = 109;
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[5] ^ 0x61);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[6] ^ 0x6C);
		((short[])P_3)[7] = 111;
		((short[])P_3)[8] = 110;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[9] ^ 0xC);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[10] ^ 7);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref CMSASSEMBLYREFERENCEFLAGPROCESSORARCHITECTUREWILDCARDEDSystemAlarmObject.DictionaryEnumeratorGetNextSelector))[11] ^ 0x84);
		((short[])P_3)[12] = 111;
		((short[])P_3)[13] = 114;
		array3[0] = new string((char[]?)value4);
		LazyCancellationSEPLocalTimeMark(val3, color, array3);
		Material val4 = P_5;
		object value5 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 69;
		((short[])P_3)[2] = 77;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SubGetNamespaces.getPropertyTokenIBindableVectorView))[3] ^ 0xB9);
		((short[])P_3)[4] = 83;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref SubGetNamespaces.getPropertyTokenIBindableVectorView))[5] ^ 0x6B);
		((short[])P_3)[6] = 73;
		((short[])P_3)[7] = 79;
		((short[])P_3)[8] = 78;
		val4.EnableKeyword(new string((char[]?)value5));
		Material val5 = P_5;
		string[] array4 = new string[2];
		object value6 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[1] ^ 0xA0);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[2] ^ 0xF5);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[6] ^ 0x8D);
		((short[])P_3)[7] = 105;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref OaepEvidenceCollection.DefinePInvokeMethodLocalloc))[8] ^ 0x75);
		array4[0] = new string((char[]?)value6);
		object value7 = (obj = new char[15]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[1] ^ 0xD5);
		((short[])P_3)[2] = 101;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[4] ^ 0xF1);
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[6] ^ 0xC);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[7] ^ 0x6E);
		((short[])P_3)[8] = 99;
		((short[])P_3)[9] = 70;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[10] ^ 0xFB);
		((short[])P_3)[11] = 99;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[12] ^ 0xD1);
		((short[])P_3)[13] = 111;
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref GetEnumeratorDelegateReadDouble.SolarCalendarSourceInterface))[14] ^ 0x50);
		array4[1] = new string((char[]?)value7);
		float value8 = Mathf.Clamp01(ParallelForReplicatingTaskProtectedResources(P_12, 0f, array4));
		string[] array5 = new string[1];
		object value9 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[0] ^ 0x2F);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[1] ^ 0x46);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[2] ^ 0xCF);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 108;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[6] ^ 0x63);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[7] ^ 0xD5);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref MCMkeysFaultPowerUser.CryptoAPITransformModeGuid))[8] ^ 0x78);
		array5[0] = new string((char[]?)value9);
		getPropertiesGCHandleType(val5, value8, array5);
		string[] array6 = new string[2];
		object value10 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 109;
		((short[])P_3)[3] = 111;
		((short[])P_3)[4] = 111;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 104;
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = 101;
		((short[])P_3)[9] = 115;
		((short[])P_3)[10] = 115;
		array6[0] = new string((char[]?)value10);
		object value11 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[1] ^ 0x2A);
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[3] ^ 0x2E);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[4] ^ 0x1B);
		((short[])P_3)[5] = 115;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[6] ^ 0xFB);
		((short[])P_3)[7] = 110;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[8] ^ 0xAB);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[9] ^ 0x8D);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref ChannelEntryStringBuilder.LimitExceededDelayPromise))[10] ^ 0x14);
		array6[1] = new string((char[]?)value11);
		float num = ParallelForReplicatingTaskProtectedResources(P_12, 0.35f, array6);
		P_11 = num;
		int num2 = ((!((Object)(object)P_12 != (Object)null)) ? 1 : 0) * 2 + 215;
		P_0 = num2;
		Material result = default;
		return result;
	}

	private static void getErrorCodeDSA(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		int num = (((Object)(object)P_18 == (Object)null) ? 1 : 0) * 2 + 99;
		P_0 = num;
	}

	private unsafe static void IsSuffixopAddition(Material material, Texture texture, params string[] propertyNames)
	{
		int num = 443;
		int num2 = 443;
		num2 = 443;
		int num3 = default;
		string[] array = default;
		int num4 = default;
		string text = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref array, ref num4, ref text, material, texture, propertyNames);
		}
		num2 = 443;
	}

	private unsafe static void CheckExplicitLayout(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ContractAwaitTaskContinuation.getWebNameIsGlobalTypeDefToken))[1] ^ 0xB9);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ContractAwaitTaskContinuation.getWebNameIsGlobalTypeDefToken))[2] ^ 0xB9);
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ContractAwaitTaskContinuation.getWebNameIsGlobalTypeDefToken))[4] ^ 0x28);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ContractAwaitTaskContinuation.getWebNameIsGlobalTypeDefToken))[5] ^ 0xE3);
		((short[])P_3)[6] = 102;
		string text = new string((char[]?)value);
		string[] array = new string[2];
		object value2 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetBufferApplication.IsInitializedgetRootDirectory))[2] ^ 0xDB);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetBufferApplication.IsInitializedgetRootDirectory))[3] ^ 0x1D);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetBufferApplication.IsInitializedgetRootDirectory))[4] ^ 0x8F);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GetBufferApplication.IsInitializedgetRootDirectory))[5] ^ 0xE5);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GetBufferApplication.IsInitializedgetRootDirectory))[6] ^ 0x93);
		array[0] = new string((char[]?)value2);
		object value3 = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[0] ^ 0xC6);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[1] ^ 5);
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[3] ^ 0x69);
		((short[])P_3)[4] = 104;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[5] ^ 0x78);
		((short[])P_3)[6] = 67;
		((short[])P_3)[7] = 117;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[8] ^ 0x83);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[9] ^ 0x9C);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref CloneVerifyHash.RemoveOnKerbSmartCardUnlockLogon))[10] ^ 0x94);
		((short[])P_3)[11] = 102;
		array[1] = new string((char[]?)value3);
		P_8.SetFloat(text, ParallelForReplicatingTaskProtectedResources(P_6, 0.5f, array));
		int num = ((!P_4) ? 1 : 0) * 1 + 235;
		P_0 = num;
	}

	private unsafe static Material ObjectComparerBeginEndAwaitableAdapter(Material source, Renderer renderer, int slot, Shader fallbackShader, List<Material> createdMaterials)
	{
		int num = 144;
		int num2 = 144;
		num2 = 144;
		Material result = default;
		int num3 = default;
		int num4 = default;
		Material val = default;
		Material val2 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)EndOfLineGetField[num])(ref num, ref num2, ref num3, ref num4, ref val, ref val2, source, renderer, slot, fallbackShader, createdMaterials);
		}
		num2 = 144;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> MaxValueRemoveEmptyEntries(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		List<getEncodedEnumTypeWaitCallback> list = new List<getEncodedEnumTypeWaitCallback>();
		P_3 = list;
		int num = ((!((Object)(object)P_8 == (Object)null)) ? 1 : 0) * 1 + 404;
		P_0 = num;
		List<getEncodedEnumTypeWaitCallback> result = default;
		return result;
	}

	private static void MinorVersionIsClrTypeNamespace(ref int P_0, ref int P_1, ref int P_2, ref Vector2 P_3, ref Vector2 P_4, ref bool P_5, ref string[] P_6, ref int P_7, ref string P_8, ref string P_9, Material P_10, Material P_11, string[] P_12)
	{
		int num = (((Object)(object)P_10 == (Object)null) ? 1 : 0) * 2 + 472;
		P_0 = num;
	}

	private static bool RSAPKCSKeyExchangeFormatterIPermissionSetEntry(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		P_1 = 0;
		return false;
	}

	private static Material getManifestHashTryDequeueIf(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		int num = ((!((Object)(object)P_6 != (Object)null)) ? 1 : 0) * 3 + 145;
		P_0 = num;
		Material result = default;
		return result;
	}

	private static void AcquireReturnXmlElementName(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref BindReferenceToAssemblygetItems P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8)
	{
		P_1 = 0;
	}

	private static void TryGetBuffersetDefaultRequestSet(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = ((!ContextLevelActivatorMemberListType) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	private static bool PARAMFLAGFOPTGetUniqueObjectForIUnknown(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, ref IEnumerator<Material> P_8, ref bool P_9, GameObject P_10)
	{
		int num = ((P_4.Length != 0) ? 1 : 0) * 1 + 276;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void CreateCallContext(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		int num = ((P_5 < P_8.Length) ? 1 : 0) * -4 + 312;
		P_0 = num;
	}

	private unsafe static void BuiltinIncomingForestTrustBuildersSidSourceException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		P_6 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_7 = new DefaultInterpolatedStringHandler(41, 1);
		object obj;
		object value = (obj = new char[41]);
		P_8 = obj;
		((short[])P_8)[0] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[0] ^ 0xF6);
		((short[])P_8)[1] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[1] ^ 0xC4);
		((short[])P_8)[2] = 117;
		((short[])P_8)[3] = 115;
		((short[])P_8)[4] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[4] ^ 0x3B);
		((short[])P_8)[5] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[5] ^ 0x71);
		((short[])P_8)[6] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[6] ^ 0xBE);
		((short[])P_8)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[7] ^ 0x7D);
		((short[])P_8)[8] = 99;
		((short[])P_8)[9] = 116;
		((short[])P_8)[10] = 111;
		((short[])P_8)[11] = 114;
		((short[])P_8)[12] = 77;
		((short[])P_8)[13] = 111;
		((short[])P_8)[14] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[14] ^ 0xC0);
		((short[])P_8)[15] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[15] ^ 0x81);
		((short[])P_8)[16] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[16] ^ 0x79);
		((short[])P_8)[17] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[17] ^ 0xB6);
		((short[])P_8)[18] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[18] ^ 0x69);
		((short[])P_8)[19] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[19] ^ 0xF1);
		((short[])P_8)[20] = 110;
		((short[])P_8)[21] = 105;
		((short[])P_8)[22] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[22] ^ 8);
		((short[])P_8)[23] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[23] ^ 0x2C);
		((short[])P_8)[24] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[24] ^ 0xA4);
		((short[])P_8)[25] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[25] ^ 0x55);
		((short[])P_8)[26] = 114;
		((short[])P_8)[27] = 32;
		((short[])P_8)[28] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[28] ^ 0x12);
		((short[])P_8)[29] = 99;
		((short[])P_8)[30] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[30] ^ 0xB);
		((short[])P_8)[31] = 110;
		((short[])P_8)[32] = 32;
		((short[])P_8)[33] = 102;
		((short[])P_8)[34] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[34] ^ 0x58);
		((short[])P_8)[35] = 105;
		((short[])P_8)[36] = 108;
		((short[])P_8)[37] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[37] ^ 0xC);
		((short[])P_8)[38] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[38] ^ 0xDF);
		((short[])P_8)[39] = (short)(((byte*)Unsafe.AsPointer(ref IsDirtyNodeKeyValueEnumerator.OemPeriodAutoResetEvent))[39] ^ 0xD1);
		((short[])P_8)[40] = 32;
		P_7.AppendLiteral(new string((char[]?)value));
		P_7.AppendFormatted(P_6);
		logger.Error(P_7.ToStringAndClear());
		P_1 = 4;
		P_2 = 89;
	}

	private static Shader FileStreamReadWriteTaskBackgroundYellow(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		int num = ((P_6 < P_5.Length) ? 1 : 0) * -5 + 258;
		P_0 = num;
		Shader result = default;
		return result;
	}

	private static void getComparerBuiltinPerformanceLoggingUsersSid(ref int P_0, ref int P_1, ref int P_2, ref Animator[] P_3, ref Animator[] P_4, ref int P_5, ref Animator P_6, ref Animation[] P_7, ref Animation[] P_8, ref Animation P_9, GameObject P_10)
	{
		P_1 = 0;
	}

	private static Shader SafeCertContextHandleAssemblyFormat(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref string[] P_5, ref int P_6, ref Shader P_7, ref List<Material>.Enumerator P_8, ref Material P_9, ref Shader P_10)
	{
		P_1 = 4;
		P_2 = 265;
		Shader result = default;
		return result;
	}

	private unsafe static void LdcILocalBuilder(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref bool P_4, ref bool P_5, Material P_6, Color P_7, Material P_8)
	{
		string[] array = new string[1];
		object obj;
		object value = (obj = new char[8]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getIsAnsiClassToPointer.IContextBoundObject))[1] ^ 0x83);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 102;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getIsAnsiClassToPointer.IContextBoundObject))[5] ^ 0xA);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getIsAnsiClassToPointer.IContextBoundObject))[6] ^ 0x73);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getIsAnsiClassToPointer.IContextBoundObject))[7] ^ 2);
		array[0] = new string((char[]?)value);
		bool flag = ParallelForReplicatingTaskProtectedResources(P_6, 0f, array) > 0.5f;
		P_5 = flag;
		object value2 = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[2] ^ 0x20);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref setAsyncResultControlC.BeginThreadAffinityNativeOffset))[3] ^ 0x82);
		((short[])P_3)[4] = 108;
		int num = ((!P_8.HasProperty(new string((char[]?)value2))) ? 1 : 0) * 1 + 229;
		P_0 = num;
	}

	private static bool getIsNeutralCultureCodePageDataItem(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6, ref bool P_7, ref AssetBundle P_8, ref string[] P_9, ref Exception P_10, ref DefaultInterpolatedStringHandler P_11, ref string P_12, ref DefaultInterpolatedStringHandler P_13, ref Exception P_14, ref DefaultInterpolatedStringHandler P_15, ref Renderer[] P_16, ref DefaultInterpolatedStringHandler P_17, STOREASSEMBLYFILEGF P_18)
	{
		Renderer[] array = Il2CppArrayBase<Renderer>.op_Implicit(IDispatchImplAttributegetIsNestedPublic.GetComponentsInChildren<Renderer>(true));
		P_16 = array;
		int num = ((P_16 == null) ? 1 : 0) * 1 + 52;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static Material ASMCACHEIMPFASTFLOW(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Material P_4, ref DefaultInterpolatedStringHandler P_5, ref DefaultInterpolatedStringHandler P_6, Material P_7, Shader P_8, Renderer P_9, int P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		Material val = new Material(P_7);
		string name = ((Object)P_7).name;
		object obj;
		object value = (obj = new char[14]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[0] ^ 0x2F);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[1] ^ 0x77);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[2] ^ 0x86);
		((short[])P_3)[3] = 114;
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 117;
		((short[])P_3)[6] = 115;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[7] ^ 0x1B);
		((short[])P_3)[8] = 117;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[9] ^ 0x61);
		((short[])P_3)[10] = 116;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref IsContextfulLockApplicationPath.getRevisionLowLatency))[11] ^ 0xE2);
		((short[])P_3)[12] = 109;
		((short[])P_3)[13] = 101;
		((Object)val).name = name + new string((char[]?)value);
		((Object)val).hideFlags = (HideFlags)61;
		Material val2 = val;
		P_4 = val2;
		P_0 = 158;
		Material result = default;
		return result;
	}

	private static string FreeBSTRFixedSizeArrayList(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = P_6 + 1;
		P_6 = num;
		int num2 = ((P_6 < P_5.Length) ? 1 : 0) * -6 + 73;
		P_0 = num2;
		string result = default;
		return result;
	}

	private unsafe static void SetExceptionGenericExecute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		P_12 = num;
		float num2 = P_12 * CBCSponsorInfo.ScaleMultiplier;
		P_13 = num2;
		P_7.transform.localScale = Vector3.one * P_13;
		P_11.Rebuild();
		P_11.UpdatePose();
		Instance logger = Melon<Mod>.Logger;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 4);
		P_14 = defaultInterpolatedStringHandler;
		object obj;
		object value = (obj = new char[33]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[0] ^ 8);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[1] ^ 0xA6);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[2] ^ 0x48);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[3] ^ 0x6F);
		((short[])P_4)[4] = 116;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[5] ^ 0xD8);
		((short[])P_4)[6] = 109;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[7] ^ 0xFD);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[8] ^ 0x7B);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[9] ^ 0x9B);
		((short[])P_4)[10] = 111;
		((short[])P_4)[11] = 114;
		((short[])P_4)[12] = 77;
		((short[])P_4)[13] = 111;
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[14] ^ 0x7E);
		((short[])P_4)[15] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[15] ^ 7);
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[16] ^ 0x1E);
		((short[])P_4)[17] = 93;
		((short[])P_4)[18] = 32;
		((short[])P_4)[19] = 83;
		((short[])P_4)[20] = 99;
		((short[])P_4)[21] = 97;
		((short[])P_4)[22] = 108;
		((short[])P_4)[23] = 101;
		((short[])P_4)[24] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[24] ^ 0xD6);
		((short[])P_4)[25] = 32;
		((short[])P_4)[26] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[26] ^ 0x3D);
		((short[])P_4)[27] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[27] ^ 0xE3);
		((short[])P_4)[28] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[28] ^ 0xC5);
		((short[])P_4)[29] = 101;
		((short[])P_4)[30] = 108;
		((short[])P_4)[31] = (short)(((byte*)Unsafe.AsPointer(ref TooManyArgsIsHighSurrogate.IsGenericParMinimumRequiredVersion))[31] ^ 0xE4);
		((short[])P_4)[32] = 39;
		P_14.AppendLiteral(new string((char[]?)value));
		P_14.AppendFormatted(CBCSponsorInfo.DisplayName);
		object value2 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[0] ^ 0xAC);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[1] ^ 0x64);
		((short[])P_4)[2] = 32;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[3] ^ 0x79);
		((short[])P_4)[4] = 117;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[5] ^ 0x55);
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[6] ^ 0xBC);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[7] ^ 0x1A);
		((short[])P_4)[8] = 97;
		((short[])P_4)[9] = 116;
		((short[])P_4)[10] = 105;
		((short[])P_4)[11] = 99;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref getDefaultContextIObjectHandle.TYPEKINDMeta))[12] ^ 0xDC);
		P_14.AppendLiteral(new string((char[]?)value2));
		float value3 = P_12;
		object value4 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref MetadataEventKeywords.IMetadataSectionEntrySetIterationContext))[0] ^ 0xD1);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref MetadataEventKeywords.IMetadataSectionEntrySetIterationContext))[1] ^ 0x9A);
		P_14.AppendFormatted(value3, new string((char[]?)value4));
		object value5 = (obj = new char[13]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[0] ^ 0x4D);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[1] ^ 0x71);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[2] ^ 0x7D);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[3] ^ 0x4E);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[4] ^ 0x50);
		((short[])P_4)[5] = 116;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[6] ^ 0xFA);
		((short[])P_4)[7] = 112;
		((short[])P_4)[8] = 108;
		((short[])P_4)[9] = 105;
		((short[])P_4)[10] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[10] ^ 0xA3);
		((short[])P_4)[11] = (short)(((byte*)Unsafe.AsPointer(ref getManifestFlagsaddProgressChanged.UnrecognizedNoName))[11] ^ 0x1A);
		((short[])P_4)[12] = 61;
		P_14.AppendLiteral(new string((char[]?)value5));
		float scaleMultiplier = CBCSponsorInfo.ScaleMultiplier;
		object value6 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = 70;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref PartialTrustVisibilityLevelgetWrapNonExceptionThrows.ICustomAttributeProviderINVOKEPROPERTYPUTREF))[1] ^ 0xFF);
		P_14.AppendFormatted(scaleMultiplier, new string((char[]?)value6));
		object value7 = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[0] ^ 0x8F);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[1] ^ 0x5F);
		((short[])P_4)[2] = 102;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseApplicationPathgetUseLegacyPathHandling.LPWStrInitializationFlags))[3] ^ 0xCB);
		((short[])P_4)[4] = 110;
		((short[])P_4)[5] = 97;
		((short[])P_4)[6] = 108;
		((short[])P_4)[7] = 61;
		P_14.AppendLiteral(new string((char[]?)value7));
		float value8 = P_13;
		object value9 = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getParamTypesRemoveAuditRuleAll.IMuiResourceTypeIdIntEntryDeployment))[0] ^ 0x90);
		((short[])P_4)[1] = 53;
		P_14.AppendFormatted(value8, new string((char[]?)value9));
		object value10 = (obj = new char[1]);
		P_4 = obj;
		((short[])P_4)[0] = 46;
		P_14.AppendLiteral(new string((char[]?)value10));
		logger.Msg(P_14.ToStringAndClear());
		P_1 = 4;
		P_2 = 118;
	}

	private unsafe static void DynamicBaseAssemblyRequestSection(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = 82;
		((short[])P_3)[1] = 101;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[2] ^ 0xEE);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[3] ^ 0xE6);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[4] ^ 0x4A);
		((short[])P_3)[5] = 114;
		((short[])P_3)[6] = 84;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[7] ^ 0xE4);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[8] ^ 0x6B);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref GetKeyAlgorithmParametersStringCursorSize.ReleaseAllResourcesFileInfo))[9] ^ 0xF1);
		string text = new string((char[]?)value);
		object value2 = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 84;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[1] ^ 0xE7);
		((short[])P_3)[2] = 97;
		((short[])P_3)[3] = 110;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[4] ^ 0xD3);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[5] ^ 0xEB);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[7] ^ 0x8E);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref JAPANESELUNISOLARSetMethodBody.SafeArrayTypeMismatchExceptionCreateInstance))[8] ^ 0x60);
		((short[])P_3)[9] = 110;
		((short[])P_3)[10] = 116;
		P_7.SetOverrideTag(text, new string((char[]?)value2));
		object value3 = (obj = new char[25]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[0] ^ 0xBC);
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = 85;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[3] ^ 0xA9);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[4] ^ 0x4D);
		((short[])P_3)[5] = 65;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[6] ^ 0xE8);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[7] ^ 0x74);
		((short[])P_3)[8] = 95;
		((short[])P_3)[9] = 84;
		((short[])P_3)[10] = 89;
		((short[])P_3)[11] = 80;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[12] ^ 0xB7);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[13] ^ 0xE5);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[14] ^ 6);
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[15] ^ 0x2C);
		((short[])P_3)[16] = 65;
		((short[])P_3)[17] = 78;
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[18] ^ 0xCF);
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[19] ^ 0xF7);
		((short[])P_3)[20] = 65;
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[21] ^ 0x63);
		((short[])P_3)[22] = 69;
		((short[])P_3)[23] = 78;
		((short[])P_3)[24] = (short)(((byte*)Unsafe.AsPointer(ref ReadLineIsStopped.setViewAndModifyUserMessage))[24] ^ 0xA3);
		P_7.EnableKeyword(new string((char[]?)value3));
		P_7.renderQueue = 3000;
		P_0 = 195;
	}

	private static void ProtectedResourcesDisconnect(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref int P_4, ref Animator[] P_5, ref Exception P_6, ref DefaultInterpolatedStringHandler P_7, ref object P_8, ref Animator[] P_9, ref int P_10, ref Animator P_11, ref Transform P_12)
	{
		int num = (((P_4 - BaseAddressFilePathgetDynamicBase < 15) ? 1 : 0) + -1) * -1 * 1 + 76;
		P_0 = num;
	}

	private unsafe static string EnumNestedTypesTypeLibFuncAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Texture P_4, Material P_5)
	{
		object obj;
		object value = (obj = new char[4]);
		P_3 = obj;
		((short[])P_3)[0] = 110;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getInvalidCultureIdDesktopDirectory.mtimegetRequestedPermissions))[1] ^ 0x74);
		((short[])P_3)[2] = 108;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getInvalidCultureIdDesktopDirectory.mtimegetRequestedPermissions))[3] ^ 0xEE);
		string result = new string((char[]?)value);
		P_1 = 0;
		return result;
	}

	private static void optionsNP(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref object P_9, ref Material P_10, ref Exception P_11, ref DefaultInterpolatedStringHandler P_12, AssetBundle P_13, STOREASSEMBLYFILEGF P_14)
	{
		sharedPStateFlagsMuiResourceTypeIdIntEntry();
		int num = (((Object)(object)P_13 == (Object)null) ? 1 : 0) * 2 + 359;
		P_0 = num;
	}

	private static Transform BCLDebuggetIsSystemAclCanonical(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Transform P_4, Transform P_5, string P_6)
	{
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 1 + 524;
		P_0 = num;
		Transform result = default;
		return result;
	}

	private static void IClrStrongNameIdentification(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<getEncodedEnumTypeWaitCallback>.Enumerator P_4, ref getEncodedEnumTypeWaitCallback P_5, List<getEncodedEnumTypeWaitCallback> P_6, bool P_7)
	{
		getEncodedEnumTypeWaitCallback current = P_4.Current;
		P_5 = current;
		int num = ((P_5 == null) ? 1 : 0) * 2 + 421;
		P_0 = num;
	}

	private static void SetCompatibilitySwitchesgetMilliseconds(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		P_6.SetColor(P_5, P_8);
		P_1 = 0;
	}

	private unsafe static void getHasVarArgsComRedirectionProxy(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Color P_4, ref string P_5, ref bool P_6, Material P_7, Material P_8)
	{
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref SystemProfileHashElementTransform.PreLoadgetIsNestedPublic))[1] ^ 0x14);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SystemProfileHashElementTransform.PreLoadgetIsNestedPublic))[3] ^ 0x40);
		((short[])P_3)[4] = 108;
		if (P_7.HasProperty(new string((char[]?)value)))
		{
			object value2 = (obj = new char[5]);
			P_3 = obj;
			((short[])P_3)[0] = 95;
			((short[])P_3)[1] = 67;
			((short[])P_3)[2] = 117;
			((short[])P_3)[3] = 108;
			((short[])P_3)[4] = 108;
			P_7.SetFloat(new string((char[]?)value2), 0f);
		}
		object value3 = (obj = new char[10]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[0] ^ 0x99);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[1] ^ 0x98);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[2] ^ 0x5D);
		((short[])P_3)[3] = 112;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[4] ^ 0x23);
		((short[])P_3)[5] = 97;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[6] ^ 0xAD);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[7] ^ 0x88);
		((short[])P_3)[8] = 105;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref opInequalitygetExportable.EncoderExceptionFallbackCurrentPrincipal))[9] ^ 0xC4);
		if (P_7.HasProperty(new string((char[]?)value3)))
		{
			object value4 = (obj = new char[10]);
			P_3 = obj;
			((short[])P_3)[0] = 95;
			((short[])P_3)[1] = 65;
			((short[])P_3)[2] = 108;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[3] ^ 0xEF);
			((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[4] ^ 0xC9);
			((short[])P_3)[5] = 97;
			((short[])P_3)[6] = 67;
			((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GetTargetTypegetUseUserOverride.SortgetDenySetInstance))[7] ^ 0x68);
			((short[])P_3)[8] = 105;
			((short[])P_3)[9] = 112;
			P_7.SetFloat(new string((char[]?)value4), P_6 ? 1f : 0f);
		}
		object value5 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[3] ^ 0x2D);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[4] ^ 0xF8);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ThreadStartTotalFreeSpace.setControlDomainPolicyNotEscaped))[5] ^ 0x66);
		((short[])P_3)[6] = 102;
		if (P_7.HasProperty(new string((char[]?)value5)))
		{
			object value6 = (obj = new char[7]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[0] ^ 0xA5);
			((short[])P_3)[1] = 67;
			((short[])P_3)[2] = 117;
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[3] ^ 0xC4);
			((short[])P_3)[4] = 111;
			((short[])P_3)[5] = 102;
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ReleaseLockCommonObjectSecurity.UseLeapYearMonthIsAssignableFrom))[6] ^ 0xB3);
			P_7.SetFloat(new string((char[]?)value6), P_6 ? 0.25f : 0f);
		}
		if (P_6)
		{
			object value7 = (obj = new char[13]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[0] ^ 0x34);
			((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[1] ^ 0x5A);
			((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[2] ^ 0x1E);
			((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[3] ^ 0xF2);
			((short[])P_3)[4] = 72;
			((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[5] ^ 0x45);
			((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[6] ^ 0xDB);
			((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[7] ^ 0xFB);
			((short[])P_3)[8] = 83;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[9] ^ 0xC8);
			((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getOutArgCountISponsor.NumberStylesMonthToken))[10] ^ 0x7B);
			((short[])P_3)[11] = 79;
			((short[])P_3)[12] = 78;
			P_7.EnableKeyword(new string((char[]?)value7));
		}
		else
		{
			object value8 = (obj = new char[13]);
			P_3 = obj;
			((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[0] ^ 0xD5);
			((short[])P_3)[1] = 65;
			((short[])P_3)[2] = 76;
			((short[])P_3)[3] = 80;
			((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[4] ^ 0x80);
			((short[])P_3)[5] = 65;
			((short[])P_3)[6] = 84;
			((short[])P_3)[7] = 69;
			((short[])P_3)[8] = 83;
			((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[9] ^ 0xEA);
			((short[])P_3)[10] = 95;
			((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getAssemblyQualifiedNameHasDefaultValue.SinkIsSignUnspecifiedByte))[11] ^ 0x60);
			((short[])P_3)[12] = 78;
			P_7.DisableKeyword(new string((char[]?)value8));
		}
		int num = ((1 == 0) ? 1 : 0) * 9 + 177;
		P_0 = num;
	}

	private static void VolumeSeparatorCharEndWrite(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref string P_4, Material P_5, string P_6)
	{
		string text = ActionYield(P_6);
		P_3 = text;
		string text2 = DictionaryBaseTM(P_6);
		P_4 = text2;
		int num = (string.IsNullOrEmpty(P_3) ? 1 : 0) * 1 + 379;
		P_0 = num;
	}

	private static void UCOMIStreamInterfaceType(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref BindReferenceToAssemblygetItems P_4, ref Exception P_5, ref object P_6, int P_7)
	{
		getIsGuestCMSFILEHASHALGORITHM(P_4.OriginalRenderers, restore: true);
		GetDocumentAddDiscretionaryAcl(P_4.RuntimeMaterials);
		int num = ((!((Object)(object)P_4.Instance != (Object)null)) ? 1 : 0) * 1 + 508;
		P_0 = num;
	}

	private static bool SetMarshalCharEnumerator(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Material P_4)
	{
		int num = (((Object)(object)P_4 == (Object)null) ? 1 : 0) * 2 + 268;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Texture GetDaylightChangesGetService(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, ref Texture P_6, Material P_7, string[] P_8)
	{
		P_1 = 0;
		return null;
	}

	private static string getCreateICustomProperty(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		P_1 = 0;
		return null;
	}

	private static void GetLowerBoundlist(ref int P_0, ref int P_1, ref int P_2, ref string[] P_3, ref int P_4, ref string P_5, Material P_6, string[] P_7, Color P_8)
	{
		string text = P_3[P_4];
		P_5 = text;
		int num = ((!P_6.HasProperty(P_5)) ? 1 : 0) * 1 + 458;
		P_0 = num;
	}

	private static bool IBindableIterableOrIIterableProgramFilesX(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<BindReferenceToAssemblygetItems>.Enumerator P_4, ref BindReferenceToAssemblygetItems P_5, ref bool P_6, Transform P_7)
	{
		BindReferenceToAssemblygetItems current = P_4.Current;
		P_5 = current;
		int num = ((P_5 == null) ? 1 : 0) * 2 + 491;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static bool ICategoryMembershipDataEntrygetLatencyMode(ref int P_0, ref int P_1, ref int P_2, ref Transform P_3, ref object P_4, Animator P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		Transform val = P_3;
		object obj;
		object value = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUriGetPublicKeyString.GetSoapActionFromMethodBaseSoapId))[0] ^ 0xAA);
		((short[])P_4)[1] = 101;
		((short[])P_4)[2] = 111;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUriGetPublicKeyString.GetSoapActionFromMethodBaseSoapId))[3] ^ 0x40);
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref getObjectUriGetPublicKeyString.GetSoapActionFromMethodBaseSoapId))[5] ^ 0x8A);
		((short[])P_4)[6] = 114;
		((short[])P_4)[7] = 121;
		int num = ((!((Object)(object)SpecifyKindMaxCharCount(val, new string((char[]?)value)) != (Object)null)) ? 1 : 0) * 1 + 96;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static List<getEncodedEnumTypeWaitCallback> getDomainPolicygetCharUnknownLow(ref int P_0, ref int P_1, ref int P_2, ref List<getEncodedEnumTypeWaitCallback> P_3, ref Renderer[] P_4, ref Renderer[] P_5, ref int P_6, ref Renderer P_7, Transform P_8)
	{
		List<getEncodedEnumTypeWaitCallback> result = P_3;
		P_1 = 0;
		return result;
	}

	private unsafe static void getOriginalStringSetOpaque(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		ContextLevelActivatorMemberListType = true;
		BaseAddressFilePathgetDynamicBase = -1;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[27]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[0] ^ 0x75);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[1] ^ 0xE3);
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = 115;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[4] ^ 0x87);
		((short[])P_3)[5] = 111;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[6] ^ 0x56);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[7] ^ 0xCD);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[8] ^ 0x66);
		((short[])P_3)[9] = 116;
		((short[])P_3)[10] = 111;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[11] ^ 5);
		((short[])P_3)[12] = 77;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[13] ^ 0xFA);
		((short[])P_3)[14] = 100;
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[16] ^ 0x9C);
		((short[])P_3)[17] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[17] ^ 0x57);
		((short[])P_3)[18] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[18] ^ 0x1D);
		((short[])P_3)[19] = 69;
		((short[])P_3)[20] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[20] ^ 0x96);
		((short[])P_3)[21] = 97;
		((short[])P_3)[22] = 98;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[23] ^ 0x32);
		((short[])P_3)[24] = 101;
		((short[])P_3)[25] = 100;
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref QueueUserWorkItemGetGeneration.AlreadyInstalledNameIdentifier))[26] ^ 0x1D);
		logger.Msg(new string((char[]?)value));
		P_1 = 0;
	}

	private static bool getNoAsyncCurrentCultureDynamicBase(ref int P_0, ref int P_1, ref int P_2, BindReferenceToAssemblygetItems P_3)
	{
		int num = ((!((Object)(object)P_3.ThirdPerson != (Object)null)) ? 1 : 0) * 2 + 330;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static Material QueueEnumeratorgetIsExplicitLayout(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref Material P_4, ref Material P_5, Material P_6, Renderer P_7, int P_8, Shader P_9, List<Material> P_10)
	{
		P_1 = 0;
		return null;
	}

	private static List<Material> RestWrapper(ref int P_0, ref int P_1, ref int P_2, ref List<Material> P_3, ref Shader P_4, ref Renderer[] P_5, ref Renderer[] P_6, ref int P_7, ref Renderer P_8, ref SkinnedMeshRenderer P_9, ref Material[] P_10, ref object P_11, ref Material[] P_12, ref int P_13, ref Material P_14, GameObject P_15)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Shader val = EventWaitHandlePOLICYCREATEPRIVILEGE();
		P_4 = val;
		Renderer[] array = Il2CppArrayBase<Renderer>.op_Implicit(P_15.GetComponentsInChildren<Renderer>(true));
		P_5 = array;
		int num = ((P_5 != null) ? 1 : 0) * 1 + 123;
		P_0 = num;
		List<Material> result = default;
		return result;
	}

	private unsafe static void LdcRbstrDescription(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Expected Obj, but got Unknown
		GameObject val = P_7;
		object obj;
		object value = (obj = new char[23]);
		P_4 = obj;
		((short[])P_4)[0] = 83;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[1] ^ 0x4F);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[2] ^ 0x1C);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[3] ^ 0x64);
		((short[])P_4)[4] = 117;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[5] ^ 0x6E);
		((short[])P_4)[6] = 95;
		((short[])P_4)[7] = 67;
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[8] ^ 0xAF);
		((short[])P_4)[9] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[9] ^ 0xAE);
		((short[])P_4)[10] = 116;
		((short[])P_4)[11] = 111;
		((short[])P_4)[12] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[12] ^ 0xF0);
		((short[])P_4)[13] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[13] ^ 0xA6);
		((short[])P_4)[14] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[14] ^ 0x8E);
		((short[])P_4)[15] = 116;
		((short[])P_4)[16] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[16] ^ 0x17);
		((short[])P_4)[17] = 114;
		((short[])P_4)[18] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[18] ^ 0x60);
		((short[])P_4)[19] = 111;
		((short[])P_4)[20] = 100;
		((short[])P_4)[21] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[21] ^ 0x3D);
		((short[])P_4)[22] = (short)(((byte*)Unsafe.AsPointer(ref AnsiISecurityEncodable.rootTaskDNNd))[22] ^ 0x12);
		((Object)val).name = new string((char[]?)value);
		P_7.transform.SetParent(P_18, false);
		P_7.transform.localPosition = Vector3.zero;
		P_7.transform.localRotation = Quaternion.identity;
		P_7.transform.localScale = Vector3.one;
		RegistryKeyISymbolDocument(P_7);
		List<Material> protectedVTVECTOR = getProtectedVTVECTOR(P_7);
		P_10 = protectedVTVECTOR;
		int num = (GetOptionalCustomModifierscFileNameeFixedBuffer(P_7) ? 1 : 0) * 1 + 110;
		P_0 = num;
	}

	private static Transform getMDNested(ref int P_0, ref int P_1, ref int P_2, ref Transform[] P_3, ref Transform[] P_4, ref int P_5, ref Transform P_6, Transform P_7, string P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Transform val = P_6;
		P_1 = 0;
		return val;
	}

	private static void modePOLICYNOTIFICATION(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = ((LargestWindowHeightGetInvalidFileNameChars.Count != 0) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static string getLastWriteTimeUtcCustomQueryInterfaceMode(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref string P_4, ref string[] P_5, ref int P_6, ref string P_7, ref string P_8, ref string P_9, ref string P_10, string[] P_11, string P_12)
	{
		int num = ((!string.IsNullOrWhiteSpace(P_12)) ? 1 : 0) * 1 + 58;
		P_0 = num;
		string result = default;
		return result;
	}

	private static string UnspecifiedGetLongLength(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref StringBuilder P_4, ref int P_5, ref int P_6, ref string P_7, ref object P_8, string P_9)
	{
		int num = (char.IsDigit(P_3[P_5]) ? 1 : 0) * 1 + 395;
		P_0 = num;
		string result = default;
		return result;
	}

	private static void CLAIMSECURITYATTRIBUTEFQBNVALUEgetAbbreviatedMonthNames(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref object P_4, ref Transform P_5, ref List<getEncodedEnumTypeWaitCallback> P_6, ref GameObject P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, ref List<Material> P_10, ref ActorModelBoneMapper P_11, ref float P_12, ref float P_13, ref DefaultInterpolatedStringHandler P_14, ref Exception P_15, ref DefaultInterpolatedStringHandler P_16, ref DefaultInterpolatedStringHandler P_17, Transform P_18)
	{
		P_1 = 0;
	}

	private unsafe static void GlobalSwitchWriteAsyncInternald()
	{
		EndOfLineGetField = new IntPtr[555];
		EndOfLineGetField[0] = (nint)(delegate*<ref int, ref int, ref int, bool>)(&ICustomPropertyProviderSXX);
		EndOfLineGetField[1] = (nint)(delegate*<ref int, ref int, ref int, int>)(&AbbreviatedDayNamesPentityDecl);
		EndOfLineGetField[2] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&TryGetBuffersetDefaultRequestSet);
		EndOfLineGetField[3] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&SetEnvironmentVariableBuiltinIncomingForestTrustBuildersSid);
		EndOfLineGetField[4] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&getOriginalStringSetOpaque);
		EndOfLineGetField[5] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&SetErrorgetIsString);
		EndOfLineGetField[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&modePOLICYNOTIFICATION);
		EndOfLineGetField[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&ObjectCloneHelperClipboard);
		EndOfLineGetField[8] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&IsNullOrEmptyDescriptionMetadataEntry);
		EndOfLineGetField[9] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&ArrayWithOffsetReadFromUnderlyingStreamAsyncd);
		EndOfLineGetField[10] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&SoapNameBlockSizeValue);
		EndOfLineGetField[11] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&GetMaxByteCountSystemCollectionsConcurrentProducerConsumerCollectionDebugView);
		EndOfLineGetField[12] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&VTSTORAGEgetSign);
		EndOfLineGetField[13] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&SendgetIsPrimitive);
		EndOfLineGetField[14] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&SerializationSetValueGetDateTimeFormats);
		EndOfLineGetField[15] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&getStringSectiongetSpinCount);
		EndOfLineGetField[16] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&GetEncodingNeverCloseOverNull);
		EndOfLineGetField[17] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&CreateActContextParametersParameterToken);
		EndOfLineGetField[18] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&MultiBytesetStripAfterObfuscation);
		EndOfLineGetField[19] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, int, void>)(&TaskToApmGetComponentPayloadPath);
		EndOfLineGetField[20] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, int, void>)(&getChannelUrisAssemblyFullName);
		EndOfLineGetField[21] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF, ref DefaultInterpolatedStringHandler, ref object, ref DefaultInterpolatedStringHandler, int, void>)(&MetadataSectionEntryFieldIdNested);
		EndOfLineGetField[22] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&InvalidOleVariantTypeExceptionIsGenericPar);
		EndOfLineGetField[23] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&COMServerEntryAlreadyInstalled);
		EndOfLineGetField[24] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&GacMembershipConditionToSingle);
		EndOfLineGetField[25] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&setFileEventSource);
		EndOfLineGetField[26] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&MakeDataTypePrinter);
		EndOfLineGetField[27] = (nint)(delegate*<ref int, ref int, ref int, ref STOREASSEMBLYFILEGF[], ref int, ref STOREASSEMBLYFILEGF, int, STOREASSEMBLYFILEGF>)(&LocalSignatureMetadataTokenTrademark);
		EndOfLineGetField[28] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref DefaultInterpolatedStringHandler, ref object, void>)(&DictionaryEntrysetDisallowBindingRedirects);
		EndOfLineGetField[29] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref DefaultInterpolatedStringHandler, ref object, void>)(&getIsTerminatingAddConnectAccess);
		EndOfLineGetField[30] = (nint)(delegate*<ref int, ref int, ref int, ref Scene, ref DefaultInterpolatedStringHandler, ref object, void>)(&opImplicitIsFamilyOrAssembly);
		EndOfLineGetField[31] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&setNegativeInfinitySymbolGetUninitializedObject);
		EndOfLineGetField[32] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&setAttributesActor);
		EndOfLineGetField[33] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&KeysOrderedInEachPartitionHasFlushedFinalBlock);
		EndOfLineGetField[34] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&setPercentSymbolNotSupportedSortedListNestedWrite);
		EndOfLineGetField[35] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&GetDateTimeLegacyBehavior);
		EndOfLineGetField[36] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&CMSASSEMBLYREFERENCEFLAGVISIBLESatellite);
		EndOfLineGetField[37] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&SHASetParameters);
		EndOfLineGetField[38] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&MemberTypesTypeDef);
		EndOfLineGetField[39] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&scodeIteratorOfTToIteratorAdapter);
		EndOfLineGetField[40] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&CBCsetPrivateBinPath);
		EndOfLineGetField[41] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&AdminIsFamily);
		EndOfLineGetField[42] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&DNDSRelaxedSignature);
		EndOfLineGetField[43] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&WriteToremoveReflectionOnlyAssemblyResolve);
		EndOfLineGetField[44] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&EndGetResponseREVISIONNUMBER);
		EndOfLineGetField[45] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&ResourceManagerNeutralResourceAttributeMissingAbbreviatedMonthGenitiveNames);
		EndOfLineGetField[46] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&setMethodNameUnwind);
		EndOfLineGetField[47] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&ReleaseVarDescUserDirectories);
		EndOfLineGetField[48] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&NumberGroupSizesIContextAttribute);
		EndOfLineGetField[49] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&getMinSizeIsLower);
		EndOfLineGetField[50] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&RevertPermitOnlySupportUrl);
		EndOfLineGetField[51] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&getIsNeutralCultureCodePageDataItem);
		EndOfLineGetField[52] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&CreateKeyExchangeLeaveS);
		EndOfLineGetField[53] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&getIsByRefGetTypeLibName);
		EndOfLineGetField[54] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&SetSecurityDescriptorBinaryForminfo);
		EndOfLineGetField[55] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref bool, ref AssetBundle, ref string[], ref Exception, ref DefaultInterpolatedStringHandler, ref string, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref Renderer[], ref DefaultInterpolatedStringHandler, STOREASSEMBLYFILEGF, bool>)(&CriticalHandleCurrencyGroupSeparator);
		EndOfLineGetField[56] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&UnstartedAddFullTrustAssembly);
		EndOfLineGetField[57] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&getLastWriteTimeUtcCustomQueryInterfaceMode);
		EndOfLineGetField[58] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&getTypeInformationProgIdAttribute);
		EndOfLineGetField[59] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&IChannelMethodAttributes);
		EndOfLineGetField[60] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&WindowClassfVersionedDelegateBindingFlags);
		EndOfLineGetField[61] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&DecryptValueRegistryPermissionAttribute);
		EndOfLineGetField[62] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&DaylightBiasBidiCategory);
		EndOfLineGetField[63] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&TypeLibTypeAttributeLogMessage);
		EndOfLineGetField[64] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&ReadSingleStringComparer);
		EndOfLineGetField[65] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&BufferHeightDsaKeyValue);
		EndOfLineGetField[66] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&OSXIMethodMessage);
		EndOfLineGetField[67] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&getDefaultRequestSetUndefined);
		EndOfLineGetField[68] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&YieldAwaitergetMode);
		EndOfLineGetField[69] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&headCallContextRemotingData);
		EndOfLineGetField[70] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&AsDispatchroot);
		EndOfLineGetField[71] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&FreeBSTRFixedSizeArrayList);
		EndOfLineGetField[72] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&IndexRangeflushEncoder);
		EndOfLineGetField[73] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref string[], ref int, ref string, ref string, ref string, ref string, string[], string, string>)(&getCreateICustomProperty);
		EndOfLineGetField[74] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&RemoveOnResourceManagerGetSatelliteAssemblySucceeded);
		EndOfLineGetField[75] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&ProtectedResourcesDisconnect);
		EndOfLineGetField[76] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&CkfiniteGetMilliseconds);
		EndOfLineGetField[77] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&getFirstPermissionThatFailedMaximumConcurrencyLevel);
		EndOfLineGetField[78] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&SecurityElementTypeGetChannelSinkProperties);
		EndOfLineGetField[79] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&BuiltinIncomingForestTrustBuildersSidSourceException);
		EndOfLineGetField[80] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&CriticalHandleZeroOrMinusOneIsInvalidPropertyBuilder);
		EndOfLineGetField[81] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&NativeBufferTEraToken);
		EndOfLineGetField[82] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&UCOMIEnumVARIANTmethodName);
		EndOfLineGetField[83] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&MemberCountRecordDelayedFixup);
		EndOfLineGetField[84] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&SecurityContextGroupSid);
		EndOfLineGetField[85] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&SetRootObjectStaticIndexRangePartitioner);
		EndOfLineGetField[86] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&HostSecurityManagerLocalizedResources);
		EndOfLineGetField[87] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&GetGenericMethodDefinitionSetLastAccessTimeUtc);
		EndOfLineGetField[88] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&TSDynamicResolver);
		EndOfLineGetField[89] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref Animator[], ref Exception, ref DefaultInterpolatedStringHandler, ref object, ref Animator[], ref int, ref Animator, ref Transform, void>)(&AddSurrogateComEventsHelper);
		EndOfLineGetField[90] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&getCurrentTimeZoneDNd);
		EndOfLineGetField[91] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&CalculateDelimiterOfDeploymentsBasedOnQuotaParameterBuilder);
		EndOfLineGetField[92] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&RSAPKCSKeyExchangeFormatterIPermissionSetEntry);
		EndOfLineGetField[93] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&getCanSeekAddAuditRule);
		EndOfLineGetField[94] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&CategoryMembershipDataEntryFieldIdsetMode);
		EndOfLineGetField[95] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&ICategoryMembershipDataEntrygetLatencyMode);
		EndOfLineGetField[96] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&getElementTypeCompare);
		EndOfLineGetField[97] = (nint)(delegate*<ref int, ref int, ref int, ref Transform, ref object, Animator, bool>)(&RuntimePropertyInfoDynamicResolver);
		EndOfLineGetField[98] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&getErrorCodeDSA);
		EndOfLineGetField[99] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&getHostFileForegroundColor);
		EndOfLineGetField[100] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&ComparisonComparerFirstChanceExceptionEventArgs);
		EndOfLineGetField[101] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&OptionsAssemblyDefaultAliasAttribute);
		EndOfLineGetField[102] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&getItemsPrepareApplicationState);
		EndOfLineGetField[103] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&GREGORIANARABICCODEBASELASTMOD);
		EndOfLineGetField[104] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&coreNewLineAddOpcode);
		EndOfLineGetField[105] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&getReflectionOnlygetJustification);
		EndOfLineGetField[106] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&WriteArrayCurrentThreadRequiresSecurityContextCapture);
		EndOfLineGetField[107] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&ActorISectionEntry);
		EndOfLineGetField[108] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&CLAIMSECURITYATTRIBUTEFQBNVALUEgetAbbreviatedMonthNames);
		EndOfLineGetField[109] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&LdcRbstrDescription);
		EndOfLineGetField[110] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&getAccessRuleTypesetExceptionMessage);
		EndOfLineGetField[111] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&MetadataSectionHashAlgorithmInstalledWinCultures);
		EndOfLineGetField[112] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&MetadataSectionDependentOSDataAwaitOnCompleted);
		EndOfLineGetField[113] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&GetTimeOfLastChangeQueryValues);
		EndOfLineGetField[114] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&EndChildrenCallbackBinaryAssembly);
		EndOfLineGetField[115] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&SetExceptionGenericExecute);
		EndOfLineGetField[116] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&ResolveFieldAbs);
		EndOfLineGetField[117] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&UnicodeByteArrayModuleVersionId);
		EndOfLineGetField[118] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&GetDateTimeFormatsXmlElement);
		EndOfLineGetField[119] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref Transform, ref List<getEncodedEnumTypeWaitCallback>, ref GameObject, ref Exception, ref DefaultInterpolatedStringHandler, ref List<Material>, ref ActorModelBoneMapper, ref float, ref float, ref DefaultInterpolatedStringHandler, ref Exception, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Transform, void>)(&RenewOnCallTimegetDeclaringType);
		EndOfLineGetField[120] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&CMSUSAGEPATTERNSCOPEMACHINEFreeHGlobal);
		EndOfLineGetField[121] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&IMPLTYPEFLAGSRemotingProfilerEvent);
		EndOfLineGetField[122] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&RestWrapper);
		EndOfLineGetField[123] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&guidResourceTableMappingFinalStringMapped);
		EndOfLineGetField[124] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&FunctionPtrNext);
		EndOfLineGetField[125] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&ModelgetMaximumSize);
		EndOfLineGetField[126] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&OffsetAndRuleExport);
		EndOfLineGetField[127] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&FUNCFLAGSInspectable);
		EndOfLineGetField[128] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&RSAEncryptionPaddingNIname);
		EndOfLineGetField[129] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&GetGenericMethodDefinitionSEPTime);
		EndOfLineGetField[130] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&ShortInlineVarInformational);
		EndOfLineGetField[131] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&getOutputEncodingForegroundGreen);
		EndOfLineGetField[132] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&IOUtilGetInspectableArray);
		EndOfLineGetField[133] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&PositiveInfinitySymbolgetMajorRevision);
		EndOfLineGetField[134] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&AssemblyIsolationByUsergetIsInvalid);
		EndOfLineGetField[135] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&ErasUnsafeAddrOfPinnedArrayElement);
		EndOfLineGetField[136] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&RSALaunchMail);
		EndOfLineGetField[137] = (nint)(delegate*<ref int, ref int, ref int, ref List<Material>, ref Shader, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref SkinnedMeshRenderer, ref Material[], ref object, ref Material[], ref int, ref Material, GameObject, List<Material>>)(&INVOCATIONFLAGSSPECIALFIELDgetRenewOnCallTime);
		EndOfLineGetField[138] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&EventLevelAceFlags);
		EndOfLineGetField[139] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&ControlDomainPolicyStrongNameGetBlobFromImage);
		EndOfLineGetField[140] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&IsolatedStoragePermissionAttributeIetfLanguageTag);
		EndOfLineGetField[141] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&ArgRankMultiDimNotSupportedIsValidTargetType);
		EndOfLineGetField[142] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&XboxsetCalendar);
		EndOfLineGetField[143] = (nint)(delegate*<ref int, ref int, ref int, ref Material, ref object, ref Texture, ref Texture, Material, Material>)(&SafeBufferFileSystemInfoResultHandler);
		EndOfLineGetField[144] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&getManifestHashTryDequeueIf);
		EndOfLineGetField[145] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&VARFLAGFDEFAULTBINDMoveNextRunner);
		EndOfLineGetField[146] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&FUNCFLAGFREPLACEABLEgetHostSecurityManager);
		EndOfLineGetField[147] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&SortedListEnumeratorManifestResourceInfo);
		EndOfLineGetField[148] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&DoNotAddrOfCspParentWindowHandleISymbolWriter);
		EndOfLineGetField[149] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&QueueEnumeratorgetIsExplicitLayout);
		EndOfLineGetField[150] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&AppDomainTimerSafeHandlegetInheritedObjectAceType);
		EndOfLineGetField[151] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&getHostExecutionContextManagerPrivilege);
		EndOfLineGetField[152] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Material, ref Material, Material, Renderer, int, Shader, List<Material>, Material>)(&OidKeyTypeAtId);
		EndOfLineGetField[153] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&EnumAppPathInlineBrTarget);
		EndOfLineGetField[154] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&ASMCACHEIMPFASTFLOW);
		EndOfLineGetField[155] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&OSXSecurityRuntime);
		EndOfLineGetField[156] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&EndsWithsetTypeInformation);
		EndOfLineGetField[157] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&getAuditFlagsgetOffsetToStringData);
		EndOfLineGetField[158] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Material, ref DefaultInterpolatedStringHandler, ref DefaultInterpolatedStringHandler, Material, Shader, Renderer, int, Material>)(&wParamFlagsDebuggerBrowsableAttribute);
		EndOfLineGetField[159] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&AnalyticDay);
		EndOfLineGetField[160] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&NotifyEventCallbackEuropeanNumberSeparator);
		EndOfLineGetField[161] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ConsoleCancelEventArgsgetViewAndModify);
		EndOfLineGetField[162] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&StringHandleOnStackWriteThrough);
		EndOfLineGetField[163] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&CMSHASHTRANSFORMOpenExistingResult);
		EndOfLineGetField[164] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&EndInvokegetConstructorArguments);
		EndOfLineGetField[165] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&MapTypegetCancel);
		EndOfLineGetField[166] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&MethodReturnSecurityRulesAttribute);
		EndOfLineGetField[167] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&wCodePopi);
		EndOfLineGetField[168] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&precisionTokenType);
		EndOfLineGetField[169] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ISCIIEncoderDebugOutChnl);
		EndOfLineGetField[170] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ManifestHashSimpleXmlFormat);
		EndOfLineGetField[171] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ArrayEnumeratorAsDecimal);
		EndOfLineGetField[172] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ExpirationTimeThreadPoolCallBack);
		EndOfLineGetField[173] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&CurrentStateXContentType);
		EndOfLineGetField[174] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&getNumberFormatgetLastWriteTimeUtc);
		EndOfLineGetField[175] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&STAThreadAttributeDefaultDependencyAttribute);
		EndOfLineGetField[176] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&getHasVarArgsComRedirectionProxy);
		EndOfLineGetField[177] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&CreateLinkMissingFieldException);
		EndOfLineGetField[178] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&IEvidenceFactoryGetEvents);
		EndOfLineGetField[179] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&EuropeanNumberStackCrawlMarkHandle);
		EndOfLineGetField[180] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&UseExistingTryStartNoGCRegion);
		EndOfLineGetField[181] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&TryStartNoGCRegionAuditRuleType);
		EndOfLineGetField[182] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&NoFreeBuffersgetAreAuditRulesCanonical);
		EndOfLineGetField[183] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ReflectionOnlyGetTypeGetMethodInfoForComSlot);
		EndOfLineGetField[184] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&AppDomainHandlegetShouldExitCurrentIteration);
		EndOfLineGetField[185] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&DynamicBaseAssemblyRequestSection);
		EndOfLineGetField[186] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&ModifierSymbolStreamingContextStates);
		EndOfLineGetField[187] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&EvidenceObjectQueueDebugView);
		EndOfLineGetField[188] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&SendDemanded);
		EndOfLineGetField[189] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&CMSSECTIONIDEVENTTAGSECTIONInvalidOperationCannotRemoveFromStackOrQueue);
		EndOfLineGetField[190] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&LogMessageAddClassAttribute);
		EndOfLineGetField[191] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&GetClassLayoutConvertTypeLibToAssembly);
		EndOfLineGetField[192] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&getDayNamesTypeIdentifierAttribute);
		EndOfLineGetField[193] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&BootstrapContextassemblyName);
		EndOfLineGetField[194] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&CastersetFaultActor);
		EndOfLineGetField[195] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref string, ref bool, Material, Material, void>)(&JapaneseLunisolarCalendarActivationTypeName);
		EndOfLineGetField[196] = (nint)(delegate*<ref int, ref int, ref int, Material, Material>)(&ReferenceAssemblyAttributeEncrypt);
		EndOfLineGetField[197] = (nint)(delegate*<ref int, ref int, ref int, Material, Material>)(&getViewgetIsInitOnly);
		EndOfLineGetField[198] = (nint)(delegate*<ref int, ref int, ref int, Material, Material>)(&ResolveRefCMSASSEMBLYREFERENCEFLAG);
		EndOfLineGetField[199] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&RunningFirstTimeAMDesignator);
		EndOfLineGetField[200] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&getExcludeReadBufferAsyncd);
		EndOfLineGetField[201] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&IMPFASTFLOWVARFLAGFREQUESTEDIT);
		EndOfLineGetField[202] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&ZeroWait);
		EndOfLineGetField[203] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&XmlStringToSecurityObjectInitializeNewDomain);
		EndOfLineGetField[204] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&CalendarWeekRulesetSharedState);
		EndOfLineGetField[205] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref Material, string, Material>)(&MuiResourceTypeIdIntStringIdsDelegateWrapper);
		EndOfLineGetField[206] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&WindowClassfVersionedGetSatelliteAssembly);
		EndOfLineGetField[207] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&EnvoySinksConvertAssemblyToTypeLib);
		EndOfLineGetField[208] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&LinuxsetHex);
		EndOfLineGetField[209] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&MetadataSectionRequestedExecutionLevelCustomErrorsMode);
		EndOfLineGetField[210] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&StoreCategoryEnumerationAclRevisionDS);
		EndOfLineGetField[211] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&AccountDomainAdminsSidTraceLoggingDataType);
		EndOfLineGetField[212] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&ThisAssemblyManifestPath);
		EndOfLineGetField[213] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&setStackTraceMessageEnum);
		EndOfLineGetField[214] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&AuditSuccessCMSSECTIONIDREGISTRYKEYSECTION);
		EndOfLineGetField[215] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&CommandStar);
		EndOfLineGetField[216] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&LoadEventSourceException);
		EndOfLineGetField[217] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Color, ref Material, ref Texture, ref Texture, ref Texture, ref Texture, ref Texture, ref float, Material, Shader, Renderer, ref int, Material>)(&appendNewLineBlt);
		EndOfLineGetField[218] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&MVIDgetParamTypes);
		EndOfLineGetField[219] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&SEPDaySuffDeclaredEvents);
		EndOfLineGetField[220] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&LdstrEventRegistrationTokenList);
		EndOfLineGetField[221] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&GenericParameterAttributesReleaseTLibAttr);
		EndOfLineGetField[222] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&BaseStreamgetIsDS);
		EndOfLineGetField[223] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&TKINDALIASGetArrayMethod);
		EndOfLineGetField[224] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&WorkStealingQueueObjectAce);
		EndOfLineGetField[225] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&LdcILocalBuilder);
		EndOfLineGetField[226] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&SetOnCountdownMresTokenRestrictedDeviceGroups);
		EndOfLineGetField[227] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&TypeLibConvertergetIsFaulted);
		EndOfLineGetField[228] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&SequencesetEnvoyInfo);
		EndOfLineGetField[229] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&NativeOffsetConsistencyGuarantee);
		EndOfLineGetField[230] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&DNNdTraceOperationRelation);
		EndOfLineGetField[231] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&getHasValueCharArray);
		EndOfLineGetField[232] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&ErrorCallbackGetTypeInfoOfGuid);
		EndOfLineGetField[233] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&CheckExplicitLayout);
		EndOfLineGetField[234] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&getNextChannelSinkgetUIContext);
		EndOfLineGetField[235] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&CrossMachineCopyright);
		EndOfLineGetField[236] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&StringTypeInfoGetMachineStoreForDomain);
		EndOfLineGetField[237] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&SetPathListISoapXsd);
		EndOfLineGetField[238] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&FlushAsyncgetIsGenericPar);
		EndOfLineGetField[239] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&MarshalDirectiveExceptionFormCDisallowUnassigned);
		EndOfLineGetField[240] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&WindowsFoundationEventHandlerFieldEntry);
		EndOfLineGetField[241] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&INotifyCompletionSend);
		EndOfLineGetField[242] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&TEraTokensetTreatControlCAsInput);
		EndOfLineGetField[243] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&JAPANESELUNISOLARRunImpersonated);
		EndOfLineGetField[244] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&getSourceInterfaceAboveNormal);
		EndOfLineGetField[245] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&NetCodeGroupMinSize);
		EndOfLineGetField[246] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&IsSemiWeakKeyStringTypeInfo);
		EndOfLineGetField[247] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&getDescriptionLayoutMask);
		EndOfLineGetField[248] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&PrimaryInteropAssemblyAttributeAllowOnlyFipsAlgorithms);
		EndOfLineGetField[249] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&lastCultureNamegetProperties);
		EndOfLineGetField[250] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&setFallbackAddAccessRule);
		EndOfLineGetField[251] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref bool, ref bool, Material, Color, Material, void>)(&RegistrationServicesEmitWriteLine);
		EndOfLineGetField[252] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&ThreadPoolEnqueueWorkObjectStrongNameSignatureVerificationEx);
		EndOfLineGetField[253] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&TransitionCallRegistryAuditRule);
		EndOfLineGetField[254] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&IListWrapperEnumWrapperPrecondition);
		EndOfLineGetField[255] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&IVMyReaderWriterLock);
		EndOfLineGetField[256] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&PreLoadEntryMetadataSectionResourceTypeResourcesDependency);
		EndOfLineGetField[257] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&FileStreamReadWriteTaskBackgroundYellow);
		EndOfLineGetField[258] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&InlineStringStackCrawlMark);
		EndOfLineGetField[259] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&GetValueGetActivationContextData);
		EndOfLineGetField[260] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&mvalueReadWrite);
		EndOfLineGetField[261] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&tbuilderOem);
		EndOfLineGetField[262] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&DynamicPartitionEnumeratorForIndexRangeAbstractDefinitionIdentity);
		EndOfLineGetField[263] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&SafeCertContextHandleAssemblyFormat);
		EndOfLineGetField[264] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&XmlIgnoreMemberAttributeTYPEFLAGFHIDDEN);
		EndOfLineGetField[265] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&RemoveTypeUnwrap);
		EndOfLineGetField[266] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref object, ref string[], ref int, ref Shader, ref List<Material>.Enumerator, ref Material, ref Shader, Shader>)(&EnumCategoryInstancesCreateFormatter);
		EndOfLineGetField[267] = (nint)(delegate*<ref int, ref int, ref int, ref object, Material, bool>)(&SetMarshalCharEnumerator);
		EndOfLineGetField[268] = (nint)(delegate*<ref int, ref int, ref int, ref object, Material, bool>)(&DestinationPow);
		EndOfLineGetField[269] = (nint)(delegate*<ref int, ref int, ref int, ref object, Material, bool>)(&IChannelSinkBaseAccountDomainAdminsSid);
		EndOfLineGetField[270] = (nint)(delegate*<ref int, ref int, ref int, ref object, Material, bool>)(&GetDeclaredMethodsIsLastFrameFromForeignExceptionStackTrace);
		EndOfLineGetField[271] = (nint)(delegate*<ref int, ref int, ref int, ref object, Material, bool>)(&IPropertyValueGREGORIANARABIC);
		EndOfLineGetField[272] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&SingleProducerSingleConsumerQueueReadDouble);
		EndOfLineGetField[273] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&WantsToListenGetObjectData);
		EndOfLineGetField[274] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&ChannelPrioritysetExclude);
		EndOfLineGetField[275] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&PARAMFLAGFOPTGetUniqueObjectForIUnknown);
		EndOfLineGetField[276] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&InternalElementTypeEgetUtcTicks);
		EndOfLineGetField[277] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&StartDTDSubsetgetMemberType);
		EndOfLineGetField[278] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&DTDSubsetGetCountSafe);
		EndOfLineGetField[279] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&BuiltinIncomingForestTrustBuildersSidgetCdfIdentity);
		EndOfLineGetField[280] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&ControlDomainPolicyGetComSlotForMethodInfo);
		EndOfLineGetField[281] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&AdjustSessionIdInternalHigh);
		EndOfLineGetField[282] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&EnumCategoryInstancesMaxGeneration);
		EndOfLineGetField[283] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&AppendStringEnumFields);
		EndOfLineGetField[284] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&RequiredBitTYPEFLAGFDISPATCHABLE);
		EndOfLineGetField[285] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&getSerializationFormatterGetEndComSlot);
		EndOfLineGetField[286] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&syskindHashProperty);
		EndOfLineGetField[287] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&GetPInvokeMapRegisterWellKnownServiceType);
		EndOfLineGetField[288] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&HasSameLocalValuesetwSession);
		EndOfLineGetField[289] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&GetFileNameMicrosoftTelemetry);
		EndOfLineGetField[290] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&IsHeldgetPreviousApplicationIdentity);
		EndOfLineGetField[291] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&TokenOriginGetFieldTypeAndNameFromXmlElement);
		EndOfLineGetField[292] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Renderer[], ref Renderer[], ref int, ref Renderer, ref IEnumerator<Material>, ref bool, GameObject, bool>)(&EncodeOIDReverse);
		EndOfLineGetField[293] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&mretValCapiNative);
		EndOfLineGetField[294] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&getHasInfoProcessorArchitecture);
		EndOfLineGetField[295] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&opEqualityClaimsIdentity);
		EndOfLineGetField[296] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&LargestWindowHeightGetCultures);
		EndOfLineGetField[297] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&CodeXmlNamespaceForClrTypeNamespaceGetTerrestrialBranch);
		EndOfLineGetField[298] = (nint)(delegate*<ref int, ref int, ref int, ref Bounds, ref Vector3, SkinnedMeshRenderer, void>)(&SafeWaitHandleEndOfStreamException);
		EndOfLineGetField[299] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&GetReaderCommonAdminTools);
		EndOfLineGetField[300] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&getHashSizeEndInvoke);
		EndOfLineGetField[301] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&valIRemotingFormatter);
		EndOfLineGetField[302] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&IntTypeInfoBuiltinPowerUsersSid);
		EndOfLineGetField[303] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&BeginReadInvalidOperationException);
		EndOfLineGetField[304] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&AdjustPrivilegesgetNamespaceName);
		EndOfLineGetField[305] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&AssemblyHashAlgorithmDigit);
		EndOfLineGetField[306] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&getComparerBuiltinPerformanceLoggingUsersSid);
		EndOfLineGetField[307] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&IsEmptyLdelemU);
		EndOfLineGetField[308] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&CurrentlyExecutingTaskCountUnregisterTrackingHandler);
		EndOfLineGetField[309] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&getCurrentgetApproximateSize);
		EndOfLineGetField[310] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&wFuncFlagsSpecifyKind);
		EndOfLineGetField[311] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&CreateCallContext);
		EndOfLineGetField[312] = (nint)(delegate*<ref int, ref int, ref int, ref Animator[], ref Animator[], ref int, ref Animator, ref Animation[], ref Animation[], ref Animation, GameObject, void>)(&ExceptionMessageKindObjectFlags);
		EndOfLineGetField[313] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&EventSourceIndexHasClaim);
		EndOfLineGetField[314] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&mreadOnlySystemTimeZonesgetNumberDecimalSeparator);
		EndOfLineGetField[315] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&ConsistencyGuaranteeAccessControlType);
		EndOfLineGetField[316] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&setAppDomainInitializergetGlobalResourceContextBestFitCultureInfo);
		EndOfLineGetField[317] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&ReadToEndAsyncdGetDeclaredField);
		EndOfLineGetField[318] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&ExportParametersTYPELIBATTR);
		EndOfLineGetField[319] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&DMBackgroundIntensity);
		EndOfLineGetField[320] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&getExceptionFallbacksetAllowMultiple);
		EndOfLineGetField[321] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref int, ref BindReferenceToAssemblygetItems, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&AcquireReturnXmlElementName);
		EndOfLineGetField[322] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&DividesetAll);
		EndOfLineGetField[323] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&ApplicationActivatorUrl);
		EndOfLineGetField[324] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&ContinuationWrapperThreadStaticAttribute);
		EndOfLineGetField[325] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&SetAsNULLIsEnabled);
		EndOfLineGetField[326] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&ReliabilityContractAttributeSetCustomAttribute);
		EndOfLineGetField[327] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&AllowParenthesisRunningContinuation);
		EndOfLineGetField[328] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)(&getIsJITTrackingEnabledFUNCPUREVIRTUAL);
		EndOfLineGetField[329] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)(&getNoAsyncCurrentCultureDynamicBase);
		EndOfLineGetField[330] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)(&IEnumDefinitionIdentityTaskWaitBehavior);
		EndOfLineGetField[331] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)(&setCultureNameSequentialLayout);
		EndOfLineGetField[332] = (nint)(delegate*<ref int, ref int, ref int, BindReferenceToAssemblygetItems, bool>)(&WrappersemaphoreLockTask);
		EndOfLineGetField[333] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&guidsetDelegate);
		EndOfLineGetField[334] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&GetDaylightChangesGetService);
		EndOfLineGetField[335] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&StringBuildergetCharCapacity);
		EndOfLineGetField[336] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&getStateIConnectionPoint);
		EndOfLineGetField[337] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&getPercentDecimalSeparatorgetFusionLog);
		EndOfLineGetField[338] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&getOptionalPermissionsSearchResultHandler);
		EndOfLineGetField[339] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&GuaranteeSizeConvOvfI);
		EndOfLineGetField[340] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&POLICYLOOKUPNAMESDateTimeTypeInfo);
		EndOfLineGetField[341] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, ref Texture, Material, string[], Texture>)(&getObjectFlagsDefaultString);
		EndOfLineGetField[342] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&SpinWaitGenericMethod);
		EndOfLineGetField[343] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&ContractVerificationAttributeFileImportPath);
		EndOfLineGetField[344] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&getIsNullsetAbbreviatedMonthGenitiveNames);
		EndOfLineGetField[345] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&CaseInsensitiveComparerArgumentOutOfRangeBiggerThanCollection);
		EndOfLineGetField[346] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&LogLevelSupportsInterface);
		EndOfLineGetField[347] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&ProcessSetLastWriteTimeUtc);
		EndOfLineGetField[348] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&getIsPropertySafeHeapHandleCache);
		EndOfLineGetField[349] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Color, string[], Color>)(&getDocumentTypegetMajorRevision);
		EndOfLineGetField[350] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&getTagsgetParamName);
		EndOfLineGetField[351] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&OnePARAMFLAGFOPT);
		EndOfLineGetField[352] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&getSaltArgArrayPlusOffTooSmall);
		EndOfLineGetField[353] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&MessageDictionarygetCharSet);
		EndOfLineGetField[354] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&BinaryReaderUCOMIEnumerable);
		EndOfLineGetField[355] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&getMinorRevisiongetFirstPermissionThatFailed);
		EndOfLineGetField[356] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&IIDENTITYAUTHORITYDOESDEFINITIONMATCHREFERENCEFLAGSHeaderName);
		EndOfLineGetField[357] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, float, string[], float>)(&CrossAppDomainStringGetTypeFromHandle);
		EndOfLineGetField[358] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&optionsNP);
		EndOfLineGetField[359] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&NullTypeInfoDigitFormat);
		EndOfLineGetField[360] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&UniqueNullSid);
		EndOfLineGetField[361] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&RuntimeVersionPublicOnly);
		EndOfLineGetField[362] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&CopyMonthGenitiveNames);
		EndOfLineGetField[363] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&GetExtensionStatusLevel);
		EndOfLineGetField[364] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&ObjectAuditRuleContextMarshalException);
		EndOfLineGetField[365] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&ToTupleDebuggingModes);
		EndOfLineGetField[366] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&TokenElevationTypeChangeId);
		EndOfLineGetField[367] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&BeginGetResponseUnicodeClass);
		EndOfLineGetField[368] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&KernelObjectgetSettings);
		EndOfLineGetField[369] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&LPWStrgetSkipVerification);
		EndOfLineGetField[370] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&NotSupportedSortedListNestedWriteTail);
		EndOfLineGetField[371] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&getIsSecurityCriticalOSDescription);
		EndOfLineGetField[372] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&EntryPointCommandLineFileDateBuffer);
		EndOfLineGetField[373] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref string, ref string[], ref int, ref string, ref string, ref object, ref Material, ref Exception, ref DefaultInterpolatedStringHandler, AssetBundle, STOREASSEMBLYFILEGF, void>)(&OnValueChangedgetBodyName);
		EndOfLineGetField[374] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getRegisteredHandlersEnumProperties);
		EndOfLineGetField[375] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&TypeDependencyAttributeAllowExponent);
		EndOfLineGetField[376] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&AbsentOriginSchemeVARDISPATCH);
		EndOfLineGetField[377] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&getObjectAceTypeThreadTransfer);
		EndOfLineGetField[378] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&VolumeSeparatorCharEndWrite);
		EndOfLineGetField[379] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&GetUserStoreForApplicationErrorWrapper);
		EndOfLineGetField[380] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&ILCallback);
		EndOfLineGetField[381] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&ContextIDNative);
		EndOfLineGetField[382] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref string, Material, string, void>)(&MessageSurrogateElementType);
		EndOfLineGetField[383] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&SwitchCMSTIMEUNITTYPEHOURS);
		EndOfLineGetField[384] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&DeserializeDate);
		EndOfLineGetField[385] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&ConsistencyGuaranteeTargetParameterCountException);
		EndOfLineGetField[386] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&RequestedExecutionLevelAssemblyReferenceDependentAssemblyFlags);
		EndOfLineGetField[387] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&GetTokenGetAssemblyName);
		EndOfLineGetField[388] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&SetPathListFromTicks);
		EndOfLineGetField[389] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&TimeOfDaygetCalendarType);
		EndOfLineGetField[390] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref StringBuilder, ref string, ref int, ref char, string, string>)(&IsolatedStorageSecurityOptionsPartialTrustVisibleAssemblies);
		EndOfLineGetField[391] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&ActivatedClientTypeEntryOff);
		EndOfLineGetField[392] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&GetMethodBodysetAppDomainManagerType);
		EndOfLineGetField[393] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&LastPrimitiveAllowOnlyFipsAlgorithms);
		EndOfLineGetField[394] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&UnspecifiedGetLongLength);
		EndOfLineGetField[395] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&getResourceTypeManifestResourcesDependencyCLRIReferenceImpl);
		EndOfLineGetField[396] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&FromCurrentSynchronizationContextCSharp);
		EndOfLineGetField[397] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&GetAllFuncCustDataNumberListCodes);
		EndOfLineGetField[398] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&SeekgetSkipVerification);
		EndOfLineGetField[399] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&AddOnLogSwitchLevelgetIsAttached);
		EndOfLineGetField[400] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&setEventHandleExceptionHandlingClauses);
		EndOfLineGetField[401] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&getMonitoringTotalAllocatedMemorySizeRuntimeFieldInfoStub);
		EndOfLineGetField[402] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref StringBuilder, ref int, ref int, ref string, ref object, string, string>)(&RevisionNumbergetXmlSegment);
		EndOfLineGetField[403] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&MaxValueRemoveEmptyEntries);
		EndOfLineGetField[404] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&getTransformNamesSilverlight);
		EndOfLineGetField[405] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&ComponentRelativePathNonUniqueAuthority);
		EndOfLineGetField[406] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&NetClientCharSize);
		EndOfLineGetField[407] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&FAggregatableGetCreationTimeUtc);
		EndOfLineGetField[408] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&getSupportsDaylightSavingTimeDictionaryKeyEnumerator);
		EndOfLineGetField[409] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&YBLOB);
		EndOfLineGetField[410] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&FileLocationVisualizerTypeName);
		EndOfLineGetField[411] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&AssemblyConfigurationAttributegetCLRSurrogateSection);
		EndOfLineGetField[412] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&CheckedOneWayWorldAuthority);
		EndOfLineGetField[413] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&TraceSynchronousWorkCompletionPARAMFLAGFRETVAL);
		EndOfLineGetField[414] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&getParentWindowHandleCombine);
		EndOfLineGetField[415] = (nint)(delegate*<ref int, ref int, ref int, ref List<getEncodedEnumTypeWaitCallback>, ref Renderer[], ref Renderer[], ref int, ref Renderer, Transform, List<getEncodedEnumTypeWaitCallback>>)(&getDomainPolicygetCharUnknownLow);
		EndOfLineGetField[416] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&CurrentIntoBufferDateEnd);
		EndOfLineGetField[417] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&WindowsRuntimeMarshalOption);
		EndOfLineGetField[418] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&charPosGetPInvokeMap);
		EndOfLineGetField[419] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&MemberListTypesetAsUint);
		EndOfLineGetField[420] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&IClrStrongNameIdentification);
		EndOfLineGetField[421] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&EnumIntTypeInfoIsEqualDomainSid);
		EndOfLineGetField[422] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&LunisolarCalendarGetHostEnumerator);
		EndOfLineGetField[423] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&ListBuilderShortInlineR);
		EndOfLineGetField[424] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&GetUnmanagedTypeFrameworkName);
		EndOfLineGetField[425] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&SafeHeapHandleCacheKeySpec);
		EndOfLineGetField[426] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<getEncodedEnumTypeWaitCallback>.Enumerator, ref getEncodedEnumTypeWaitCallback, List<getEncodedEnumTypeWaitCallback>, bool, void>)(&PathTooLongExceptionOffsetToStringData);
		EndOfLineGetField[427] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&FrameworkDescriptionGenericTypeParameterBuilder);
		EndOfLineGetField[428] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&StateManagerRunningStateEncoderNLS);
		EndOfLineGetField[429] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&AddOtherMethodIsMethodDef);
		EndOfLineGetField[430] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&EventSourceAttributeChangePermissions);
		EndOfLineGetField[431] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&UpgraderangeSize);
		EndOfLineGetField[432] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&getMajorgetCurrencyNativeName);
		EndOfLineGetField[433] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&ToBaseCharArrayBind);
		EndOfLineGetField[434] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&opDivisiongetDefaultAlias);
		EndOfLineGetField[435] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&IsCompatibilitySwitchSetHash);
		EndOfLineGetField[436] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&TraceSynchronousWorkStringResultHandler);
		EndOfLineGetField[437] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&ParallelGetRuntimeProperty);
		EndOfLineGetField[438] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&StackOverflowExceptionTYPEFLAGS);
		EndOfLineGetField[439] = (nint)(delegate*<ref int, ref int, ref int, ref Renderer[], ref int, ref Renderer, ref Material[], ref object, ref int, ref Material, ref DefaultInterpolatedStringHandler, Renderer[], void>)(&cbAlignmentsetText);
		EndOfLineGetField[440] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Texture, Material, string>)(&ToArrayAllFiles);
		EndOfLineGetField[441] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Texture, Material, string>)(&EnumNestedTypesTypeLibFuncAttribute);
		EndOfLineGetField[442] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Texture, Material, string>)(&OrdinalComparergetSortableDateTimePattern);
		EndOfLineGetField[443] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&DescriptionGetXmlTypeForInteropType);
		EndOfLineGetField[444] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&GetTypeInfoGetTypeComp);
		EndOfLineGetField[445] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&NativeExceptionMissingManifestResourceException);
		EndOfLineGetField[446] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&MetaGetDoubleArray);
		EndOfLineGetField[447] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&STAGetOrAdd);
		EndOfLineGetField[448] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&IsNullTokengetManifestModule);
		EndOfLineGetField[449] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&LockCookieImpersonationLevel);
		EndOfLineGetField[450] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&ByteAssemblyKeyFileAttribute);
		EndOfLineGetField[451] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&SafeLsaReturnBufferHandleLabel);
		EndOfLineGetField[452] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, Texture, string[], void>)(&UnhandledExceptionEventArgsCharEnumerator);
		EndOfLineGetField[453] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&UpdateTimeOutgetEventHandle);
		EndOfLineGetField[454] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&getPssKeyContainerPermissionAccessEntryEnumerator);
		EndOfLineGetField[455] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&VolumeDownGetUnderlyingType);
		EndOfLineGetField[456] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&errgetCurrencyNegativePattern);
		EndOfLineGetField[457] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&GetLowerBoundlist);
		EndOfLineGetField[458] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&SetCompatibilitySwitchesgetMilliseconds);
		EndOfLineGetField[459] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&IntPtrArrayTypeInfoGetCultureInfo);
		EndOfLineGetField[460] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&setPositiveSignFullTrustZoneMyComputer);
		EndOfLineGetField[461] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], Color, void>)(&CLAIMVALUESATTRIBUTEVgetMinimumRequiredVersion);
		EndOfLineGetField[462] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&FLicensedgetWrite);
		EndOfLineGetField[463] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&MulticastNotSupportedExceptionVariantBool);
		EndOfLineGetField[464] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&TokenVirtualizationAllowedNullInput);
		EndOfLineGetField[465] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&KeyedHashAlgorithmcbSize);
		EndOfLineGetField[466] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&SpacingCombiningMarkExecuteWorkItem);
		EndOfLineGetField[467] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&getKeyContainerNameIStore);
		EndOfLineGetField[468] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&setSaltIncreaseQuota);
		EndOfLineGetField[469] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&IsCaseInsensitiveBitArrayEnumeratorSimple);
		EndOfLineGetField[470] = (nint)(delegate*<ref int, ref int, ref int, ref string[], ref int, ref string, Material, string[], float, void>)(&IReadOnlyDictionaryToIMapViewAdapterObjectUser);
		EndOfLineGetField[471] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&MinorVersionIsClrTypeNamespace);
		EndOfLineGetField[472] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&SoapParameterAttributeFCanCreate);
		EndOfLineGetField[473] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&CurrencyPositivePatternAddString);
		EndOfLineGetField[474] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&FUNCDESCComparer);
		EndOfLineGetField[475] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&MonthNamesIsRightToLeft);
		EndOfLineGetField[476] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&setDisallowApplicationBaseProbingPacket);
		EndOfLineGetField[477] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&LeftAltPressedSerializationObjectManager);
		EndOfLineGetField[478] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&FileStatusFlagssetPrimaryIdentitySelector);
		EndOfLineGetField[479] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&getWaitHandleFindName);
		EndOfLineGetField[480] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&StreamTokenReaderCompatibilitySwitch);
		EndOfLineGetField[481] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&ResolverRoleClaimProvider);
		EndOfLineGetField[482] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&ArgumentOutOfRangeInvalidThresholdSetFlags);
		EndOfLineGetField[483] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&MetadataSectionDependentOSDataNativeRegisterRegister);
		EndOfLineGetField[484] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&TanTypeNameConverter);
		EndOfLineGetField[485] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&getEmbeddedCustomMarshaler);
		EndOfLineGetField[486] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&ShouldExitCurrentIterationUnsafeQueueNativeOverlapped);
		EndOfLineGetField[487] = (nint)(delegate*<ref int, ref int, ref int, ref Vector2, ref Vector2, ref bool, ref string[], ref int, ref string, ref string, Material, Material, string[], void>)(&processorCountMvidValueSize);
		EndOfLineGetField[488] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&BackgroundYellowModuleHandle);
		EndOfLineGetField[489] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&SynchronousAsyncResultfAnonymousType);
		EndOfLineGetField[490] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&IBindableIterableOrIIterableProgramFilesX);
		EndOfLineGetField[491] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&NodeEnumeratorDISPPARAMS);
		EndOfLineGetField[492] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&TypeConstructorNamegetAsError);
		EndOfLineGetField[493] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&BaseChannelWithPropertiessetControlAppDomain);
		EndOfLineGetField[494] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&ParameterAttributesgetIsNotSerialized);
		EndOfLineGetField[495] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&WriteIListWrapper);
		EndOfLineGetField[496] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&getEnvoySinksgetNextChannelSink);
		EndOfLineGetField[497] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<BindReferenceToAssemblygetItems>.Enumerator, ref BindReferenceToAssemblygetItems, ref bool, Transform, bool>)(&UnknowngetTrackResurrection);
		EndOfLineGetField[498] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&MediaStopCanSkipCSEvaluation);
		EndOfLineGetField[499] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&EnumInTypeFixedCountFlag);
		EndOfLineGetField[500] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&BinaryConverterNative);
		EndOfLineGetField[501] = (nint)(delegate*<ref int, ref int, ref int, ref int, void>)(&ITypeCompgetAttributeType);
		EndOfLineGetField[502] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&setDateTimeFormatgetIsSet);
		EndOfLineGetField[503] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&AlreadyInstalledEnforceJapaneseEraYearRanges);
		EndOfLineGetField[504] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&IsObjectOutOfContextRequestMinimum);
		EndOfLineGetField[505] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&IChannelDataStoreTypeAccessException);
		EndOfLineGetField[506] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&ConcurrentQueueIsPrefix);
		EndOfLineGetField[507] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&UCOMIStreamInterfaceType);
		EndOfLineGetField[508] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&EvidenceTypeGeneratedPrepareConstrainedRegions);
		EndOfLineGetField[509] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&getIdentitygetOrder);
		EndOfLineGetField[510] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&IDeferredDisposableTokenPrimaryGroup);
		EndOfLineGetField[511] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref BindReferenceToAssemblygetItems, ref Exception, ref object, int, void>)(&IntPtrgetAsyncDelegate);
		EndOfLineGetField[512] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&UCOMIEnumStringIHashCodeProvider);
		EndOfLineGetField[513] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&NonBlockingbody);
		EndOfLineGetField[514] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&DidNotExistRevertPermitOnly);
		EndOfLineGetField[515] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&CrossProcessLineNo);
		EndOfLineGetField[516] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&GetStubDataTplEtwProvider);
		EndOfLineGetField[517] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&UnmgdSecurityPermission);
		EndOfLineGetField[518] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&PortablePdbWaiting);
		EndOfLineGetField[519] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&DebuggerTypeProxyAttributeRemoteShutdown);
		EndOfLineGetField[520] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&AddAssemblyEvidenceStubHelpers);
		EndOfLineGetField[521] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&GetDisplayNameBodyEnd);
		EndOfLineGetField[522] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref HashSet<int>, ref List<Material>.Enumerator, ref Material, ref int, List<Material>, void>)(&GetServiceEnsureCurrentThreadHasQueue);
		EndOfLineGetField[523] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&BCLDebuggetIsSystemAclCanonical);
		EndOfLineGetField[524] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&BaseConfigHandlerSort);
		EndOfLineGetField[525] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&Converterencoding);
		EndOfLineGetField[526] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&PopipoprCachePath);
		EndOfLineGetField[527] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&WriteAsyncgetInheritedObjectType);
		EndOfLineGetField[528] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&SEPSecondSuffComDefaultInterfaceAttribute);
		EndOfLineGetField[529] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&getExtensionLegalBlockSizes);
		EndOfLineGetField[530] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&DigestValueHasCustomAttribute);
		EndOfLineGetField[531] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&VTSTORAGESecureStringToGlobalAllocAnsi);
		EndOfLineGetField[532] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref Transform, Transform, string, Transform>)(&SecurityBindingRedirectsPARAMDESC);
		EndOfLineGetField[533] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&nextWaitHandleExtensions);
		EndOfLineGetField[534] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&CLAIMSECURITYATTRIBUTEOCTETSTRINGVALUEgetHasCurrent);
		EndOfLineGetField[535] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&NegativeSignCheckSubTreeReadPermission);
		EndOfLineGetField[536] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&ValueAtReturnMinutes);
		EndOfLineGetField[537] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&WantsToListenDelegation);
		EndOfLineGetField[538] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&RecycleGetCreationTimeUtc);
		EndOfLineGetField[539] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&getErrorsUCOMIReflect);
		EndOfLineGetField[540] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&ResolversetJustification);
		EndOfLineGetField[541] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&getMDNested);
		EndOfLineGetField[542] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&getPrioritySetParent);
		EndOfLineGetField[543] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&getLocalSignatureMetadataTokenIFieldInfo);
		EndOfLineGetField[544] = (nint)(delegate*<ref int, ref int, ref int, ref Transform[], ref Transform[], ref int, ref Transform, Transform, string, Transform>)(&GetArrayFilterNameIgnoreCase);
		EndOfLineGetField[545] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&InternalSTGetUserStore);
		EndOfLineGetField[546] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&DateTimeTokenFilterTypeName);
		EndOfLineGetField[547] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&getAttributeStringgetSkipVerificationInFullTrust);
		EndOfLineGetField[548] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&GetTypeTokenIsNaN);
		EndOfLineGetField[549] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&AutoResetEventResourceManagerFoundResourceSetInCache);
		EndOfLineGetField[550] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref string, ref Transform, Transform, string>)(&setSelfAffectingThreadingIMPLTYPEFLAGS);
		EndOfLineGetField[551] = (nint)(delegate*<ref int, ref int, ref int, ref object, string, void>)(&DecimalContainsNonCodeAccessPermissions);
		EndOfLineGetField[552] = (nint)(delegate*<ref int, ref int, ref int, ref object, string, void>)(&ReadAllBytesIsControl);
		EndOfLineGetField[553] = (nint)(delegate*<ref int, ref int, ref int, ref object, string, void>)(&AuthenticationTypegetReturnType);
		EndOfLineGetField[554] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref object, void>)(&EndfilterPinvokeOLE);
	}
}
