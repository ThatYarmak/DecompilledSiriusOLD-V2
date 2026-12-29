using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Items.Rifle;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class RifleSetCooldownEvent : EventCancellable
{
	private static IntPtr[] AllCriticalCustomFormatClass;

	public unsafe RifleInventoryItem Rifle
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			RifleInventoryItem result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, RifleInventoryItem>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe float Cooldown
	{
		get
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			float result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, float>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
		set
		{
			int num = 2;
			int num2 = 2;
			num2 = 2;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, float, void>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 2;
		}
	}

	private static void SerializationInfosetCurrencyDecimalSeparator(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe static void OnPreRifleSetCooldown(RifleSetCooldownEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 4;
	}

	public unsafe RifleSetCooldownEvent(MethodEventContext context)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, MethodEventContext, void>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 3;
	}

	private static void HasFlagRemotingSurrogate(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	public unsafe static void OnPostRifleSetCooldown(RifleSetCooldownEvent @event)
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)AllCriticalCustomFormatClass[num])(ref num, ref num2, ref num3);
		}
		num2 = 5;
	}

	private static void UnionTypesCheckOpenSubKeyWithWritablePermission(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static RifleInventoryItem MscorlibCollectionDebugViewGetDeclaredEvent(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is RifleInventoryItem) ? instance : null);
		P_1 = 2;
		return (RifleInventoryItem)result;
	}

	private static void ChangeAccessControlMetadataSectionManifestHash(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3, float P_4)
	{
		P_3.SetArgument(0, P_4);
		P_1 = 0;
	}

	private static float SubstringRemoveAllEventHandlers(ref int P_0, ref int P_1, ref int P_2, RifleSetCooldownEvent P_3)
	{
		float argument = P_3.GetArgument<float>(0);
		P_1 = 0;
		return argument;
	}

	static RifleSetCooldownEvent()
	{
		USEROBJECTFLAGSGetTypeFromHandle();
	}

	private unsafe static void USEROBJECTFLAGSGetTypeFromHandle()
	{
		AllCriticalCustomFormatClass = new IntPtr[6];
		AllCriticalCustomFormatClass[0] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, RifleInventoryItem>)(&MscorlibCollectionDebugViewGetDeclaredEvent);
		AllCriticalCustomFormatClass[1] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, float>)(&SubstringRemoveAllEventHandlers);
		AllCriticalCustomFormatClass[2] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, float, void>)(&ChangeAccessControlMetadataSectionManifestHash);
		AllCriticalCustomFormatClass[3] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, MethodEventContext, void>)(&SerializationInfosetCurrencyDecimalSeparator);
		AllCriticalCustomFormatClass[4] = (nint)(delegate*<ref int, ref int, ref int, RifleSetCooldownEvent, void>)(&UnionTypesCheckOpenSubKeyWithWritablePermission);
		AllCriticalCustomFormatClass[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&HasFlagRemotingSurrogate);
	}
}
