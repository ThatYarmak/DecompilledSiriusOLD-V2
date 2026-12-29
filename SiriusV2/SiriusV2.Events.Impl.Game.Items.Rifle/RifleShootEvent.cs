using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Events.Impl.Game.Items.Rifle;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public sealed class RifleShootEvent : Event
{
	private static IntPtr[] SystemAclProtectedGetOwner;

	public unsafe RifleInventoryItem Rifle
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			RifleInventoryItem result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleShootEvent, RifleInventoryItem>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe Vector3 StartPosition
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int num = 1;
			int num2 = 1;
			num2 = 1;
			Vector3 result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 1;
			return result;
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			int num = 2;
			int num2 = 2;
			num2 = 2;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 2;
		}
	}

	public unsafe Vector3 Direction
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int num = 3;
			int num2 = 3;
			num2 = 3;
			Vector3 result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 3;
			return result;
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			int num = 4;
			int num2 = 4;
			num2 = 4;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 4;
		}
	}

	public unsafe float MaxDistance
	{
		get
		{
			int num = 5;
			int num2 = 5;
			num2 = 5;
			float result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleShootEvent, float>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 5;
			return result;
		}
		set
		{
			int num = 6;
			int num2 = 6;
			num2 = 6;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, RifleShootEvent, float, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 6;
		}
	}

	public unsafe Vector3 NormalizedDirection
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			int num = 7;
			int num2 = 7;
			num2 = 7;
			Vector3 result = default;
			int num3 = default;
			Vector3 val = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, ref Vector3, RifleShootEvent, Vector3>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, ref val, this);
			}
			num2 = 7;
			return result;
		}
	}

	public unsafe Vector3 DefaultEndPosition
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			int num = 10;
			int num2 = 10;
			num2 = 10;
			Vector3 result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 10;
			return result;
		}
	}

	public unsafe RifleShootEvent(MethodEventContext context)
	{
		int num = 11;
		int num2 = 11;
		num2 = 11;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleShootEvent, MethodEventContext, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 11;
	}

	private static Vector3 getCustomAttributeTypeISecurityPolicyEncodable(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, RifleShootEvent P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Vector3 normalized = P_3.normalized;
		P_1 = 0;
		return normalized;
	}

	private static Vector3 SearchForTextOfTagsetLongDatePattern(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Vector3 argument = P_3.GetArgument<Vector3>(1);
		P_1 = 0;
		return argument;
	}

	public unsafe static void OnPreShoot(RifleShootEvent @event)
	{
		int num = 12;
		int num2 = 12;
		num2 = 12;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleShootEvent, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 12;
	}

	private static void AddOvfUnsetReflectionEmit(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3, Vector3 P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		P_3.SetArgument<Vector3>(1, P_4);
		P_1 = 0;
	}

	public unsafe static void OnPostShoot(RifleShootEvent @event)
	{
		int num = 13;
		int num2 = 13;
		num2 = 13;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)SystemAclProtectedGetOwner[num])(ref num, ref num2, ref num3);
		}
		num2 = 13;
	}

	private static Vector3 SetTypedReferenceTokenLogonSid(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Vector3 result = P_3.StartPosition + P_3.NormalizedDirection * P_3.MaxDistance;
		P_1 = 0;
		return result;
	}

	private static void SetURIReadTimeout(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	private static RifleInventoryItem CriticalHandleMinusOneIsInvalidsetValue(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is RifleInventoryItem) ? instance : null);
		P_1 = 1;
		return (RifleInventoryItem)result;
	}

	private static Vector3 GetRootObjectManagedThreadId(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Vector3 argument = P_3.GetArgument<Vector3>(0);
		P_1 = 0;
		return argument;
	}

	private static Vector3 setCancellationTokenGetEncoding(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, RifleShootEvent P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Vector3 direction = P_4.Direction;
		P_3 = direction;
		int num = ((!(P_3.sqrMagnitude <= 1E-06f)) ? 1 : 0) * 1 + 8;
		P_0 = num;
		Vector3 result = default;
		return result;
	}

	private static void PreviousApplicationIdentityNetworkServiceSid(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3, float P_4)
	{
		P_3.SetArgument(2, P_4);
		P_1 = 0;
	}

	private static void setHostCanGenerateThreeLetterISOLanguageName(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static Vector3 getCurrencyGroupSizesAccountDomainSid(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, RifleShootEvent P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Vector3 forward = Vector3.forward;
		P_1 = 0;
		return forward;
	}

	private static void DSAParametersgetAddressKind(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void ProjectionTypeDelegator(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3, Vector3 P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		P_3.SetArgument<Vector3>(0, P_4);
		P_1 = 0;
	}

	private static float SecurityContextDisableFlowIRegistrationServices(ref int P_0, ref int P_1, ref int P_2, RifleShootEvent P_3)
	{
		float argument = P_3.GetArgument<float>(2);
		P_1 = 0;
		return argument;
	}

	static RifleShootEvent()
	{
		OnlyOnFaultedEntryPointEntry();
	}

	private unsafe static void OnlyOnFaultedEntryPointEntry()
	{
		SystemAclProtectedGetOwner = new IntPtr[14];
		SystemAclProtectedGetOwner[0] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, RifleInventoryItem>)(&CriticalHandleMinusOneIsInvalidsetValue);
		SystemAclProtectedGetOwner[1] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)(&GetRootObjectManagedThreadId);
		SystemAclProtectedGetOwner[2] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3, void>)(&ProjectionTypeDelegator);
		SystemAclProtectedGetOwner[3] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)(&SearchForTextOfTagsetLongDatePattern);
		SystemAclProtectedGetOwner[4] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3, void>)(&AddOvfUnsetReflectionEmit);
		SystemAclProtectedGetOwner[5] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, float>)(&SecurityContextDisableFlowIRegistrationServices);
		SystemAclProtectedGetOwner[6] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, float, void>)(&PreviousApplicationIdentityNetworkServiceSid);
		SystemAclProtectedGetOwner[7] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, RifleShootEvent, Vector3>)(&setCancellationTokenGetEncoding);
		SystemAclProtectedGetOwner[8] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, RifleShootEvent, Vector3>)(&getCurrencyGroupSizesAccountDomainSid);
		SystemAclProtectedGetOwner[9] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, RifleShootEvent, Vector3>)(&getCustomAttributeTypeISecurityPolicyEncodable);
		SystemAclProtectedGetOwner[10] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, Vector3>)(&SetTypedReferenceTokenLogonSid);
		SystemAclProtectedGetOwner[11] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, MethodEventContext, void>)(&SetURIReadTimeout);
		SystemAclProtectedGetOwner[12] = (nint)(delegate*<ref int, ref int, ref int, RifleShootEvent, void>)(&setHostCanGenerateThreeLetterISOLanguageName);
		SystemAclProtectedGetOwner[13] = (nint)(delegate*<ref int, ref int, ref int, void>)(&DSAParametersgetAddressKind);
	}
}
