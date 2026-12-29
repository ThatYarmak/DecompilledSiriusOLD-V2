using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems.Base;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems.Bullets;
using Il2CppGameModes.GameplayMode.Players;
using Il2CppGameModes.LobbyMode;
using Il2CppHoloNetwork.NetworkObjects;
using Il2CppSystem.Collections.Generic;
using Il2CppUi.Screens.CustomGame;
using MelonLoader;
using SiriusV2.Events.Impl;
using SiriusV2.Events.Impl.Game.Items;
using SiriusV2.Events.Impl.Game.Items.Rifle;
using SiriusV2.Events.Impl.Game.Player;
using SiriusV2.Events.Impl.Lobby.Player;
using SiriusV2.Events.Impl.Network;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class EventSystem
{
	[getAccessEntriesRestore(0)]
	private delegate bool EventPrefixDelegate(MethodBase __originalMethod, object __instance, object[] __args, out EventPatchState __state);

	[getAccessEntriesRestore(0)]
	private delegate void EventPostfixDelegate(MethodBase __originalMethod, EventPatchState __state);

	private static readonly Dictionary<MethodBase, EventPatchData> Events = new Dictionary<MethodBase, EventPatchData>();

	private static readonly MethodInfo PrefixMethod = new EventPrefixDelegate(EventPrefix).Method;

	private static readonly MethodInfo PostfixMethod = new EventPostfixDelegate(EventPostfix).Method;

	public static bool IsInitialized { get; private set; }

	public static void Initialize()
	{
		if (IsInitialized)
		{
			return;
		}
		try
		{
			ValidatePatchMethods();
			InstallEvents();
			IsInitialized = true;
			MelonLogger.Msg($"EventSystem initialized. Installed events: {Events.Count}");
		}
		catch
		{
			try
			{
				((MelonBase)Melon<Mod>.Instance).HarmonyInstance.UnpatchSelf();
			}
			catch (Exception value)
			{
				MelonLogger.Error($"Failed to clean EventSystem patches: {value}");
			}
			Events.Clear();
			IsInitialized = false;
			throw;
		}
	}

	public static void Shutdown()
	{
		if (IsInitialized || Events.Count != 0)
		{
			((MelonBase)Melon<Mod>.Instance).HarmonyInstance.UnpatchSelf();
			Events.Clear();
			IsInitialized = false;
			MelonLogger.Msg("EventSystem shutdown.");
		}
	}

	private static void InstallEvents()
	{
		MethodInfo methodInfo = RequireMethod(AccessTools.Method(typeof(LobbyPlayer), "Method_Public_Void_Object2PublicObVoObObObObObObObOb0_PDM_0", new Type[1] { typeof(Object2PublicObVoObObObObObObObOb0) }, (Type[])null));
		MethodInfo methodInfo2 = RequireMethod(AccessTools.Method(typeof(CustomGameScreen), "Method_Private_Void_List_1_InterfacePublicAbstractTyBoVoTyBoObVoUnique_0", new Type[1] { typeof(List<InterfacePublicAbstractTyBoVoTyBoObVoUnique>) }, (Type[])null));
		MethodInfo methodInfo3 = RequireMethod(AccessTools.Method(typeof(ObjectPublicDi2ObLiOb1AcBoAcObUnique), "Method_Public_Void_EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique_0", new Type[1] { typeof(EnumPublicSealedvaNOGALOMEPRGAMASHCRUnique) }, (Type[])null));
		MethodInfo methodInfo4 = RequireMethod(AccessTools.Method(typeof(ObjectPublicDoBoObBoUnique), "Method_Public_Static_Void_Object1PublicObVoObUnique_EnumPublicSealedva5v1_0", new Type[2]
		{
			typeof(Object1PublicObVoObUnique),
			typeof(EnumPublicSealedva5v1)
		}, (Type[])null));
		MethodInfo methodInfo5 = RequireMethod(AccessTools.Method(typeof(ObjectPublicDoBoObBoUnique), "Method_Public_Static_Void_HoloNetObject_0", new Type[1] { typeof(HoloNetObject) }, (Type[])null));
		MethodInfo methodInfo6 = RequireMethod(AccessTools.Method(typeof(RifleInventoryItem), "Method_Public_Virtual_Final_New_Action_0", (Type[])null, (Type[])null));
		MethodInfo methodInfo7 = RequireMethod(AccessTools.Method(typeof(RifleInventoryItem), "Method_Protected_Void_Single_0", new Type[1] { typeof(float) }, (Type[])null));
		MethodInfo methodInfo8 = RequireMethod(AccessTools.Method(typeof(RifleInventoryItem), "Method_Protected_Virtual_New_Void_Vector3_Vector3_Single_4", new Type[3]
		{
			typeof(Vector3),
			typeof(Vector3),
			typeof(float)
		}, (Type[])null));
		MethodInfo methodInfo9 = RequireMethod(AccessTools.Method(typeof(Bullet), "Method_Protected_Virtual_New_Void_RaycastHit_7", new Type[1] { typeof(RaycastHit) }, (Type[])null));
		MethodInfo methodInfo10 = RequireMethod(AccessTools.Method(typeof(InventoryItem), "LocalInit", new Type[1] { typeof(HoloNetObject) }, (Type[])null));
		MethodInfo methodInfo11 = RequireMethod(AccessTools.Method(typeof(Object2PublicAcObAcChOb1BoObAcDiUnique), "Method_Public_Void_EnumPublicSealedvaAIGRSLKNFRAI7vUnique_0", new Type[1] { typeof(EnumPublicSealedvaAIGRSLKNFRAI7vUnique) }, (Type[])null));
		MethodInfo methodInfo12 = RequireMethod(AccessTools.Method(typeof(ObjectPublicObLi1PlInPlInObLi1Unique), "Method_Public_Void_Player_0", new Type[1] { typeof(Player) }, (Type[])null));
		MethodInfo methodInfo13 = RequireMethod(AccessTools.Method(typeof(ObjectPublicObLi1PlInPlInObLi1Unique), "Method_Private_Void_ObjectPublicObInObBoPlObBoAc1StUnique_0", new Type[1] { typeof(ObjectPublicObInObBoPlObBoAc1StUnique) }, (Type[])null));
		MethodInfo methodInfo14 = RequireMethod(AccessTools.Method(typeof(LobbyControllerPlayers), "Method_Private_Void_LobbyPlayer_0", new Type[1] { typeof(LobbyPlayer) }, (Type[])null));
		MethodInfo methodInfo15 = RequireMethod(AccessTools.Method(typeof(LobbyControllerPlayers), "Method_Public_Void_LobbyPlayer_0", new Type[1] { typeof(LobbyPlayer) }, (Type[])null));
		InstallEvent(methodInfo, (MethodEventContext context) => new LobbyKickEvent(context), LobbyKickEvent.OnPreKick, LobbyKickEvent.OnPostKick);
		InstallEvent(methodInfo2, (MethodEventContext context) => new LobbyJoinEvent(context), LobbyJoinEvent.OnPreJoin, LobbyJoinEvent.OnPostJoin);
		InstallEvent(methodInfo3, (MethodEventContext context) => new SwitchGameModeEvent(context), SwitchGameModeEvent.OnPreSwitchGameMode, SwitchGameModeEvent.OnPostSwitchGameMode);
		InstallEvent(methodInfo4, (MethodEventContext context) => new HoloMessageEvent(context), HoloMessageEvent.OnPreHoloMessage, HoloMessageEvent.OnPostHoloMessage);
		InstallEvent(methodInfo5, (MethodEventContext context) => new HoloPublishEvent(context), HoloPublishEvent.OnPreHoloPublish, HoloPublishEvent.OnPostHoloPublish);
		InstallEvent(methodInfo6, (MethodEventContext context) => new RiflePickUpEvent(context), RiflePickUpEvent.OnPreRiflePickUp, RiflePickUpEvent.OnPostRiflePickUp);
		InstallEvent(methodInfo7, (MethodEventContext context) => new RifleSetCooldownEvent(context), RifleSetCooldownEvent.OnPreRifleSetCooldown, RifleSetCooldownEvent.OnPostRifleSetCooldown);
		InstallEvent(methodInfo8, (MethodEventContext context) => new RifleShootEvent(context), RifleShootEvent.OnPreShoot, RifleShootEvent.OnPostShoot);
		InstallEvent(methodInfo9, (MethodEventContext context) => new RifleHitEvent(context), RifleHitEvent.OnPreRifleHit, RifleHitEvent.OnPostRifleHit);
		InstallEvent(methodInfo10, (MethodEventContext context) => new ItemSpawnEvent(context), ItemSpawnEvent.OnPreItemSpawn, ItemSpawnEvent.OnPostItemSpawn);
		InstallEvent(methodInfo11, (MethodEventContext context) => new PlayerMovementBehaviourTypeChangeEvent(context), PlayerMovementBehaviourTypeChangeEvent.OnPrePlayerMovementBehaviourTypeChange, PlayerMovementBehaviourTypeChangeEvent.OnPostPlayerMovementBehaviourTypeChange);
		InstallEvent(methodInfo12, (MethodEventContext context) => new AddPlayerEvent(context), AddPlayerEvent.OnPreAddPlayer, AddPlayerEvent.OnPostAddPlayer);
		InstallEvent(methodInfo13, (MethodEventContext context) => new RemovePlayerEvent(context), RemovePlayerEvent.OnPreRemovePlayer, RemovePlayerEvent.OnPostRemovePlayer);
		InstallEvent(methodInfo14, (MethodEventContext context) => new AddLobbyPlayerEvent(context), AddLobbyPlayerEvent.OnPreAddLobbyPlayer, AddLobbyPlayerEvent.OnPostAddLobbyPlayer);
		InstallEvent(methodInfo15, (MethodEventContext context) => new RemoveLobbyPlayerEvent(context), RemoveLobbyPlayerEvent.OnPreRemoveLobbyPlayer, RemoveLobbyPlayerEvent.OnPostRemoveLobbyPlayer);
	}

	public static void InstallEvent<[GetPrimeHSTRINGHEADER(0)] T>(MethodInfo methodInfo, Func<MethodEventContext, T> factory, Action<T> preEvent = null, Action<T> postEvent = null) where T : Event
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		if (methodInfo == null)
		{
			throw new ArgumentNullException("methodInfo");
		}
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		if (Events.ContainsKey(methodInfo))
		{
			throw new InvalidOperationException("Method " + GetMethodName(methodInfo) + " is already patched.");
		}
		EventPatchData value = new EventPatchData((MethodEventContext context) => factory(context), (preEvent == null) ? null : ((Action<Event>)((Event @event) =>
		{
			preEvent((T)@event);
		})), (postEvent == null) ? null : ((Action<Event>)((Event @event) =>
		{
			postEvent((T)@event);
		})));
		Events.Add(methodInfo, value);
		try
		{
			HarmonyMethod val = new HarmonyMethod(PrefixMethod);
			HarmonyMethod val2 = new HarmonyMethod(PostfixMethod);
			((MelonBase)Melon<Mod>.Instance).HarmonyInstance.Patch((MethodBase)methodInfo, val, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
			Events.Remove(methodInfo);
			throw;
		}
	}

	public static void InstallEvent<[GetPrimeHSTRINGHEADER(0)] T>(MethodInfo methodInfo, Action<T> preEvent = null, Action<T> postEvent = null) where T : Event, new()
	{
		InstallEvent(methodInfo, (MethodEventContext context) => new T
		{
			Method = context.Method,
			Instance = context.Instance,
			Arguments = context.Arguments
		}, preEvent, postEvent);
	}

	private static bool EventPrefix(MethodBase __originalMethod, object __instance, object[] __args, out EventPatchState __state)
	{
		__state = null;
		if (__originalMethod == null)
		{
			return true;
		}
		if (!Events.TryGetValue(__originalMethod, out var value))
		{
			return true;
		}
		if (!(__originalMethod is MethodInfo method))
		{
			return true;
		}
		object[] arguments = __args ?? Array.Empty<object>();
		MethodEventContext arg = new MethodEventContext(method, __instance, arguments);
		Event obj;
		try
		{
			obj = value.Factory(arg);
		}
		catch (Exception value2)
		{
			MelonLogger.Error($"Failed to create event for {GetMethodName(method)}: {value2}");
			return true;
		}
		if (obj == null)
		{
			return true;
		}
		obj.Method = method;
		obj.Instance = __instance;
		obj.Arguments = arguments;
		obj.OriginalCalled = false;
		obj.Phase = EventPhase.Pre;
		__state = new EventPatchState(obj);
		try
		{
			value.PreEvent?.Invoke(obj);
		}
		catch (Exception value3)
		{
			MelonLogger.Error($"Pre-event exception in {obj.GetType().Name}: {value3}");
		}
		if (obj is EventCancellable { Cancelled: not false })
		{
			return false;
		}
		__state.OriginalCalled = true;
		return true;
	}

	private static void EventPostfix(MethodBase __originalMethod, EventPatchState __state)
	{
		if (__originalMethod == null || __state?.Event == null || !Events.TryGetValue(__originalMethod, out var value))
		{
			return;
		}
		__state.Event.OriginalCalled = __state.OriginalCalled;
		__state.Event.Phase = EventPhase.Post;
		try
		{
			value.PostEvent?.Invoke(__state.Event);
		}
		catch (Exception value2)
		{
			MelonLogger.Error($"Post-event exception in {__state.Event.GetType().Name}: {value2}");
		}
	}

	private static MethodInfo RequireMethod(MethodInfo methodInfo)
	{
		if (methodInfo == null)
		{
			throw new MissingMethodException("Event target was not found: " + methodInfo.Name);
		}
		return methodInfo;
	}

	private static void ValidatePatchMethods()
	{
		if (PrefixMethod == null)
		{
			throw new MissingMethodException("EventSystem prefix method was not resolved.");
		}
		if (PostfixMethod == null)
		{
			throw new MissingMethodException("EventSystem postfix method was not resolved.");
		}
	}

	private static string GetMethodName(MethodBase method)
	{
		if (method == null)
		{
			return "<null>";
		}
		return (method.DeclaringType?.FullName ?? "<unknown type>") + "." + method.Name;
	}
}
