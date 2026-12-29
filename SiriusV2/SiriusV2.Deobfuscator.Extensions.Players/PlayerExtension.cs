using System;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Buffs;
using Il2CppGameModes.GameplayMode.Players;
using Il2CppGameModes.LobbyMode.LobbyCharacters;
using Il2CppHoloNetwork;
using SiriusV2.Deobfuscator.Extensions.Network;
using SiriusV2.Deobfuscator.Extensions.Other;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Deobfuscator.Extensions.Players;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class PlayerExtension
{
	private static IntPtr[] InternalStoreCharArrayTypeInfo;

	private static string ImpersonationLevelsetAllFiles(ref int P_0, ref int P_1, ref int P_2, Player P_3)
	{
		string result = P_3.field_Private_ObjectPublicObInObBoPlObBoAc1StUnique_0.field_Public_ValueTypePublicSealedObBy_sVoStVoByVoUnique_0.Decrypt();
		P_1 = 0;
		return result;
	}

	public unsafe static bool IsNeighbor(this Player player)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		bool result = default;
		int num3 = default;
		object obj = default;
		while (num2 != 4)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, Player, bool>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, ref obj, player);
		}
		num2 = 0;
		return result;
	}

	public unsafe static void SetName(this Player player, string name)
	{
		int num = 10;
		int num2 = 10;
		num2 = 10;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, string, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, name);
		}
		num2 = 10;
	}

	public unsafe static void Emote(this Player player, EnumPublicSealedvaNOHEBLKEBLHENEQUHEUnique emote)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaNOHEBLKEBLHENEQUHEUnique, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, emote);
		}
		num2 = 5;
	}

	public unsafe static ObjectPublicObInObBoPlObBoAc1StUnique GetPlayerInfo(this Player player)
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		ObjectPublicObInObBoPlObBoAc1StUnique result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Player, ObjectPublicObInObBoPlObBoAc1StUnique>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player);
		}
		num2 = 9;
		return result;
	}

	private static ObjectPublicObInObBoPlObBoAc1StUnique getDeclaredMethodsgetIsLayoutSequential(ref int P_0, ref int P_1, ref int P_2, Player P_3)
	{
		ObjectPublicObInObBoPlObBoAc1StUnique result = P_3.Method_Public_get_ObjectPublicObInObBoPlObBoAc1StUnique_0().Method_Public_ObjectPublicObInObBoPlObBoAc1StUnique_PDM_0();
		P_1 = 0;
		return result;
	}

	private static bool CanSkipCSEvaluationBinaryCrossAppDomainAssembly(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Player P_4)
	{
		P_1 = 4;
		return false;
	}

	public unsafe static void Buff(this Player player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique buff)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, buff);
		}
		num2 = 7;
	}

	public unsafe static void Animate(this Player player, EnumPublicSealedvaNONECHNEMACHPENEHIUnique animation)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaNONECHNEMACHPENEHIUnique, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, animation);
		}
		num2 = 3;
	}

	private static void getIsAnonymousMachinePolicyLevel(ref int P_0, ref int P_1, ref int P_2, Player P_3, EnumPublicSealedvaNONECHNEMACHPENEHIUnique P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		((HoloNetBehavior)P_3).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)new Object2Public65ObVo65Ob65Ob65Ob65Unique
		{
			field_Public_EnumPublicSealedvaNONECHNEMACHPENEHIUnique_0 = P_4
		});
		P_1 = 0;
	}

	public unsafe static void Teleport(this Player player, Vector3 position)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int num = 6;
		int num2 = 6;
		num2 = 6;
		int num3 = default;
		Object2PublicVeQuObVeQuObVoVeQuObUnique val = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Object2PublicVeQuObVeQuObVoVeQuObUnique, Vector3, Player, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, ref val, position, player);
		}
		num2 = 6;
	}

	private static void AutoResetCMSSECTIONENTRYIDMETADATA(ref int P_0, ref int P_1, ref int P_2, Player P_3, EnumPublicSealedvaNOHEBLKEBLHENEQUHEUnique P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		((HoloNetBehavior)P_3).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)Object2PublicObSiObUnique.Method_Public_Static_Object2PublicObSiObUnique_EnumPublicSealedvaNOHEBLKEBLHENEQUHEUnique_Single_EnumPublicSealedvaRAIN3vUnique_PDM_0(P_4, 2f, (EnumPublicSealedvaRAIN3vUnique)0));
		P_1 = 0;
	}

	private static string UsageAllowedSpinCount(ref int P_0, ref int P_1, ref int P_2, Player P_3)
	{
		string result = P_3.field_Private_ObjectPublicObInObBoPlObBoAc1StUnique_0.field_Public_ValueTypePublicSealedObBy_sVoStVoByVoUnique_2.Decrypt();
		P_1 = 0;
		return result;
	}

	public unsafe static void RefreshName(this LobbyCharacter character)
	{
		int num = 11;
		int num2 = 11;
		num2 = 11;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, LobbyCharacter, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, character);
		}
		num2 = 11;
	}

	private static void SByteArrayTypeInfoTypeFilter(ref int P_0, ref int P_1, ref int P_2, Player P_3, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_001d: Expected Obj, but got Unknown
		((HoloNetBehavior)P_3).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)new Object2PublicInObUnique
		{
			field_Public_Int32_0 = (int)P_4
		});
		P_1 = 0;
	}

	private static void AuthenticationMethodTransportHeaders(ref int P_0, ref int P_1, ref int P_2, Player P_3, string P_4)
	{
		P_3.field_Private_ObjectPublicObInObBoPlObBoAc1StUnique_0.field_Public_ValueTypePublicSealedObBy_sVoStVoByVoUnique_2 = P_4.Encrypt();
		P_1 = 0;
	}

	private static void getPartialTrustVisibleAssembliesUnix(ref int P_0, ref int P_1, ref int P_2, LobbyCharacter P_3)
	{
		P_3.Method_Public_Void_PDM_0();
		P_1 = 0;
	}

	private unsafe static bool ContingentPropertiesGetVarCustData(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Player P_4)
	{
		string text = P_4.field_Private_ObjectPublicObTeInLiTe1ChAcLi1Unique_0.Method_Public_String_0();
		object obj;
		object value = (obj = new char[3]);
		P_3 = obj;
		((short[])P_3)[0] = 75;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref CaselessMatchingGetDeclaredNestedType.CloneSyncTextReader))[1] ^ 0xFC);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CaselessMatchingGetDeclaredNestedType.CloneSyncTextReader))[2] ^ 0xEF);
		int num = ((!(text != new string((char[]?)value))) ? 1 : 0) * 1 + 1;
		P_0 = num;
		bool result = default;
		return result;
	}

	public unsafe static void Emote(this Player player, string emote)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, string, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, emote);
		}
		num2 = 4;
	}

	private static void AppendChargetElementType(ref int P_0, ref int P_1, ref int P_2, ref Object2PublicVeQuObVeQuObVoVeQuObUnique P_3, Vector3 P_4, Player P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		Object2PublicVeQuObVeQuObVoVeQuObUnique val = new Object2PublicVeQuObVeQuObVoVeQuObUnique();
		P_3 = val;
		P_3.field_Public_Vector3_0 = P_4;
		((HoloNetBehavior)P_5.Method_Public_get_Actor_0()).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)P_3);
		P_1 = 0;
	}

	public unsafe static string GetPlayerName(this Player player)
	{
		int num = 12;
		int num2 = 12;
		num2 = 12;
		string result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Player, string>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player);
		}
		num2 = 12;
		return result;
	}

	private static void DynamicPartitionEnumeratorForIndexRangeAbstractNotEnoughMemory(ref int P_0, ref int P_1, ref int P_2, Player P_3, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0022: Expected Obj, but got Unknown
		((HoloNetBehavior)P_3).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)new Object2PublicSeUnique
		{
			field_Public_SerializableBuff_0 = new SerializableBuff(P_4)
		});
		P_1 = 0;
	}

	public unsafe static string GetPlayerID(this Player player)
	{
		int num = 13;
		int num2 = 13;
		num2 = 13;
		string result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Player, string>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player);
		}
		num2 = 13;
		return result;
	}

	private static void ManifestRunnerMixed(ref int P_0, ref int P_1, ref int P_2, Player P_3, string P_4)
	{
		((HoloNetBehavior)P_3).Method_Public_Virtual_Final_New_get_HoloNetObject_0().SendHoloMessage((Object1PublicObBoObUnique)(object)Object2PublicStObVoStObStObStObSt0.Method_Public_Static_Object2PublicStObVoStObStObStObSt0_String_PDM_0(P_4));
		P_1 = 0;
	}

	public unsafe static void DeBuff(this Player player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique buff)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 8;
		int num2 = 8;
		num2 = 8;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique, void>)InternalStoreCharArrayTypeInfo[num])(ref num, ref num2, ref num3, player, buff);
		}
		num2 = 8;
	}

	private static bool TXNDomainIdentity(ref int P_0, ref int P_1, ref int P_2, ref object P_3, Player P_4)
	{
		P_1 = 4;
		return true;
	}

	static PlayerExtension()
	{
		GetMillisecond();
	}

	private unsafe static void GetMillisecond()
	{
		InternalStoreCharArrayTypeInfo = new IntPtr[14];
		InternalStoreCharArrayTypeInfo[0] = (nint)(delegate*<ref int, ref int, ref int, ref object, Player, bool>)(&ContingentPropertiesGetVarCustData);
		InternalStoreCharArrayTypeInfo[1] = (nint)(delegate*<ref int, ref int, ref int, ref object, Player, bool>)(&TXNDomainIdentity);
		InternalStoreCharArrayTypeInfo[2] = (nint)(delegate*<ref int, ref int, ref int, ref object, Player, bool>)(&CanSkipCSEvaluationBinaryCrossAppDomainAssembly);
		InternalStoreCharArrayTypeInfo[3] = (nint)(delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaNONECHNEMACHPENEHIUnique, void>)(&getIsAnonymousMachinePolicyLevel);
		InternalStoreCharArrayTypeInfo[4] = (nint)(delegate*<ref int, ref int, ref int, Player, string, void>)(&ManifestRunnerMixed);
		InternalStoreCharArrayTypeInfo[5] = (nint)(delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaNOHEBLKEBLHENEQUHEUnique, void>)(&AutoResetCMSSECTIONENTRYIDMETADATA);
		InternalStoreCharArrayTypeInfo[6] = (nint)(delegate*<ref int, ref int, ref int, ref Object2PublicVeQuObVeQuObVoVeQuObUnique, Vector3, Player, void>)(&AppendChargetElementType);
		InternalStoreCharArrayTypeInfo[7] = (nint)(delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique, void>)(&DynamicPartitionEnumeratorForIndexRangeAbstractNotEnoughMemory);
		InternalStoreCharArrayTypeInfo[8] = (nint)(delegate*<ref int, ref int, ref int, Player, EnumPublicSealedvaSTCAGLCADITODIKNSLUnique, void>)(&SByteArrayTypeInfoTypeFilter);
		InternalStoreCharArrayTypeInfo[9] = (nint)(delegate*<ref int, ref int, ref int, Player, ObjectPublicObInObBoPlObBoAc1StUnique>)(&getDeclaredMethodsgetIsLayoutSequential);
		InternalStoreCharArrayTypeInfo[10] = (nint)(delegate*<ref int, ref int, ref int, Player, string, void>)(&AuthenticationMethodTransportHeaders);
		InternalStoreCharArrayTypeInfo[11] = (nint)(delegate*<ref int, ref int, ref int, LobbyCharacter, void>)(&getPartialTrustVisibleAssembliesUnix);
		InternalStoreCharArrayTypeInfo[12] = (nint)(delegate*<ref int, ref int, ref int, Player, string>)(&UsageAllowedSpinCount);
		InternalStoreCharArrayTypeInfo[13] = (nint)(delegate*<ref int, ref int, ref int, Player, string>)(&ImpersonationLevelsetAllFiles);
	}
}
