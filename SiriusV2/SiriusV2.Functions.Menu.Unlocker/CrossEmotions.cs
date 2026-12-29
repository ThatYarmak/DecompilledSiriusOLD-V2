using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes.Shared.Models.Customization;
using UnityEngine;

namespace SiriusV2.Functions.Menu.Unlocker;

public class CrossEmotions
{
	public static bool IsUnlocked;

	private static IntPtr[] DebugFacilityMessageSpecialKey;

	private static void RunningContinuationListEnumerableTypeInfo(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_0 = 5;
	}

	private static void HasFalseValueReport(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_4.Current.allowedActorType = (EnumPublicSealedvaEXNECUSPITAN8vNEUnique)5;
		int num = (P_4.MoveNext() ? 1 : 0) * -2 + 6;
		P_0 = num;
	}

	private static void GetNextArgTypeCpblk(ref int P_0, ref int P_1, ref int P_2, CrossEmotions P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	private static void NullableTypeInfoTryParseExact(ref int P_0, ref int P_1, ref int P_2)
	{
		IsUnlocked = false;
		P_1 = 0;
	}

	private static void ToPointerStoreListValid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_1 = 15;
	}

	private static void etwLogBuiltinPowerUsersSid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		IsUnlocked = true;
		IEnumerator<CustomizationEmotionsInfo> enumerator = Object.FindObjectsOfType<CustomizationEmotionsInfo>().GetEnumerator();
		P_4 = enumerator;
		P_0 = 3;
	}

	public unsafe CrossEmotions()
	{
		int num = 14;
		int num2 = 14;
		num2 = 14;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, CrossEmotions, void>)DebugFacilityMessageSpecialKey[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 14;
	}

	private static void getIsPrivatenext(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_1 = 14;
		P_2 = 10;
	}

	private static void AssemblyTargetSite(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_1 = 11;
	}

	private static void StringResultHandlerAccountSchemaAdminsSid(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		int num = ((P_4 == null) ? 1 : 0) * 1 + 8;
		P_0 = num;
	}

	private static void CausalityRelationExtensibleClassFactory(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		int num = (P_4.MoveNext() ? 1 : 0) * -2 + 6;
		P_0 = num;
	}

	public unsafe static void Lock()
	{
		int num = 11;
		int num2 = 11;
		num2 = 11;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)DebugFacilityMessageSpecialKey[num])(ref num, ref num2, ref num3);
		}
		num2 = 11;
	}

	public unsafe static void Unlock()
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref SecondArgCount.getValueremoveTypeResolve);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 0;
		int num4 = 0;
		num4 = 0;
		int try0017_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		IEnumerator<CustomizationEmotionsInfo> enumerator = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0017_dispatch)
				{
				case 1027:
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
							num10 = *(int*)(ptr + 176 + num9 * 48 + 40 + num2);
							num11 = *(int*)(ptr + 176 + num9 * 48 + 16 + num2);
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
						int num13 = *(int*)(ptr + 176 + num12 * 48 + 8 + num2);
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
										num18 = *(int*)(ptr + num14 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 320 + num9 * 40 + 32 + num2);
											num7 = *(int*)(ptr + 320 + num9 * 40 + 16 + num2);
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
										num12 = *(int*)(ptr + 320 + num13 * 40 + num2);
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
									int num19 = (int)array[0];
									if (num19 != 0 && num19 != 2 && num19 == 1)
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
										num6 = *(int*)(ptr + num14 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 320 + num9 * 40 + 32 + num2);
											num11 = *(int*)(ptr + 320 + num9 * 40 + 16 + num2);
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
										num13 = *(int*)(ptr + 320 + num12 * 40 + num2);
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
								num22 = *(int*)(ptr + num14 + 40 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 40 + num2);
									if (4 != num8)
									{
										goto IL_06ec;
									}
									num7 = *(int*)(ptr + num6 + 16 + num2);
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
											num6 = *(int*)(ptr + num6 + 48 + num2);
											continue;
										}
									}
									goto IL_0754;
								}
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_061d;
							IL_06ec:
							if (2 != num8)
							{
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_0867;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[1] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 40 + num2);
							if (4 != num22)
							{
								goto IL_01d8;
							}
							num14 = *(int*)(ptr + num5 + 16 + num2);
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
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_0233;
						}
						goto IL_03e4;
						IL_03e4:
						array = (object[])array[4];
						ex = (Exception)array4[5];
						num23 = (int)array4[3];
						continue;
						IL_0754:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 72 + num2) + 72 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[7] = 0;
								array4[4] = array;
								array4[5] = ex;
								array4[3] = num15;
								array4[1] = num18;
								array4[0] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 16 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + num2);
								array4 = new object[8];
								array4[7] = 0;
								array4[4] = array;
								array4[5] = ex;
								array4[3] = num15;
								array4[1] = num9;
								array4[2] = num18;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 72 + num2);
						}
						break;
						IL_0233:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 72 + num2) + 72 + num2);
						num15 = (int)array4[3];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + num2);
								ex2 = (Exception)array4[5];
								array = (object[])array[4];
								array5 = new object[8];
								array5[7] = 0;
								array5[4] = array;
								array5[5] = array4[5];
								array5[3] = (int)array4[3];
								array5[1] = num13;
								array5[0] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 16 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + num2);
								array = (object[])array[4];
								array5 = new object[8];
								array5[7] = 0;
								array5[4] = array;
								array5[5] = array4[5];
								array5[3] = (int)array4[3];
								array5[1] = num19;
								array5[2] = num13;
								array5[0] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 72 + num2);
						}
						break;
						IL_0867:
						num24 = *(int*)(ptr + num6 + 56 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[7] = 0;
						array4[4] = array;
						array4[5] = ex;
						array4[3] = num15;
						array4[1] = num6;
						array4[0] = 1;
						array = array4;
						num3 = *(int*)(ptr + num6 + 56 + num2);
						break;
						IL_061d:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 16 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 72 + num2);
						}
						num18 = *(int*)(ptr + num12 + num2);
						array4 = new object[8];
						array4[7] = 0;
						array4[4] = array;
						array4[5] = ex;
						array4[3] = num15;
						array4[1] = -1;
						array4[2] = -1;
						array4[0] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + num2);
						break;
						IL_01d8:
						if (2 != num22)
						{
							goto IL_03e4;
						}
						num6 = *(int*)(ptr + num5 + 56 + num2);
						ex2 = (Exception)array4[5];
						array = (object[])array[4];
						array5 = new object[8];
						array5[7] = 0;
						array5[4] = array;
						array5[5] = array4[5];
						array5[3] = (int)array4[3];
						array5[1] = num5;
						array5[0] = 1;
						array = array5;
						num3 = *(int*)(ptr + num5 + 56 + num2);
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
					case 11:
						num4 = 0;
						return;
					case 15:
						num4 = 0;
						if ((int)array[7] != 1)
						{
							num10 = (int)array[2];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 72 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[1] + 72 + num2) + 72 + num2);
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
									array = (object[])array[4];
									object[] array4 = new object[8];
									array4[7] = 0;
									array4[4] = array;
									array4[5] = ex3;
									array4[1] = num10;
									array4[0] = 0;
									array = array4;
									num3 = *(int*)(ptr + num10 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 16 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + num2);
									array[1] = num9;
									array[0] = 2;
									num3 = *(int*)(ptr + num9 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 72 + num2);
							}
							continue;
						}
						num14 = (int)array[6];
						array = (object[])array[4];
						num27 = num14;
						break;
					case 14:
						num4 = 0;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)DebugFacilityMessageSpecialKey[num3])(ref num3, ref num4, ref num26, ex2, ref enumerator);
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
						num7 = *(int*)(ptr + 176 + num6 * 48 + 40 + num2);
						num8 = *(int*)(ptr + 176 + num6 * 48 + 16 + num2);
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
					num19 = *(int*)(ptr + 176 + num15 * 48 + 8 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 176 + num5 * 48 + 40 + num2);
						num22 = *(int*)(ptr + 176 + num5 * 48 + 16 + num2);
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
					num9 = *(int*)(ptr + 176 + num15 * 48 + 8 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 320 + num6 * 40 + 32 + num2);
						num8 = *(int*)(ptr + 320 + num6 * 40 + 16 + num2);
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
					num10 = *(int*)(ptr + 320 + num15 * 40 + num2);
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
								int num11 = *(int*)(ptr + num13 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 320 + num6 * 40 + 32 + num2);
									num14 = *(int*)(ptr + 320 + num6 * 40 + 16 + num2);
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
								num15 = *(int*)(ptr + 320 + num10 * 40 + num2);
								num29 = num15;
							}
							if (num28 == num29)
							{
								num15 = num19;
								while (num15 != num13)
								{
									if (num15 != -1)
									{
										num15 = *(int*)(ptr + num15 + 72 + num2);
										continue;
									}
									goto IL_0b13;
								}
								num3 = num27;
								break;
							}
							if ((int)array[1] == num9)
							{
								num3 = num27;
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
							goto IL_0bd8;
						}
						num3 = num27;
						break;
						IL_0b13:
						num10 = *(int*)(ptr + num13 + 16 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + num2);
							object[] array4 = new object[8];
							array4[7] = 1;
							array4[4] = array;
							array4[6] = num27;
							array4[1] = num10;
							array4[0] = 2;
							array = array4;
							num3 = *(int*)(ptr + num10 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 72 + num2);
						continue;
						IL_0bd8:
						num14 = *(int*)(ptr + num13 + 16 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + num2);
							object[] array4 = new object[8];
							array4[7] = 1;
							array4[4] = array;
							array4[6] = num27;
							array4[1] = num14;
							array4[0] = 2;
							array = array4;
							num3 = *(int*)(ptr + num14 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 72 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try0017_dispatch = 1027;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static void MemberAccesssetSelfAffectingProcessMgmt(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_1 = 11;
	}

	private static void getKeyAlgorithmwParamFlags(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		int num = ((!IsUnlocked) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private static void UnmanagedCodeEncoderNLS(ref int P_0, ref int P_1, ref int P_2)
	{
		int num = (IsUnlocked ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	private static void BytesUnknownTypeContainingContracts(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref IEnumerator<CustomizationEmotionsInfo> P_4)
	{
		P_4.Dispose();
		P_1 = 15;
	}

	private static void AllocateBufferFreeListEmptyDateTimeToken(ref int P_0, ref int P_1, ref int P_2)
	{
		P_1 = 0;
	}

	static CrossEmotions()
	{
		PARAMFLAGFHASDEFAULTsetReturnValue();
	}

	private unsafe static void PARAMFLAGFHASDEFAULTsetReturnValue()
	{
		DebugFacilityMessageSpecialKey = new IntPtr[15];
		DebugFacilityMessageSpecialKey[0] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&getKeyAlgorithmwParamFlags);
		DebugFacilityMessageSpecialKey[1] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&AssemblyTargetSite);
		DebugFacilityMessageSpecialKey[2] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&etwLogBuiltinPowerUsersSid);
		DebugFacilityMessageSpecialKey[3] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&RunningContinuationListEnumerableTypeInfo);
		DebugFacilityMessageSpecialKey[4] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&HasFalseValueReport);
		DebugFacilityMessageSpecialKey[5] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&CausalityRelationExtensibleClassFactory);
		DebugFacilityMessageSpecialKey[6] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&getIsPrivatenext);
		DebugFacilityMessageSpecialKey[7] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&StringResultHandlerAccountSchemaAdminsSid);
		DebugFacilityMessageSpecialKey[8] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&BytesUnknownTypeContainingContracts);
		DebugFacilityMessageSpecialKey[9] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&ToPointerStoreListValid);
		DebugFacilityMessageSpecialKey[10] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref IEnumerator<CustomizationEmotionsInfo>, void>)(&MemberAccesssetSelfAffectingProcessMgmt);
		DebugFacilityMessageSpecialKey[11] = (nint)(delegate*<ref int, ref int, ref int, void>)(&UnmanagedCodeEncoderNLS);
		DebugFacilityMessageSpecialKey[12] = (nint)(delegate*<ref int, ref int, ref int, void>)(&AllocateBufferFreeListEmptyDateTimeToken);
		DebugFacilityMessageSpecialKey[13] = (nint)(delegate*<ref int, ref int, ref int, void>)(&NullableTypeInfoTryParseExact);
		DebugFacilityMessageSpecialKey[14] = (nint)(delegate*<ref int, ref int, ref int, CrossEmotions, void>)(&GetNextArgTypeCpblk);
	}
}
