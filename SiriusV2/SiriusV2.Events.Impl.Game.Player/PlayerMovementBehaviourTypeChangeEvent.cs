using System;
using Il2Cpp;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events.Impl.Game.Player;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class PlayerMovementBehaviourTypeChangeEvent : EventCancellable
{
	private static IntPtr[] InternalApplicationIdentityHelperCkfinite;

	public unsafe EnumPublicSealedvaAIGRSLKNFRAI7vUnique MovementBehaviourType
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			int num2 = 0;
			num2 = 0;
			EnumPublicSealedvaAIGRSLKNFRAI7vUnique result = default;
			int num3 = default;
			while (num2 != 1)
			{
				result = ((delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, EnumPublicSealedvaAIGRSLKNFRAI7vUnique>)InternalApplicationIdentityHelperCkfinite[num])(ref num, ref num2, ref num3, this);
			}
			num2 = 0;
			return result;
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, EnumPublicSealedvaAIGRSLKNFRAI7vUnique, void>)InternalApplicationIdentityHelperCkfinite[num])(ref num, ref num2, ref num3, this, value);
			}
			num2 = 1;
		}
	}

	private static void AtanAttribute(ref int P_0, ref int P_1, ref int P_2, PlayerMovementBehaviourTypeChangeEvent P_3, EnumPublicSealedvaAIGRSLKNFRAI7vUnique P_4)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		P_3.SetArgument<EnumPublicSealedvaAIGRSLKNFRAI7vUnique>(0, P_4);
		P_1 = 0;
	}

	public unsafe PlayerMovementBehaviourTypeChangeEvent(MethodEventContext context)
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, MethodEventContext, void>)InternalApplicationIdentityHelperCkfinite[num])(ref num, ref num2, ref num3, this, context);
		}
		num2 = 2;
	}

	private static void BneUnSAbsentOriginScheme(ref int P_0, ref int P_1, ref int P_2, PlayerMovementBehaviourTypeChangeEvent P_3)
	{
		EventManager.Call(P_3);
		P_1 = 0;
	}

	private static void setPartialTrustVisibilityLevelReflectionEmit(ref int P_0, ref int P_1, ref int P_2, PlayerMovementBehaviourTypeChangeEvent P_3, MethodEventContext P_4)
	{
		P_3._002Ector();
		P_3.Method = P_4.Method;
		P_3.Instance = P_4.Instance;
		P_3.Arguments = P_4.Arguments;
		P_1 = 0;
	}

	public unsafe static void OnPrePlayerMovementBehaviourTypeChange(PlayerMovementBehaviourTypeChangeEvent @event)
	{
		int num = 3;
		int num2 = 3;
		num2 = 3;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, void>)InternalApplicationIdentityHelperCkfinite[num])(ref num, ref num2, ref num3, @event);
		}
		num2 = 3;
	}

	private static EnumPublicSealedvaAIGRSLKNFRAI7vUnique LazyInitializerWdiContext(ref int P_0, ref int P_1, ref int P_2, PlayerMovementBehaviourTypeChangeEvent P_3)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		EnumPublicSealedvaAIGRSLKNFRAI7vUnique argument = P_3.GetArgument<EnumPublicSealedvaAIGRSLKNFRAI7vUnique>(0);
		P_1 = 1;
		return argument;
	}

	private static void TargetExceptionGetComponentStringTableStrings(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	public unsafe static void OnPostPlayerMovementBehaviourTypeChange(PlayerMovementBehaviourTypeChangeEvent @event)
	{
		int num = 4;
		int num2 = 4;
		num2 = 4;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)InternalApplicationIdentityHelperCkfinite[num])(ref num, ref num2, ref num3);
		}
		num2 = 4;
	}

	static PlayerMovementBehaviourTypeChangeEvent()
	{
		StoreTransactionDataSMALLRECT();
	}

	private unsafe static void StoreTransactionDataSMALLRECT()
	{
		InternalApplicationIdentityHelperCkfinite = new IntPtr[5];
		InternalApplicationIdentityHelperCkfinite[0] = (nint)(delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, EnumPublicSealedvaAIGRSLKNFRAI7vUnique>)(&LazyInitializerWdiContext);
		InternalApplicationIdentityHelperCkfinite[1] = (nint)(delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, EnumPublicSealedvaAIGRSLKNFRAI7vUnique, void>)(&AtanAttribute);
		InternalApplicationIdentityHelperCkfinite[2] = (nint)(delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, MethodEventContext, void>)(&setPartialTrustVisibilityLevelReflectionEmit);
		InternalApplicationIdentityHelperCkfinite[3] = (nint)(delegate*<ref int, ref int, ref int, PlayerMovementBehaviourTypeChangeEvent, void>)(&BneUnSAbsentOriginScheme);
		InternalApplicationIdentityHelperCkfinite[4] = (nint)(delegate*<ref int, ref int, ref int, void>)(&TargetExceptionGetComponentStringTableStrings);
	}
}
