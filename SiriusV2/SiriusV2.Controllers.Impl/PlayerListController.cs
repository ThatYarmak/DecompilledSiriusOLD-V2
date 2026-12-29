using System;
using System.Runtime.CompilerServices;
using Il2CppGameModes.GameplayMode.Players;
using MelonLoader;
using SiriusV2.Events;
using SiriusV2.Events.Impl.Game.Player;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Native;

namespace SiriusV2.Controllers.Impl;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class PlayerListController : Controller
{
	private static IntPtr[] AssemblyAttributesGoHereMgetWindowTop;

	private static void getAsIgetDateTimeFormat(ref int P_0, ref int P_1, ref int P_2, PlayerListController P_3)
	{
		int num = ((!P_3.Initialized) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void MethodCallMessageWrapperStoreAssemblyEnumeration(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		NativePlayerController.PublishMatchPlayers();
		P_1 = 5;
		P_2 = 8;
	}

	private static Player CheckValueReadPermissionBeginCriticalRegion(ref int P_0, ref int P_1, ref int P_2)
	{
		Player selectedMatchPlayer = NativePlayerController.GetSelectedMatchPlayer();
		P_1 = 0;
		return selectedMatchPlayer;
	}

	private static void RemotingCachedDataDriveFormat(ref int P_0, ref int P_1, ref int P_2, PlayerListController P_3)
	{
		((Controller)P_3)._002Ector();
		P_1 = 0;
	}

	public unsafe static Player GetSelectedPlayer()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		Player result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, Player>)AssemblyAttributesGoHereMgetWindowTop[num])(ref num, ref num2, ref num3);
		}
		num2 = 9;
		return result;
	}

	private static void setCachePathLSATRANSLATEDSID(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		P_1 = 0;
	}

	public unsafe PlayerListController()
	{
		int num = 10;
		int num2 = 10;
		num2 = 10;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, PlayerListController, void>)AssemblyAttributesGoHereMgetWindowTop[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 10;
	}

	private unsafe static void GetHostSuppliedAppDomainEvidenceTypesDeploymentId(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		P_4 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(30, 1);
		object obj;
		object value = (obj = new char[30]);
		P_6 = obj;
		((short[])P_6)[0] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[0] ^ 2);
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[1] ^ 0xA6);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[2] ^ 0x16);
		((short[])P_6)[3] = 101;
		((short[])P_6)[4] = 112;
		((short[])P_6)[5] = 116;
		((short[])P_6)[6] = 105;
		((short[])P_6)[7] = 111;
		((short[])P_6)[8] = 110;
		((short[])P_6)[9] = 32;
		((short[])P_6)[10] = 119;
		((short[])P_6)[11] = 104;
		((short[])P_6)[12] = 101;
		((short[])P_6)[13] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[13] ^ 0xDB);
		((short[])P_6)[14] = 32;
		((short[])P_6)[15] = 97;
		((short[])P_6)[16] = 100;
		((short[])P_6)[17] = 100;
		((short[])P_6)[18] = 105;
		((short[])P_6)[19] = 110;
		((short[])P_6)[20] = 103;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[21] ^ 0x3A);
		((short[])P_6)[22] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[22] ^ 0x40);
		((short[])P_6)[23] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[23] ^ 9);
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[24] ^ 0x70);
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[25] ^ 0x4B);
		((short[])P_6)[26] = 101;
		((short[])P_6)[27] = 114;
		((short[])P_6)[28] = 58;
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref TrimStartLimitCount.FormatProviderEnsureByteCapacity))[29] ^ 0x61);
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_4);
		logger.Error(P_5.ToStringAndClear());
		P_1 = 9;
		P_2 = 5;
	}

	private static void RunAndSavegetBestFitMapping(ref int P_0, ref int P_1, ref int P_2, PlayerListController P_3)
	{
		EventManager.Subscribe<AddPlayerEvent>(setEnvoySinksEnd);
		EventManager.Subscribe<RemovePlayerEvent>(getDeploymentProviderCodebaseDateWordToken);
		P_3.Initialized = true;
		P_1 = 4;
	}

	private unsafe static void AdminSpinCount(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		P_4 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_5 = new DefaultInterpolatedStringHandler(32, 1);
		object obj;
		object value = (obj = new char[32]);
		P_6 = obj;
		((short[])P_6)[0] = 69;
		((short[])P_6)[1] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[1] ^ 0x32);
		((short[])P_6)[2] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[2] ^ 0x27);
		((short[])P_6)[3] = 101;
		((short[])P_6)[4] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[4] ^ 0x96);
		((short[])P_6)[5] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[5] ^ 0x58);
		((short[])P_6)[6] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[6] ^ 0x7E);
		((short[])P_6)[7] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[7] ^ 0x7B);
		((short[])P_6)[8] = 110;
		((short[])P_6)[9] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[9] ^ 0xBB);
		((short[])P_6)[10] = 119;
		((short[])P_6)[11] = 104;
		((short[])P_6)[12] = 101;
		((short[])P_6)[13] = 110;
		((short[])P_6)[14] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[14] ^ 0x4D);
		((short[])P_6)[15] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[15] ^ 0x40);
		((short[])P_6)[16] = 101;
		((short[])P_6)[17] = 109;
		((short[])P_6)[18] = 111;
		((short[])P_6)[19] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[19] ^ 0xF1);
		((short[])P_6)[20] = 105;
		((short[])P_6)[21] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[21] ^ 0xB1);
		((short[])P_6)[22] = 103;
		((short[])P_6)[23] = 32;
		((short[])P_6)[24] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[24] ^ 0xFD);
		((short[])P_6)[25] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[25] ^ 0x36);
		((short[])P_6)[26] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[26] ^ 0x19);
		((short[])P_6)[27] = 121;
		((short[])P_6)[28] = 101;
		((short[])P_6)[29] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[29] ^ 0x5B);
		((short[])P_6)[30] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[30] ^ 0x72);
		((short[])P_6)[31] = (short)(((byte*)Unsafe.AsPointer(ref setObjectAceFlagsgetUserEntryPoint.getGrantedSetResWFile))[31] ^ 0x52);
		P_5.AppendLiteral(new string((char[]?)value));
		P_5.AppendFormatted(P_4);
		logger.Error(P_5.ToStringAndClear());
		P_1 = 5;
		P_2 = 8;
	}

	private static void DelayPromiseRSAPKCSSignatureDescription(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		P_1 = 0;
	}

	private static void pFqbnGetObjectUri(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Exception P_4, ref DefaultInterpolatedStringHandler P_5, ref object P_6)
	{
		NativePlayerController.PublishMatchPlayers();
		P_1 = 9;
		P_2 = 5;
	}

	private unsafe static void getDeploymentProviderCodebaseDateWordToken(RemovePlayerEvent e)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref InTypeFixedCountFlagIsFinalizingForUnload.ContractOptionAttributeReAllocHGlobal);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 6;
		int num4 = 6;
		num4 = 6;
		int try0017_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0017_dispatch)
				{
				case 702:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 1;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 160 + num9 * 40 + 8 + num2);
							num11 = *(int*)(ptr + 160 + num9 * 40 + 24 + num2);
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
								if ((int)array[3] == 0)
								{
									int num16 = (int)array[0];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 32 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 240 + num9 * 64 + 24 + num2);
											num7 = *(int*)(ptr + 240 + num9 * 64 + 48 + num2);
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
										num12 = *(int*)(ptr + 240 + num13 * 64 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[6];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[4];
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
										num6 = *(int*)(ptr + num14 + 32 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 240 + num9 * 64 + 24 + num2);
											num11 = *(int*)(ptr + 240 + num9 * 64 + 48 + num2);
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
										num13 = *(int*)(ptr + 240 + num12 * 64 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[6];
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
									num8 = *(int*)(ptr + num6 + 64 + num2);
									if (1 != num8)
									{
										goto IL_05ad;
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
											num6 = *(int*)(ptr + num6 + 40 + num2);
											continue;
										}
									}
									goto IL_0612;
								}
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_04db;
							IL_05ad:
							if (3 != num8)
							{
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_072e;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[0] + 40 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 64 + num2);
							if (1 != num22)
							{
								goto IL_008d;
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
								if (!((Type)obj2).IsInstanceOfType(array4[2]))
								{
									num5 = *(int*)(ptr + num5 + 40 + num2);
									continue;
								}
							}
							goto IL_00e5;
						}
						goto IL_029f;
						IL_029f:
						array = (object[])array[6];
						ex = (Exception)array4[2];
						num23 = (int)array4[5];
						continue;
						IL_0612:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 32 + num2) + 24 + num2);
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
								array4[6] = array;
								array4[2] = ex;
								array4[5] = num15;
								array4[0] = num18;
								array4[4] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + 48 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 48 + num2);
								array4 = new object[8];
								array4[3] = 1;
								array4[6] = array;
								array4[2] = ex;
								array4[5] = num15;
								array4[0] = num9;
								array4[1] = num18;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 48 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 24 + num2);
						}
						break;
						IL_00e5:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 32 + num2) + 24 + num2);
						num15 = (int)array4[5];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 48 + num2);
								ex2 = (Exception)array4[2];
								array = (object[])array[6];
								array5 = new object[8];
								array5[3] = 1;
								array5[6] = array;
								array5[2] = array4[2];
								array5[5] = (int)array4[5];
								array5[0] = num13;
								array5[4] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + 48 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 48 + num2);
								array = (object[])array[6];
								array5 = new object[8];
								array5[3] = 1;
								array5[6] = array;
								array5[2] = array4[2];
								array5[5] = (int)array4[5];
								array5[0] = num19;
								array5[1] = num13;
								array5[4] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 48 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 24 + num2);
						}
						break;
						IL_072e:
						num24 = *(int*)(ptr + num6 + 24 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[3] = 1;
						array4[6] = array;
						array4[2] = ex;
						array4[5] = num15;
						array4[0] = num6;
						array4[4] = 2;
						array = array4;
						num3 = *(int*)(ptr + num6 + 24 + num2);
						break;
						IL_04db:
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
						num18 = *(int*)(ptr + num12 + 48 + num2);
						array4 = new object[8];
						array4[3] = 1;
						array4[6] = array;
						array4[2] = ex;
						array4[5] = num15;
						array4[0] = -1;
						array4[1] = -1;
						array4[4] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + 48 + num2);
						break;
						IL_008d:
						if (3 != num22)
						{
							goto IL_029f;
						}
						num6 = *(int*)(ptr + num5 + 24 + num2);
						ex2 = (Exception)array4[2];
						array = (object[])array[6];
						array5 = new object[8];
						array5[3] = 1;
						array5[6] = array;
						array5[2] = array4[2];
						array5[5] = (int)array4[5];
						array5[0] = num5;
						array5[4] = 2;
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
						num4 = 6;
						return;
					case 5:
					{
						num4 = 6;
						int num14 = num26;
						int num27 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 1;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 160 + num6 * 40 + 8 + num2);
							num8 = *(int*)(ptr + 160 + num6 * 40 + 24 + num2);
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
						int num19 = *(int*)(ptr + 160 + num15 * 40 + num2);
						int num13 = num19;
						num8 = num27;
						num7 = 0;
						num6 = 1;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 160 + num5 * 40 + 8 + num2);
							num22 = *(int*)(ptr + 160 + num5 * 40 + 24 + num2);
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
						int num9 = *(int*)(ptr + 160 + num15 * 40 + num2);
						num19 = num9;
						num22 = num27;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 240 + num6 * 64 + 24 + num2);
							num8 = *(int*)(ptr + 240 + num6 * 64 + 48 + num2);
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
						int num10 = *(int*)(ptr + 240 + num15 * 64 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[3] != 0)
							{
								int num28 = (int)array[0];
								int num29;
								if (num13 == -1)
								{
									num29 = -1;
								}
								else
								{
									int num11 = *(int*)(ptr + num13 + 32 + num2);
									num8 = 0;
									num7 = 2;
									while (true)
									{
										num6 = (num8 + num7) / 2;
										num5 = *(int*)(ptr + 240 + num6 * 64 + 24 + num2);
										num14 = *(int*)(ptr + 240 + num6 * 64 + 48 + num2);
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
									num15 = *(int*)(ptr + 240 + num10 * 64 + num2);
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
										goto IL_09d7;
									}
									num3 = num27;
									break;
								}
								if ((int)array[0] == num9)
								{
									num3 = num27;
									break;
								}
								array = (object[])array[6];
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
								goto IL_0a9f;
							}
							num3 = num27;
							break;
							IL_09d7:
							num10 = *(int*)(ptr + num13 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 48 + num2);
								object[] array4 = new object[8];
								array4[3] = 0;
								array4[6] = array;
								array4[7] = num27;
								array4[0] = num10;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num10 + 48 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
							continue;
							IL_0a9f:
							num14 = *(int*)(ptr + num13 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 48 + num2);
								object[] array4 = new object[8];
								array4[3] = 0;
								array4[6] = array;
								array4[7] = num27;
								array4[0] = num14;
								array4[4] = 1;
								array = array4;
								num3 = *(int*)(ptr + num14 + 48 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)AssemblyAttributesGoHereMgetWindowTop[num3])(ref num3, ref num4, ref num26, ex2, ref ex3, ref defaultInterpolatedStringHandler, ref obj3);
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
					try0017_dispatch = 702;
					continue;
				}
				throw ex4;
			}
		}
	}

	public unsafe override void Initialize()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 4)
		{
			((delegate*<ref int, ref int, ref int, PlayerListController, void>)AssemblyAttributesGoHereMgetWindowTop[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private unsafe static void setEnvoySinksEnd(AddPlayerEvent e)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref DllImportAttributegetAsDispatch.FUNCSTATICBeginFinallyBlock);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 3;
		int num4 = 3;
		num4 = 3;
		int try0017_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0017_dispatch)
				{
				case 705:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 1;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 144 + num9 * 56 + 8 + num2);
							num11 = *(int*)(ptr + 144 + num9 * 56 + 32 + num2);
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
						int num13 = *(int*)(ptr + 144 + num12 * 56 + 24 + num2);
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
									int num16 = (int)array[3];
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
											num8 = *(int*)(ptr + 256 + num9 * 80 + 16 + num2);
											num7 = *(int*)(ptr + 256 + num9 * 80 + 48 + num2);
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
										num12 = *(int*)(ptr + 256 + num13 * 80 + 32 + num2);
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
									int num19 = (int)array[7];
									if (num19 != 1 && num19 != 0 && num19 == 2)
									{
										break;
									}
									int num20 = (int)array[3];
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
											num10 = *(int*)(ptr + 256 + num9 * 80 + 16 + num2);
											num11 = *(int*)(ptr + 256 + num9 * 80 + 48 + num2);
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
										num13 = *(int*)(ptr + 256 + num12 * 80 + 32 + num2);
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
								num22 = *(int*)(ptr + num14 + 32 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 56 + num2);
									if (1 != num8)
									{
										goto IL_05ba;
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
											num6 = *(int*)(ptr + num6 + 8 + num2);
											continue;
										}
									}
									goto IL_0620;
								}
								num14 = *(int*)(ptr + num14 + 8 + num2);
								continue;
							}
							goto IL_04e7;
							IL_05ba:
							if (3 != num8)
							{
								num14 = *(int*)(ptr + num14 + 8 + num2);
								continue;
							}
							goto IL_073d;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[3] + 8 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 56 + num2);
							if (1 != num22)
							{
								goto IL_008d;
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
								if (!((Type)obj2).IsInstanceOfType(array4[2]))
								{
									num5 = *(int*)(ptr + num5 + 8 + num2);
									continue;
								}
							}
							goto IL_00e7;
						}
						goto IL_02a2;
						IL_02a2:
						array = (object[])array[5];
						ex = (Exception)array4[2];
						num23 = (int)array4[0];
						continue;
						IL_0620:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 16 + num2) + 8 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 80 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[1] = 1;
								array4[5] = array;
								array4[2] = ex;
								array4[0] = num15;
								array4[3] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 80 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 24 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 80 + num2);
								array4 = new object[8];
								array4[1] = 1;
								array4[5] = array;
								array4[2] = ex;
								array4[0] = num15;
								array4[3] = num9;
								array4[6] = num18;
								array4[7] = 0;
								array = array4;
								num3 = *(int*)(ptr + num9 + 80 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 8 + num2);
						}
						break;
						IL_00e7:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 16 + num2) + 8 + num2);
						num15 = (int)array4[0];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 80 + num2);
								ex2 = (Exception)array4[2];
								array = (object[])array[5];
								array5 = new object[8];
								array5[1] = 1;
								array5[5] = array;
								array5[2] = array4[2];
								array5[0] = (int)array4[0];
								array5[3] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 80 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 24 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 80 + num2);
								array = (object[])array[5];
								array5 = new object[8];
								array5[1] = 1;
								array5[5] = array;
								array5[2] = array4[2];
								array5[0] = (int)array4[0];
								array5[3] = num19;
								array5[6] = num13;
								array5[7] = 0;
								array = array5;
								num3 = *(int*)(ptr + num19 + 80 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 8 + num2);
						}
						break;
						IL_073d:
						num24 = *(int*)(ptr + num6 + 24 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[1] = 1;
						array4[5] = array;
						array4[2] = ex;
						array4[0] = num15;
						array4[3] = num6;
						array4[7] = 2;
						array = array4;
						num3 = *(int*)(ptr + num6 + 24 + num2);
						break;
						IL_04e7:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 24 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 8 + num2);
						}
						num18 = *(int*)(ptr + num12 + 80 + num2);
						array4 = new object[8];
						array4[1] = 1;
						array4[5] = array;
						array4[2] = ex;
						array4[0] = num15;
						array4[3] = -1;
						array4[6] = -1;
						array4[7] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 80 + num2);
						break;
						IL_008d:
						if (3 != num22)
						{
							goto IL_02a2;
						}
						num6 = *(int*)(ptr + num5 + 24 + num2);
						ex2 = (Exception)array4[2];
						array = (object[])array[5];
						array5 = new object[8];
						array5[1] = 1;
						array5[5] = array;
						array5[2] = array4[2];
						array5[0] = (int)array4[0];
						array5[3] = num5;
						array5[7] = 2;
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
						num4 = 3;
						return;
					case 9:
					{
						num4 = 3;
						int num14 = num26;
						int num27 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 1;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 144 + num6 * 56 + 8 + num2);
							num8 = *(int*)(ptr + 144 + num6 * 56 + 32 + num2);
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
						int num19 = *(int*)(ptr + 144 + num15 * 56 + 24 + num2);
						int num13 = num19;
						num8 = num27;
						num7 = 0;
						num6 = 1;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 144 + num5 * 56 + 8 + num2);
							num22 = *(int*)(ptr + 144 + num5 * 56 + 32 + num2);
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
						int num9 = *(int*)(ptr + 144 + num15 * 56 + 24 + num2);
						num19 = num9;
						num22 = num27;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 256 + num6 * 80 + 16 + num2);
							num8 = *(int*)(ptr + 256 + num6 * 80 + 48 + num2);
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
						int num10 = *(int*)(ptr + 256 + num15 * 80 + 32 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[1] != 0)
							{
								int num28 = (int)array[3];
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
										num5 = *(int*)(ptr + 256 + num6 * 80 + 16 + num2);
										num14 = *(int*)(ptr + 256 + num6 * 80 + 48 + num2);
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
									num15 = *(int*)(ptr + 256 + num10 * 80 + 32 + num2);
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
										goto IL_09f1;
									}
									num3 = num27;
									break;
								}
								if ((int)array[3] == num9)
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
									num22 = *(int*)(ptr + num22 + 8 + num2);
									continue;
								}
								goto IL_0aba;
							}
							num3 = num27;
							break;
							IL_09f1:
							num10 = *(int*)(ptr + num13 + 24 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + 80 + num2);
								object[] array4 = new object[8];
								array4[1] = 0;
								array4[5] = array;
								array4[4] = num27;
								array4[3] = num10;
								array4[7] = 0;
								array = array4;
								num3 = *(int*)(ptr + num10 + 80 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 8 + num2);
							continue;
							IL_0aba:
							num14 = *(int*)(ptr + num13 + 24 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + 80 + num2);
								object[] array4 = new object[8];
								array4[1] = 0;
								array4[5] = array;
								array4[4] = num27;
								array4[3] = num14;
								array4[7] = 0;
								array = array4;
								num3 = *(int*)(ptr + num14 + 80 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 8 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)AssemblyAttributesGoHereMgetWindowTop[num3])(ref num3, ref num4, ref num26, ex2, ref ex3, ref defaultInterpolatedStringHandler, ref obj3);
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
					try0017_dispatch = 705;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void getLabelUseMachineKeyStore(ref int P_0, ref int P_1, ref int P_2, PlayerListController P_3)
	{
		P_1 = 4;
	}

	static PlayerListController()
	{
		GetSourceRangeGetReturnValue();
	}

	private unsafe static void GetSourceRangeGetReturnValue()
	{
		AssemblyAttributesGoHereMgetWindowTop = new IntPtr[11];
		AssemblyAttributesGoHereMgetWindowTop[0] = (nint)(delegate*<ref int, ref int, ref int, PlayerListController, void>)(&getAsIgetDateTimeFormat);
		AssemblyAttributesGoHereMgetWindowTop[1] = (nint)(delegate*<ref int, ref int, ref int, PlayerListController, void>)(&getLabelUseMachineKeyStore);
		AssemblyAttributesGoHereMgetWindowTop[2] = (nint)(delegate*<ref int, ref int, ref int, PlayerListController, void>)(&RunAndSavegetBestFitMapping);
		AssemblyAttributesGoHereMgetWindowTop[3] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&pFqbnGetObjectUri);
		AssemblyAttributesGoHereMgetWindowTop[4] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&GetHostSuppliedAppDomainEvidenceTypesDeploymentId);
		AssemblyAttributesGoHereMgetWindowTop[5] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&DelayPromiseRSAPKCSSignatureDescription);
		AssemblyAttributesGoHereMgetWindowTop[6] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&MethodCallMessageWrapperStoreAssemblyEnumeration);
		AssemblyAttributesGoHereMgetWindowTop[7] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&AdminSpinCount);
		AssemblyAttributesGoHereMgetWindowTop[8] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Exception, ref DefaultInterpolatedStringHandler, ref object, void>)(&setCachePathLSATRANSLATEDSID);
		AssemblyAttributesGoHereMgetWindowTop[9] = (nint)(delegate*<ref int, ref int, ref int, Player>)(&CheckValueReadPermissionBeginCriticalRegion);
		AssemblyAttributesGoHereMgetWindowTop[10] = (nint)(delegate*<ref int, ref int, ref int, PlayerListController, void>)(&RemotingCachedDataDriveFormat);
	}
}
