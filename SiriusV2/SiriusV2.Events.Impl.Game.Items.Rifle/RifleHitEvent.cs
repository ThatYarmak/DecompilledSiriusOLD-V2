using System;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems.Bullets;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using UnityEngine;

namespace SiriusV2.Events.Impl.Game.Items.Rifle;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class RifleHitEvent : EventCancellable
{
	private static IntPtr[] FUNCFLAGFRESTRICTEDDay;

	public unsafe Bullet Bullet
	{
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			Bullet result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleHitEvent, Bullet>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
	}

	public unsafe RaycastHit RaycastHit
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int num = 1;
			int num2 = 1;
			num2 = 1;
			RaycastHit result = default;
			int num3 = default;
			while (num2 != 0)
			{
				result = ((delegate*<ref int, ref int, ref int, RifleHitEvent, RaycastHit>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3, this);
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
				((delegate*<ref int, ref int, ref int, RifleHitEvent, RaycastHit, void>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 2;
		}
	}

	public unsafe static void OnPostRifleHit(RifleHitEvent @event)
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3);
		}
		num2 = 5;
	}

	private static void IsLetterPrevStack(ref int P_0, ref int P_1, ref int P_2, RifleHitEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static Bullet ResourceTableMappingEntryFieldIdGetVarDesc(ref int P_0, ref int P_1, ref int P_2, RifleHitEvent P_3)
	{
		object instance = P_3.Instance;
		object result = ((instance is Bullet) ? instance : null);
		P_1 = 1;
		return (Bullet)result;
	}

	private static void funckindZoneIdentityPermissionAttribute(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	private static void IsSubsetOfTypeAuto(ref int P_0, ref int P_1, ref int P_2, RifleHitEvent P_3, RaycastHit P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		P_3.SetArgument<RaycastHit>(0, P_4);
		P_1 = 0;
	}

	public unsafe RifleHitEvent(MethodEventContext context)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleHitEvent, MethodEventContext, void>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 3;
	}

	public unsafe static void OnPreRifleHit(RifleHitEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, RifleHitEvent, void>)FUNCFLAGFRESTRICTEDDay[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 4;
	}

	private static RaycastHit TokenBasedSetgetNext(ref int P_0, ref int P_1, ref int P_2, RifleHitEvent P_3)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit argument = P_3.GetArgument<RaycastHit>(0);
		P_1 = 0;
		return argument;
	}

	private static void CreateInstanceFromAndUnwrapgetCompatibleFrameworksSection(ref int P_0, ref int P_1, ref int P_2, RifleHitEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	static RifleHitEvent()
	{
		BeginExceptionBlockgetYear();
	}

	private unsafe static void BeginExceptionBlockgetYear()
	{
		FUNCFLAGFRESTRICTEDDay = new IntPtr[6];
		FUNCFLAGFRESTRICTEDDay[0] = (nint)(delegate*<ref int, ref int, ref int, RifleHitEvent, Bullet>)(&ResourceTableMappingEntryFieldIdGetVarDesc);
		FUNCFLAGFRESTRICTEDDay[1] = (nint)(delegate*<ref int, ref int, ref int, RifleHitEvent, RaycastHit>)(&TokenBasedSetgetNext);
		FUNCFLAGFRESTRICTEDDay[2] = (nint)(delegate*<ref int, ref int, ref int, RifleHitEvent, RaycastHit, void>)(&IsSubsetOfTypeAuto);
		FUNCFLAGFRESTRICTEDDay[3] = (nint)(delegate*<ref int, ref int, ref int, RifleHitEvent, MethodEventContext, void>)(&CreateInstanceFromAndUnwrapgetCompatibleFrameworksSection);
		FUNCFLAGFRESTRICTEDDay[4] = (nint)(delegate*<ref int, ref int, ref int, RifleHitEvent, void>)(&IsLetterPrevStack);
		FUNCFLAGFRESTRICTEDDay[5] = (nint)(delegate*<ref int, ref int, ref int, void>)(&funckindZoneIdentityPermissionAttribute);
	}
}
