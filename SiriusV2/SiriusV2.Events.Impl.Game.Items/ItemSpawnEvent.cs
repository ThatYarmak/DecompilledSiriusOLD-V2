using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems.Base;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Items;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class ItemSpawnEvent : EventCancellable
{
	private static IntPtr[] PortableExecutableKindsInitializationFlags;

	public unsafe InventoryItem InventoryItem
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			InventoryItem result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, ItemSpawnEvent, InventoryItem>)PortableExecutableKindsInitializationFlags[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe ThrowableInventoryItem ThrowableInventoryItem
	{
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			ThrowableInventoryItem result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, ItemSpawnEvent, ThrowableInventoryItem>)PortableExecutableKindsInitializationFlags[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
	}

	private static ThrowableInventoryItem GetSurrogateSafeHandleZeroOrMinusOneIsInvalid(ref int P_0, ref int P_1, ref int P_2, ItemSpawnEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is ThrowableInventoryItem) ? instance : null);
		P_1 = 0;
		return (ThrowableInventoryItem)result;
	}

	private static InventoryItem HasValueCgtUn(ref int P_0, ref int P_1, ref int P_2, ItemSpawnEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is InventoryItem) ? instance : null);
		P_1 = 2;
		return (InventoryItem)result;
	}

	private static void CMSENTRYPOINTFLAGHOSTINBROWSERNotInProgress(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void POLICYVIEWAUDITINFORMATIONgetMemberName(ref int P_0, ref int P_1, ref int P_2, ItemSpawnEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	public unsafe static void OnPostItemSpawn(ItemSpawnEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)PortableExecutableKindsInitializationFlags[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	private static void getBootstrapContextSerializationSetValue(ref int P_0, ref int P_1, ref int P_2, ItemSpawnEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe ItemSpawnEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ItemSpawnEvent, MethodEventContext, void>)PortableExecutableKindsInitializationFlags[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	public unsafe static void OnPreItemSpawn(ItemSpawnEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ItemSpawnEvent, void>)PortableExecutableKindsInitializationFlags[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	static ItemSpawnEvent()
	{
		GetEncodingsAuthentication();
	}

	private unsafe static void GetEncodingsAuthentication()
	{
		PortableExecutableKindsInitializationFlags = new IntPtr[5];
		PortableExecutableKindsInitializationFlags[0] = (nint)(delegate*<ref int, ref int, ref int, ItemSpawnEvent, InventoryItem>)(&HasValueCgtUn);
		PortableExecutableKindsInitializationFlags[1] = (nint)(delegate*<ref int, ref int, ref int, ItemSpawnEvent, ThrowableInventoryItem>)(&GetSurrogateSafeHandleZeroOrMinusOneIsInvalid);
		PortableExecutableKindsInitializationFlags[2] = (nint)(delegate*<ref int, ref int, ref int, ItemSpawnEvent, MethodEventContext, void>)(&getBootstrapContextSerializationSetValue);
		PortableExecutableKindsInitializationFlags[3] = (nint)(delegate*<ref int, ref int, ref int, ItemSpawnEvent, void>)(&POLICYVIEWAUDITINFORMATIONgetMemberName);
		PortableExecutableKindsInitializationFlags[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&CMSENTRYPOINTFLAGHOSTINBROWSERNotInProgress);
	}
}
