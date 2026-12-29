using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Cameras;
using Il2CppGameModes.GameplayMode.Players;
using MelonLoader;
using SiriusV2.Events.Impl.Game.Player.RuntimeTypeHandleInit;
using SiriusV2.Functions.Match;
using SiriusV2.Functions.Movement;
using SiriusV2.Functions.World;
using SiriusV2.Functions.World.Chams;
using SiriusV2.Functions.World.ESP;
using SiriusV2.Imports;
using SiriusV2.Spawner;
using SiriusV2.Utils.Messages;
using SiriusV2.Utils.Other;
using UnityEngine;

namespace SiriusV2.Functions;

public class InGame
{
	public static bool Flag;

	private static bool removeEventCommandExecutedTerminalServerSid;

	private static IntPtr[] UIPermissionWindowOverideEventProvider;

	private static void IsInvalidNumberIsEnumDefined(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MyBuffs.UpdateMyBuffs();
		removeEventCommandExecutedTerminalServerSid = true;
		P_0 = 64;
	}

	private static void getWindowLeftGetMonthName(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((int)P_3 != 0) ? 1 : 0) * 1 + 45;
		P_0 = num;
	}

	private static void StoreCategoryInstanceEnumerationIsThreadOwnerTrackingEnabled(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		CGUI.SetFlyEnabled(!CGUI.IsFlyEnabled());
		int num = ((!Input.GetKeyDown(P_4)) ? 1 : 0) * 3 + 48;
		P_0 = num;
	}

	private static void LocalPopgetIsParamDef(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MessageUtils.CreateEndMatchMessage((EnumPublicSealedvaALBATIQU5vUnique)2);
		int num = ((!CGUI.IsQuestionPressed()) ? 1 : 0) * 1 + 74;
		P_0 = num;
	}

	private static void setHashValuesetCurrentUICulture(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		KeyCode val = UnmanagedUtils.ConvertImGuiKeyToKeyCode(P_4);
		P_5 = val;
		int num = (((int)P_5 == 0) ? 1 : 0) * 3 + 5;
		P_0 = num;
	}

	private static void XmlNsForClrTypeHMACSHA(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		PlayerESP.DisablePlayerESP();
		int num = ((!CGUI.IsBulletTracerEnabled()) ? 1 : 0) * 1 + 34;
		P_0 = num;
	}

	private static void LocalAuthorityBrfalse(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		KeyChams.EnableKeyChams();
		P_0 = 20;
	}

	public unsafe InGame()
	{
		int num = 81;
		int num2 = 81;
		num2 = 81;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, InGame, void>)UIPermissionWindowOverideEventProvider[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 81;
	}

	private static void YieldAwaiterDeconstruct(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsFlyEnabled()) ? 1 : 0) * 3 + 52;
		P_0 = num;
	}

	private static void CompactingFullTrustZoneUntrusted(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsQuestionPressed()) ? 1 : 0) * 1 + 74;
		P_0 = num;
	}

	private static void BlockLongPathsInternalRM(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void OutTypeChainFlagAdvise(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!Input.GetKeyDown(P_4)) ? 1 : 0) * 3 + 48;
		P_0 = num;
	}

	private static void ClassPropertyWriterreadPos(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		int num = ((SpawnerManager.Items != null) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	public unsafe static void OnGUI()
	{
		int num = 11;
		int num2 = 11;
		num2 = 11;
		int num3 = default;
		object obj = default;
		float num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ref float, void>)UIPermissionWindowOverideEventProvider[num])(ref num, ref num2, ref num3, ref obj, ref num4);
		}
		num2 = 11;
	}

	private static void StindIEraToken(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		ChinaHat.EnableChinaHat();
		P_0 = 27;
	}

	private static void setUseAttributegetMemberName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsChinaHatEnabled()) ? 1 : 0) * 1 + 25;
		P_0 = num;
	}

	private static void setWindowHeightCanon(ref int P_0, ref int P_1, ref int P_2, InGame P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void CRMkeysFaultSetSignature(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsKeyChamsEnabled()) ? 1 : 0) * 1 + 18;
		P_0 = num;
	}

	private static void XmlNsForClrTypeWithAssemblyIsFromThisProcess(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsCustomFOVEnabled()) ? 1 : 0) * 3 + 21;
		P_0 = num;
	}

	public unsafe static void OnLateUpdate()
	{
		int num = 76;
		int num2 = 76;
		num2 = 76;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)UIPermissionWindowOverideEventProvider[num])(ref num, ref num2, ref num3);
		}
		num2 = 76;
	}

	private static void AssemblyReferenceDependentAssemblySizegetDeploymentProviderCodebase(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		NInameFromMinutes.getSecurityIdentifierDisableActivateAsActivator();
		int num = ((!CGUI.IsPlayerESPEnabled()) ? 1 : 0) * 1 + 31;
		P_0 = num;
	}

	private static void getControlFlagsRemoveAt(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		ForceEvent.OnUpdate();
		P_1 = 0;
	}

	private static void PulseAllCodeGroup(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		int num = ((P_3 < SpawnerManager.Items.Count) ? 1 : 0) * -7 + 10;
		P_0 = num;
	}

	private static void FaultStoreOperationSetCanonicalizationContext(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsViewModelEnabled()) ? 1 : 0) * 1 + 40;
		P_0 = num;
	}

	private unsafe static void SelectNewObjectTRACEPROVIDERINSTANCEINFO(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		P_5.enabled = false;
		Transform transform = ((Component)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().Method_Public_get_Actor_0()).transform;
		Vector3 position = transform.position;
		Vector3 forward = ((Component)Camera.main).transform.forward;
		object obj;
		object value = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[0] ^ 0x3A);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[1] ^ 0x82);
		((short[])P_6)[2] = 114;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[3] ^ 0xD0);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[4] ^ 0x9D);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[5] ^ 0x4A);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[6] ^ 0x19);
		((short[])P_6)[7] = 108;
		Vector3 val = forward * Input.GetAxisRaw(new string((char[]?)value));
		Vector3 right = ((Component)Camera.main).transform.right;
		object value2 = (obj = new char[10]);
		P_6 = obj;
		((short[])P_6)[0] = 72;
		((short[])P_6)[1] = 111;
		((short[])P_6)[2] = 114;
		((short[])P_6)[3] = 105;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[4] ^ 0x67);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[5] ^ 0x80);
		((short[])P_6)[6] = 110;
		((short[])P_6)[7] = 116;
		((short[])P_6)[8] = 97;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[9] ^ 0xAE);
		Vector3 val2 = val + right * Input.GetAxisRaw(new string((char[]?)value2));
		P_7 = val2;
		transform.position = position + P_7.normalized * (float)CGUI.GetFlySpeed() * Time.deltaTime;
		P_0 = 57;
	}

	private static void BrtrueExactBinding(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		PlayerChams.DisableChams();
		int num = ((!CGUI.IsKeyChamsEnabled()) ? 1 : 0) * 1 + 18;
		P_0 = num;
	}

	private static void HostEvidenceGetResourceSet(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		P_6.Spawn();
		int num = P_3 + 1;
		P_3 = num;
		int num2 = ((P_3 < SpawnerManager.Items.Count) ? 1 : 0) * -7 + 10;
		P_0 = num2;
	}

	private static void StoreTransactionDefaultInterfaceAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		KeyChams.DisableKeyChams();
		int num = ((!CGUI.IsCustomFOVEnabled()) ? 1 : 0) * 3 + 21;
		P_0 = num;
	}

	private static void GetReturnValueChannelSinkChain(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsPlayerChamsEnabled()) ? 1 : 0) * 1 + 15;
		P_0 = num;
	}

	private static void DecoderReplacementFallbackBufferParse(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		GameCamera.instance.Method_Public_Virtual_Final_New_get_Camera_0().fieldOfView = CGUI.GetFOVValue();
		int num = ((!CGUI.IsChinaHatEnabled()) ? 1 : 0) * 1 + 25;
		P_0 = num;
	}

	private static void ContainerInheritgetSecurityIdentifier(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		RiflePatcher.EnableRiflePatcher();
		P_0 = 67;
	}

	private static void HasFlagIMPALWAYSFLOW(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MyBuffs.DisableAllBuffs();
		removeEventCommandExecutedTerminalServerSid = false;
		int num = ((!CGUI.IsRiflePatcherEnabled()) ? 1 : 0) * 1 + 65;
		P_0 = num;
	}

	private static void setAllFilesOSVERSIONINFO(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsKidsWinPressed()) ? 1 : 0) * 1 + 68;
		P_0 = num;
	}

	private static void LSAOBJECTATTRIBUTESDetermineApplicationTrust(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		ViewModel.Disable();
		ViewModel.SetPosition(CGUI.GetViewModelOffsetX(), CGUI.GetViewModelOffsetY(), CGUI.GetViewModelOffsetZ());
		ViewModel.Update();
		P_1 = 0;
	}

	private static void GenericCLAIMSECURITYATTRIBUTEV(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		BulletTracer.EnableBulletTracer();
		P_0 = 36;
	}

	private static void getSecurityRuleSetCreateFromBinaryForm(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		CustomActorModel.DisableCustomActorModel();
		int num = ((!CGUI.IsViewModelEnabled()) ? 1 : 0) * 1 + 40;
		P_0 = num;
	}

	private static void DeclaredMethodsDisable(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		ViewModel.SetPosition(CGUI.GetViewModelOffsetX(), CGUI.GetViewModelOffsetY(), CGUI.GetViewModelOffsetZ());
		ViewModel.Update();
		P_1 = 0;
	}

	private static void getCookiegetIsProperty(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		P_1 = 11;
	}

	private static void GetErrorDetailsgetSynchronizationContextNoFlow(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		P_1 = 0;
	}

	private static void BigEndianUnicodeCreateDomain(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsRiflePatcherEnabled()) ? 1 : 0) * 1 + 65;
		P_0 = num;
	}

	private static void setCurrentUICultureRuntimeClass(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsMyBuffsEnabled()) ? 1 : 0) * 1 + 61;
		P_0 = num;
	}

	private static void TokenizerModeASCII(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsPlayerESPEnabled()) ? 1 : 0) * 1 + 31;
		P_0 = num;
	}

	private static void NotHebrewDigitIIDIDefinitionIdentity(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		CustomWorld.ApplyOldValues();
		int num = ((!CGUI.IsPlayerChamsEnabled()) ? 1 : 0) * 1 + 15;
		P_0 = num;
	}

	private static void CategoryMembershipDataDescriptionControlPolicy(ref int P_0, ref int P_1, ref int P_2)
	{
		GameCamera.instance.Method_Public_Virtual_Final_New_get_Camera_0().fieldOfView = CGUI.GetFOVValue();
		P_1 = 0;
	}

	private static void GCHandleMbcsString(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		ChinaHat.DisableChinaHat();
		int num = ((!CGUI.IsJumpCirclesEnabled()) ? 1 : 0) * 1 + 28;
		P_0 = num;
	}

	private static void IdentifierPrivateUse(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		SpawnableItem spawnableItem = SpawnerManager.Get(P_3);
		P_6 = spawnableItem;
		int num = ((P_6 == null) ? 1 : 0) * 1 + 7;
		P_0 = num;
	}

	private static void CategoryMembershipSectiongetMuiMapping(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsTimeIsUpPressed()) ? 1 : 0) * 1 + 72;
		P_0 = num;
	}

	private static void setGroupSafeHashHandle(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MessageUtils.CreateEndMatchMessage((EnumPublicSealedvaALBATIQU5vUnique)1);
		int num = ((!CGUI.IsNeighborWinPressed()) ? 1 : 0) * 1 + 70;
		P_0 = num;
	}

	private static void TryCodeDisallowBindingRedirectsValue(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((int)P_4 != 0) ? 1 : 0) * 1 + 49;
		P_0 = num;
	}

	private static void getGenericParameterAttributesCallback(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CustomActorModel.IsEnabled) ? 1 : 0) * 1 + 77;
		P_0 = num;
	}

	private unsafe static void IsCanonicalToOffset(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 70;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref RealProxyGetCultures.LogicalSetDataRangeWorker))[1] ^ 0xF9);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref RealProxyGetCultures.LogicalSetDataRangeWorker))[2] ^ 0xE9);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref RealProxyGetCultures.LogicalSetDataRangeWorker))[3] ^ 0xC5);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref RealProxyGetCultures.LogicalSetDataRangeWorker))[4] ^ 0xA3);
		string text = new string((char[]?)value);
		float fieldOfView = GameCamera.instance.Method_Public_Virtual_Final_New_get_Camera_0().fieldOfView;
		P_4 = fieldOfView;
		logger.Msg(text + P_4);
		Flag = true;
		GameCamera.instance.Method_Public_Virtual_Final_New_get_Camera_0().fieldOfView = CGUI.GetFOVValue();
		int num = ((!CGUI.IsChinaHatEnabled()) ? 1 : 0) * 1 + 25;
		P_0 = num;
	}

	public unsafe static void OnUpdate()
	{
		int num = 43;
		int num2 = 43;
		num2 = 43;
		int num3 = default;
		KeyCode val = default;
		KeyCode val2 = default;
		Collider val3 = default;
		object obj = default;
		Vector3 val4 = default;
		Collider val5 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)UIPermissionWindowOverideEventProvider[num])(ref num, ref num2, ref num3, ref val, ref val2, ref val3, ref obj, ref val4, ref val5);
		}
		num2 = 43;
	}

	private static void UCOMIBindCtxUnmanagedExport(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		CGUI.SetTimerEnabled(!CGUI.IsTimerEnabled());
		int num = ((!CGUI.IsFlyEnabled()) ? 1 : 0) * 3 + 52;
		P_0 = num;
	}

	private static void EnumPropertiesCallBackHelper(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		Timer.EnableTimer();
		P_0 = 60;
	}

	private static void putSubscriptionIdOPTIL(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		PlayerESP.EnablePlayerESP();
		PlayerESP.Render();
		P_0 = 33;
	}

	private static void getMDTaskExceptionHolder(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		NInameFromMinutes.setDeploymentIdgetEnumName();
		P_0 = 30;
	}

	private static void EventRegistrationTokenTNNt(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		P_1 = 0;
	}

	private static void CodePageEncodinggetIsAuthenticated(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsTimerEnabled()) ? 1 : 0) * 1 + 58;
		P_0 = num;
	}

	private static void UnregisterTypeForComClientsUseMachineKeyStore(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		P_8.enabled = true;
		int num = ((!CGUI.IsTimerEnabled()) ? 1 : 0) * 1 + 58;
		P_0 = num;
	}

	private static void MngdHiddenLengthArrayMarshalerICloneable(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		int num = P_3 + 1;
		P_3 = num;
		int num2 = ((P_3 < SpawnerManager.Items.Count) ? 1 : 0) * -7 + 10;
		P_0 = num2;
	}

	private static void WarningGetEvent(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		int spawnerBind = CGUI.GetSpawnerBind(P_3);
		P_4 = spawnerBind;
		int num = ((P_4 == 0) ? 1 : 0) * 4 + 4;
		P_0 = num;
	}

	private static void AnyOtherOriginSchemeStackBehaviourPush(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!removeEventCommandExecutedTerminalServerSid) ? 1 : 0) * 1 + 63;
		P_0 = num;
	}

	private static void StackBehaviourRegistrySecurity(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		PlayerChams.EnableChams((IEnumerable<Player>)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_List_1_Player_1().ToArray());
		P_0 = 17;
	}

	private static void BindHandleSoapAnyUri(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		KeyCode val = UnmanagedUtils.ConvertImGuiKeyToKeyCode(CGUI.GetFlyKeybind());
		P_3 = val;
		KeyCode val2 = UnmanagedUtils.ConvertImGuiKeyToKeyCode(CGUI.GetTimerKeybind());
		P_4 = val2;
		WorldUtils.ProcessSpawnQueue();
		GacMembershipConditionAllocateBufferAged();
		int num = ((!Input.GetKeyDown(P_3)) ? 1 : 0) * 3 + 44;
		P_0 = num;
	}

	private static void ThrowOnUnmappableCharEnabledgetCurrentThread(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		RiflePatcher.DisableRiflePatcher();
		int num = ((!CGUI.IsKidsWinPressed()) ? 1 : 0) * 1 + 68;
		P_0 = num;
	}

	private static void flushStreaminfo(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		Collider component = ((Component)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().Method_Public_get_Actor_0()).GetComponent<Collider>();
		P_5 = component;
		int num = ((!((Object)(object)P_5 != (Object)null)) ? 1 : 0) * 1 + 53;
		P_0 = num;
	}

	private static void IsSetFullSystemTime(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		P_1 = 11;
	}

	private static void AdjustDefaultIsConst(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!Input.GetKeyDown(P_5)) ? 1 : 0) * 2 + 6;
		P_0 = num;
	}

	private static void getStringGetMilliseconds(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsBulletTracerEnabled()) ? 1 : 0) * 1 + 34;
		P_0 = num;
	}

	private static void ISectionWithStringKeygetMonth(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		CustomActorModel.EnableCustomActorModel();
		P_0 = 39;
	}

	private unsafe static void GacMembershipConditionAllocateBufferAged()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		int num4 = default;
		int num5 = default;
		KeyCode val = default;
		SpawnableItem spawnableItem = default;
		while (num2 != 11)
		{
			((delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)UIPermissionWindowOverideEventProvider[num])(ref num, ref num2, ref num3, ref num4, ref num5, ref val, ref spawnableItem);
		}
		num2 = 0;
	}

	private static void IClientChannelSinkStackTokenMandatoryPolicy(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		Timer.DisableTimer();
		int num = ((!CGUI.IsMyBuffsEnabled()) ? 1 : 0) * 1 + 61;
		P_0 = num;
	}

	private static void AsRASCII(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		int num = ((!CGUI.IsNeighborWinPressed()) ? 1 : 0) * 1 + 70;
		P_0 = num;
	}

	private static void IClrStrongNameUsingIntPtrgetExecutionContext(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MessageUtils.CreateEndMatchMessage((EnumPublicSealedvaALBATIQU5vUnique)0);
		int num = ((!CGUI.IsTimeIsUpPressed()) ? 1 : 0) * 1 + 72;
		P_0 = num;
	}

	private static void GetTokenIndexCustomPropertyImpl(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsCustomActorModelEnabled()) ? 1 : 0) * 1 + 37;
		P_0 = num;
	}

	private static void MVarSxSRequirements(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		BulletTracer.DisableBulletTracer();
		int num = ((!CGUI.IsCustomActorModelEnabled()) ? 1 : 0) * 1 + 37;
		P_0 = num;
	}

	private static void ConsumptionScopeIEnumSTORECATEGORY(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		CustomWorld.DoCustomWorld();
		P_0 = 14;
	}

	private static void DebuggerVisualizerAttributeSelfAffectingThreading(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		Collider component = ((Component)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().Method_Public_get_Actor_0()).GetComponent<Collider>();
		P_8 = component;
		int num = ((!((Object)(object)P_8 != (Object)null)) ? 1 : 0) * 1 + 56;
		P_0 = num;
	}

	private static void MulOvfUnContainsGenericParameters(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		MessageUtils.CreateEndMatchMessage((EnumPublicSealedvaALBATIQU5vUnique)3);
		ForceEvent.OnUpdate();
		P_1 = 0;
	}

	private static void GetPropertySigHelperTaskExceptionHolder(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsJumpCirclesEnabled()) ? 1 : 0) * 1 + 28;
		P_0 = num;
	}

	private unsafe static void StandalonePositiveInfinitySymbol(ref int P_0, ref int P_1, ref int P_2, ref KeyCode P_3, ref KeyCode P_4, ref Collider P_5, ref object P_6, ref Vector3 P_7, ref Collider P_8)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_Player_0().Method_Public_get_Actor_0()).transform;
		Vector3 position = transform.position;
		Vector3 forward = ((Component)Camera.main).transform.forward;
		object obj;
		object value = (obj = new char[8]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[0] ^ 0x3A);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[1] ^ 0x82);
		((short[])P_6)[2] = 114;
		((short[])P_6)[3] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[3] ^ 0xD0);
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[4] ^ 0x9D);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[5] ^ 0x4A);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref DefineGlobalVariableObjectName.IProducerConsumerCollectionSetSecurityDescriptorSddlForm))[6] ^ 0x19);
		((short[])P_6)[7] = 108;
		Vector3 val = forward * Input.GetAxisRaw(new string((char[]?)value));
		Vector3 right = ((Component)Camera.main).transform.right;
		object value2 = (obj = new char[10]);
		P_6 = obj;
		((short[])P_6)[0] = 72;
		((short[])P_6)[1] = 111;
		((short[])P_6)[2] = 114;
		((short[])P_6)[3] = 105;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[4] ^ 0x67);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[5] ^ 0x80);
		((short[])P_6)[6] = 110;
		((short[])P_6)[7] = 116;
		((short[])P_6)[8] = 97;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref BaseBinaryVTCARRAY.DYNDynamicPartitionerForIList))[9] ^ 0xAE);
		Vector3 val2 = val + right * Input.GetAxisRaw(new string((char[]?)value2));
		P_7 = val2;
		transform.position = position + P_7.normalized * (float)CGUI.GetFlySpeed() * Time.deltaTime;
		P_0 = 57;
	}

	private static void AddressOfMembersetNativeDigits(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref int P_4, ref KeyCode P_5, ref SpawnableItem P_6)
	{
		int num = 0;
		P_3 = num;
		P_0 = 9;
	}

	private static void AddSentinelUCOMIConnectionPoint(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = ((!CGUI.IsCustomFOVEnabled()) ? 1 : 0) * 1 + 79;
		P_0 = num;
	}

	private static void AssemblyFlagsAttributeQueueEnumerator(ref int P_0, ref int P_1, ref int P_2)
	{
		CustomActorModel.UpdateCustomActorModels();
		int num = ((!CGUI.IsCustomFOVEnabled()) ? 1 : 0) * 1 + 79;
		P_0 = num;
	}

	private static void getPathCpblk(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = (Flag ? 1 : 0) * 1 + 22;
		P_0 = num;
	}

	private static void IsObjectOutOfAppDomainGetDefaultWriter(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		ViewModel.Enable();
		P_0 = 42;
	}

	private static void LIBFLAGFCONTROLOldNames(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref float P_4)
	{
		int num = ((!CGUI.IsCustomWorldEnabled()) ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	static InGame()
	{
		getCancelCCMACPASCAL();
	}

	private unsafe static void getCancelCCMACPASCAL()
	{
		UIPermissionWindowOverideEventProvider = new IntPtr[82];
		UIPermissionWindowOverideEventProvider[0] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&ClassPropertyWriterreadPos);
		UIPermissionWindowOverideEventProvider[1] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&getCookiegetIsProperty);
		UIPermissionWindowOverideEventProvider[2] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&AddressOfMembersetNativeDigits);
		UIPermissionWindowOverideEventProvider[3] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&WarningGetEvent);
		UIPermissionWindowOverideEventProvider[4] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&setHashValuesetCurrentUICulture);
		UIPermissionWindowOverideEventProvider[5] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&AdjustDefaultIsConst);
		UIPermissionWindowOverideEventProvider[6] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&IdentifierPrivateUse);
		UIPermissionWindowOverideEventProvider[7] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&HostEvidenceGetResourceSet);
		UIPermissionWindowOverideEventProvider[8] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&MngdHiddenLengthArrayMarshalerICloneable);
		UIPermissionWindowOverideEventProvider[9] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&PulseAllCodeGroup);
		UIPermissionWindowOverideEventProvider[10] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref int, ref KeyCode, ref SpawnableItem, void>)(&IsSetFullSystemTime);
		UIPermissionWindowOverideEventProvider[11] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&LIBFLAGFCONTROLOldNames);
		UIPermissionWindowOverideEventProvider[12] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&ConsumptionScopeIEnumSTORECATEGORY);
		UIPermissionWindowOverideEventProvider[13] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&NotHebrewDigitIIDIDefinitionIdentity);
		UIPermissionWindowOverideEventProvider[14] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&GetReturnValueChannelSinkChain);
		UIPermissionWindowOverideEventProvider[15] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&StackBehaviourRegistrySecurity);
		UIPermissionWindowOverideEventProvider[16] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&BrtrueExactBinding);
		UIPermissionWindowOverideEventProvider[17] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&CRMkeysFaultSetSignature);
		UIPermissionWindowOverideEventProvider[18] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&LocalAuthorityBrfalse);
		UIPermissionWindowOverideEventProvider[19] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&StoreTransactionDefaultInterfaceAttribute);
		UIPermissionWindowOverideEventProvider[20] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&XmlNsForClrTypeWithAssemblyIsFromThisProcess);
		UIPermissionWindowOverideEventProvider[21] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&getPathCpblk);
		UIPermissionWindowOverideEventProvider[22] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&IsCanonicalToOffset);
		UIPermissionWindowOverideEventProvider[23] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&DecoderReplacementFallbackBufferParse);
		UIPermissionWindowOverideEventProvider[24] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&setUseAttributegetMemberName);
		UIPermissionWindowOverideEventProvider[25] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&StindIEraToken);
		UIPermissionWindowOverideEventProvider[26] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&GCHandleMbcsString);
		UIPermissionWindowOverideEventProvider[27] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&GetPropertySigHelperTaskExceptionHolder);
		UIPermissionWindowOverideEventProvider[28] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&getMDTaskExceptionHolder);
		UIPermissionWindowOverideEventProvider[29] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&AssemblyReferenceDependentAssemblySizegetDeploymentProviderCodebase);
		UIPermissionWindowOverideEventProvider[30] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&TokenizerModeASCII);
		UIPermissionWindowOverideEventProvider[31] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&putSubscriptionIdOPTIL);
		UIPermissionWindowOverideEventProvider[32] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&XmlNsForClrTypeHMACSHA);
		UIPermissionWindowOverideEventProvider[33] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&getStringGetMilliseconds);
		UIPermissionWindowOverideEventProvider[34] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&GenericCLAIMSECURITYATTRIBUTEV);
		UIPermissionWindowOverideEventProvider[35] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&MVarSxSRequirements);
		UIPermissionWindowOverideEventProvider[36] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&GetTokenIndexCustomPropertyImpl);
		UIPermissionWindowOverideEventProvider[37] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&ISectionWithStringKeygetMonth);
		UIPermissionWindowOverideEventProvider[38] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&getSecurityRuleSetCreateFromBinaryForm);
		UIPermissionWindowOverideEventProvider[39] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&FaultStoreOperationSetCanonicalizationContext);
		UIPermissionWindowOverideEventProvider[40] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&IsObjectOutOfAppDomainGetDefaultWriter);
		UIPermissionWindowOverideEventProvider[41] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&LSAOBJECTATTRIBUTESDetermineApplicationTrust);
		UIPermissionWindowOverideEventProvider[42] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref float, void>)(&DeclaredMethodsDisable);
		UIPermissionWindowOverideEventProvider[43] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&BindHandleSoapAnyUri);
		UIPermissionWindowOverideEventProvider[44] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&getWindowLeftGetMonthName);
		UIPermissionWindowOverideEventProvider[45] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&GetErrorDetailsgetSynchronizationContextNoFlow);
		UIPermissionWindowOverideEventProvider[46] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&StoreCategoryInstanceEnumerationIsThreadOwnerTrackingEnabled);
		UIPermissionWindowOverideEventProvider[47] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&OutTypeChainFlagAdvise);
		UIPermissionWindowOverideEventProvider[48] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&TryCodeDisallowBindingRedirectsValue);
		UIPermissionWindowOverideEventProvider[49] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&EventRegistrationTokenTNNt);
		UIPermissionWindowOverideEventProvider[50] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&UCOMIBindCtxUnmanagedExport);
		UIPermissionWindowOverideEventProvider[51] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&YieldAwaiterDeconstruct);
		UIPermissionWindowOverideEventProvider[52] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&flushStreaminfo);
		UIPermissionWindowOverideEventProvider[53] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&SelectNewObjectTRACEPROVIDERINSTANCEINFO);
		UIPermissionWindowOverideEventProvider[54] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&StandalonePositiveInfinitySymbol);
		UIPermissionWindowOverideEventProvider[55] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&DebuggerVisualizerAttributeSelfAffectingThreading);
		UIPermissionWindowOverideEventProvider[56] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&UnregisterTypeForComClientsUseMachineKeyStore);
		UIPermissionWindowOverideEventProvider[57] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&CodePageEncodinggetIsAuthenticated);
		UIPermissionWindowOverideEventProvider[58] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&EnumPropertiesCallBackHelper);
		UIPermissionWindowOverideEventProvider[59] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&IClientChannelSinkStackTokenMandatoryPolicy);
		UIPermissionWindowOverideEventProvider[60] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&setCurrentUICultureRuntimeClass);
		UIPermissionWindowOverideEventProvider[61] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&IsInvalidNumberIsEnumDefined);
		UIPermissionWindowOverideEventProvider[62] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&AnyOtherOriginSchemeStackBehaviourPush);
		UIPermissionWindowOverideEventProvider[63] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&HasFlagIMPALWAYSFLOW);
		UIPermissionWindowOverideEventProvider[64] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&BigEndianUnicodeCreateDomain);
		UIPermissionWindowOverideEventProvider[65] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&ContainerInheritgetSecurityIdentifier);
		UIPermissionWindowOverideEventProvider[66] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&ThrowOnUnmappableCharEnabledgetCurrentThread);
		UIPermissionWindowOverideEventProvider[67] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&setAllFilesOSVERSIONINFO);
		UIPermissionWindowOverideEventProvider[68] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&setGroupSafeHashHandle);
		UIPermissionWindowOverideEventProvider[69] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&AsRASCII);
		UIPermissionWindowOverideEventProvider[70] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&IClrStrongNameUsingIntPtrgetExecutionContext);
		UIPermissionWindowOverideEventProvider[71] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&CategoryMembershipSectiongetMuiMapping);
		UIPermissionWindowOverideEventProvider[72] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&LocalPopgetIsParamDef);
		UIPermissionWindowOverideEventProvider[73] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&CompactingFullTrustZoneUntrusted);
		UIPermissionWindowOverideEventProvider[74] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&MulOvfUnContainsGenericParameters);
		UIPermissionWindowOverideEventProvider[75] = (nint)(delegate*<ref int, ref int, ref int, ref KeyCode, ref KeyCode, ref Collider, ref object, ref Vector3, ref Collider, void>)(&getControlFlagsRemoveAt);
		UIPermissionWindowOverideEventProvider[76] = (nint)(delegate*<ref int, ref int, ref int, void>)(&getGenericParameterAttributesCallback);
		UIPermissionWindowOverideEventProvider[77] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AssemblyFlagsAttributeQueueEnumerator);
		UIPermissionWindowOverideEventProvider[78] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AddSentinelUCOMIConnectionPoint);
		UIPermissionWindowOverideEventProvider[79] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CategoryMembershipDataDescriptionControlPolicy);
		UIPermissionWindowOverideEventProvider[80] = (nint)(delegate*<ref int, ref int, ref int, void>)(&BlockLongPathsInternalRM);
		UIPermissionWindowOverideEventProvider[81] = (nint)(delegate*<ref int, ref int, ref int, InGame, void>)(&setWindowHeightCanon);
	}
}
