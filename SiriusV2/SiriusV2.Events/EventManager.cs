using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MelonLoader;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;

namespace SiriusV2.Events;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class EventManager
{
	private static readonly Dictionary<Type, List<Delegate>> ServerObjectTerminatorSinkMachineKeyset;

	private static IntPtr[] NumEndNotImplementedException;

	public unsafe static void Clear()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 1)
		{
			((delegate*<ref int, ref int, ref int, void>)NumEndNotImplementedException[num])(ref num, ref num2, ref num3);
		}
		num2 = 0;
	}

	unsafe static EventManager()
	{
		getIsEnumCreateReference();
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)NumEndNotImplementedException[num])(ref num, ref num2, ref num3);
		}
		num2 = 1;
	}

	private static void IBindableVectorDefineByValArray(ref int P_0, ref int P_1, ref int P_2)
	{
		ServerObjectTerminatorSinkMachineKeyset = new Dictionary<Type, List<Delegate>>();
		P_1 = 0;
	}

	public static void Unsubscribe<[GetPrimeHSTRINGHEADER(0)] T>(Action<T> handler) where T : Event
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int[] array = new int[14];
		array[7] = 1;
		array[6] = 2;
		array[9] = 3;
		array[8] = 4;
		array[11] = 5;
		array[10] = 6;
		array[13] = 7;
		Type typeFromHandle = default;
		List<Delegate> value = default;
		while (num2 != 0)
		{
			switch (array[num + 0])
			{
			default:
			{
				int num3 = ((handler != null) ? 1 : 0) * 3 + 6;
				num = num3;
				break;
			}
			case 2:
				num2 = 0;
				break;
			case 3:
			{
				typeFromHandle = typeof(T);
				int num3 = (ServerObjectTerminatorSinkMachineKeyset.TryGetValue(typeFromHandle, out value) ? 1 : 0) * 3 + 8;
				num = num3;
				break;
			}
			case 4:
				num2 = 0;
				break;
			case 5:
			{
				value.Remove(handler);
				int num3 = ((value.Count != 0) ? 1 : 0) * 3 + 10;
				num = num3;
				break;
			}
			case 6:
				ServerObjectTerminatorSinkMachineKeyset.Remove(typeFromHandle);
				num2 = 0;
				break;
			case 7:
				num2 = 0;
				break;
			case 0:
				return;
			}
		}
		num2 = 7;
	}

	public unsafe static void Call<[GetPrimeHSTRINGHEADER(0)] T>(T @event) where T : Event
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref PARAMFLAGFRETVALRemoveAuditRuleAll.KeepAliveSynchronizedList);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 7;
		int num4 = 7;
		num4 = 7;
		int[] array = new int[17];
		array[7] = 1;
		array[6] = 2;
		array[9] = 3;
		array[8] = 4;
		array[11] = 5;
		array[10] = 6;
		array[13] = 7;
		array[12] = 8;
		array[14] = 9;
		array[15] = 10;
		array[16] = 11;
		int try0062_dispatch = -1;
		int num6 = default;
		object[] array2 = default;
		List<Delegate> value = default;
		Delegate[] array4 = default;
		int num22 = default;
		Delegate obj = default;
		Exception ex2 = default;
		Exception ex3 = default;
		int num23 = default;
		Type[] array5 = default;
		RuntimeTypeHandle[] array6 = default;
		int num24 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0062_dispatch)
				{
				case 1140:
					goto IL_0474;
				}
				goto IL_0062_2;
				IL_0062_2:
				int num14;
				int num10;
				int num5;
				int num11;
				int num8;
				int num16;
				int num9;
				int num13;
				int num12;
				int num21;
				int num18;
				int num17;
				object[] array3;
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 7;
						return;
					case 4:
					{
						num4 = 7;
						num5 = num6;
						int num7 = num5;
						num8 = num3;
						num9 = num8;
						num5 = 0;
						num10 = 2;
						while (true)
						{
							num11 = (num5 + num10) / 2;
							num12 = *(int*)(ptr + 144 + num11 * 56 + 40 + num2);
							num13 = *(int*)(ptr + 144 + num11 * 56 + num2);
							if (num9 < num12 + num13)
							{
								if (num12 <= num9)
								{
									break;
								}
								num10 = num11 - 1;
							}
							else
							{
								num5 = num11 + 1;
							}
						}
						num14 = num11;
						int num15 = *(int*)(ptr + 144 + num14 * 56 + 24 + num2);
						num16 = num15;
						num13 = num7;
						num12 = 0;
						num11 = 2;
						while (true)
						{
							num10 = (num12 + num11) / 2;
							num5 = *(int*)(ptr + 144 + num10 * 56 + 40 + num2);
							num9 = *(int*)(ptr + 144 + num10 * 56 + num2);
							if (num13 < num5 + num9)
							{
								if (num5 <= num13)
								{
									break;
								}
								num11 = num10 - 1;
							}
							else
							{
								num12 = num10 + 1;
							}
						}
						num14 = num10;
						num17 = *(int*)(ptr + 144 + num14 * 56 + 24 + num2);
						num15 = num17;
						num9 = num7;
						num5 = 0;
						num10 = 2;
						while (true)
						{
							num11 = (num5 + num10) / 2;
							num12 = *(int*)(ptr + 312 + num11 * 72 + 56 + num2);
							num13 = *(int*)(ptr + 312 + num11 * 72 + 8 + num2);
							if (num9 < num12 + num13)
							{
								if (num12 <= num9)
								{
									break;
								}
								num10 = num11 - 1;
							}
							else
							{
								num5 = num11 + 1;
							}
						}
						num14 = num11;
						num18 = *(int*)(ptr + 312 + num14 * 72 + 32 + num2);
						num17 = num18;
						while (true)
						{
							if (array2 != null && (int)array2[6] != 1)
							{
								int num19 = (int)array2[3];
								int num20;
								if (num16 == -1)
								{
									num20 = -1;
								}
								else
								{
									num21 = *(int*)(ptr + num16 + 48 + num2);
									num13 = 0;
									num12 = 2;
									while (true)
									{
										num11 = (num13 + num12) / 2;
										num10 = *(int*)(ptr + 312 + num11 * 72 + 56 + num2);
										num5 = *(int*)(ptr + 312 + num11 * 72 + 8 + num2);
										if (num21 < num10 + num5)
										{
											if (num10 <= num21)
											{
												break;
											}
											num12 = num11 - 1;
										}
										else
										{
											num13 = num11 + 1;
										}
									}
									num18 = num11;
									num14 = *(int*)(ptr + 312 + num18 * 72 + 32 + num2);
									num20 = num14;
								}
								if (num19 == num20)
								{
									num14 = num15;
									while (num14 != num16)
									{
										if (num14 != -1)
										{
											num14 = *(int*)(ptr + num14 + 64 + num2);
											continue;
										}
										goto IL_0b9f;
									}
									num3 = num7;
									break;
								}
								if ((int)array2[3] == num17)
								{
									num3 = num7;
									break;
								}
								array2 = (object[])array2[1];
								continue;
							}
							num9 = num15;
							while (num9 != num16)
							{
								if (num9 != -1)
								{
									num9 = *(int*)(ptr + num9 + 64 + num2);
									continue;
								}
								goto IL_0c6a;
							}
							num3 = num7;
							break;
							IL_0b9f:
							num18 = *(int*)(ptr + num16 + 32 + num2);
							if (num18 != -1)
							{
								num9 = *(int*)(ptr + num18 + 40 + num2);
								array3 = new object[8];
								array3[6] = 1;
								array3[1] = array2;
								array3[2] = num7;
								array3[3] = num18;
								array3[5] = 2;
								array2 = array3;
								num3 = *(int*)(ptr + num18 + 40 + num2);
								break;
							}
							num16 = *(int*)(ptr + num16 + 64 + num2);
							continue;
							IL_0c6a:
							num5 = *(int*)(ptr + num16 + 32 + num2);
							if (num5 != -1)
							{
								num10 = *(int*)(ptr + num5 + 40 + num2);
								array3 = new object[8];
								array3[6] = 1;
								array3[1] = array2;
								array3[2] = num7;
								array3[3] = num5;
								array3[5] = 2;
								array2 = array3;
								num3 = *(int*)(ptr + num5 + 40 + num2);
								break;
							}
							num16 = *(int*)(ptr + num16 + 64 + num2);
						}
						continue;
					}
					}
					switch (array[num3 + 0])
					{
					default:
						num5 = ((@event != null) ? 1 : 0) * 3 + 6;
						num3 = num5;
						continue;
					case 2:
					{
						object obj2;
						object value2 = (obj2 = new char[5]);
						((short[])obj2)[0] = 101;
						((short[])obj2)[1] = 118;
						((short[])obj2)[2] = (short)(((byte*)Unsafe.AsPointer(ref ApplicationDirectoryFindMembers.setURIVARFLAGFREADONLY))[2] ^ 0x43);
						((short[])obj2)[3] = 110;
						((short[])obj2)[4] = 116;
						throw new ArgumentNullException(new string((char[]?)value2));
					}
					case 3:
						num5 = (ServerObjectTerminatorSinkMachineKeyset.TryGetValue(typeof(T), out value) ? 1 : 0) * 3 + 8;
						num3 = num5;
						continue;
					case 4:
						num4 = 0;
						continue;
					case 5:
						array4 = value.ToArray();
						num22 = 0;
						num3 = 15;
						continue;
					case 6:
						obj = array4[num22];
						num3 = 13;
						continue;
					case 7:
						((Action<T>)obj)(@event);
						num4 = 4;
						num6 = 14;
						continue;
					case 8:
					{
						Exception ex = ex2;
						Melon<Mod>.Logger.Error((object)ex);
						num4 = 4;
						num6 = 14;
						continue;
					}
					case 9:
						num22++;
						num5 = ((num22 < array4.Length) ? 1 : 0) * -6 + 16;
						num3 = num5;
						continue;
					case 10:
						num5 = ((num22 < array4.Length) ? 1 : 0) * -6 + 16;
						num3 = num5;
						continue;
					case 11:
						num4 = 0;
						continue;
					case 0:
						break;
					}
					break;
				}
				goto IL_0209;
				IL_0455:
				array2 = (object[])array2[1];
				ex3 = (Exception)array3[7];
				num23 = (int)array3[4];
				goto IL_0474;
				IL_0209:
				array3 = array2;
				num10 = *(int*)(ptr + (int)array3[3] + 32 + num2);
				while (num10 != -1)
				{
					num9 = *(int*)(ptr + num10 + 8 + num2);
					if (4 != num9)
					{
						goto IL_023d;
					}
					num5 = *(int*)(ptr + num10 + 24 + num2);
					if (num5 != -1)
					{
						object obj3 = array5[num5];
						if (obj3 == null)
						{
							array5[num5] = Type.GetTypeFromHandle(array6[num5]);
							obj3 = array5[num5];
						}
						if (!((Type)obj3).IsInstanceOfType(array3[7]))
						{
							num10 = *(int*)(ptr + num10 + 32 + num2);
							continue;
						}
					}
					goto IL_0298;
				}
				goto IL_0455;
				IL_0298:
				num16 = num10;
				num8 = *(int*)(ptr + *(int*)(ptr + num16 + 48 + num2) + 64 + num2);
				num14 = (int)array3[4];
				object[] array7;
				while (true)
				{
					if (num14 == num8)
					{
						num11 = *(int*)(ptr + num16 + 40 + num2);
						ex2 = (Exception)array3[7];
						array2 = (object[])array2[1];
						array7 = new object[8];
						array7[6] = 0;
						array7[1] = array2;
						array7[7] = array3[7];
						array7[4] = (int)array3[4];
						array7[3] = num16;
						array7[5] = 1;
						array2 = array7;
						num3 = *(int*)(ptr + num16 + 40 + num2);
						break;
					}
					int num15 = *(int*)(ptr + num14 + 32 + num2);
					if (num15 != -1)
					{
						num11 = *(int*)(ptr + num15 + 40 + num2);
						array2 = (object[])array2[1];
						array7 = new object[8];
						array7[6] = 0;
						array7[1] = array2;
						array7[7] = array3[7];
						array7[4] = (int)array3[4];
						array7[3] = num15;
						array7[0] = num16;
						array7[5] = 2;
						array2 = array7;
						num3 = *(int*)(ptr + num15 + 40 + num2);
						break;
					}
					num14 = *(int*)(ptr + num14 + 64 + num2);
				}
				goto IL_0062_2;
				IL_0696:
				num16 = num14;
				while (true)
				{
					if (num16 == -1)
					{
						num24 = 1;
						throw ex3;
					}
					num8 = *(int*)(ptr + num16 + 32 + num2);
					if (num8 != -1)
					{
						break;
					}
					num16 = *(int*)(ptr + num16 + 64 + num2);
				}
				int num25 = *(int*)(ptr + num8 + 40 + num2);
				array3 = new object[8];
				array3[6] = 0;
				array3[1] = array2;
				array3[7] = ex3;
				array3[4] = num14;
				array3[3] = -1;
				array3[0] = -1;
				array3[5] = 1;
				array2 = array3;
				num3 = *(int*)(ptr + num8 + 40 + num2);
				goto IL_0062_2;
				IL_08f0:
				int num26 = *(int*)(ptr + num11 + 56 + num2);
				ex2 = ex3;
				array3 = new object[8];
				array3[6] = 0;
				array3[1] = array2;
				array3[7] = ex3;
				array3[4] = num14;
				array3[3] = num11;
				array3[5] = 0;
				array2 = array3;
				num3 = *(int*)(ptr + num11 + 56 + num2);
				goto IL_0062_2;
				IL_023d:
				if (0 != num9)
				{
					goto IL_0455;
				}
				num11 = *(int*)(ptr + num10 + 56 + num2);
				ex2 = (Exception)array3[7];
				array2 = (object[])array2[1];
				array7 = new object[8];
				array7[6] = 0;
				array7[1] = array2;
				array7[7] = array3[7];
				array7[4] = (int)array3[4];
				array7[3] = num10;
				array7[5] = 0;
				array2 = array7;
				num3 = *(int*)(ptr + num10 + 56 + num2);
				goto IL_0062_2;
				IL_0474:
				num10 = num3;
				num11 = num10;
				num12 = 0;
				num13 = 2;
				while (true)
				{
					num17 = (num12 + num13) / 2;
					num18 = *(int*)(ptr + 144 + num17 * 56 + 40 + num2);
					num21 = *(int*)(ptr + 144 + num17 * 56 + num2);
					if (num11 < num18 + num21)
					{
						if (num18 <= num11)
						{
							break;
						}
						num13 = num17 - 1;
					}
					else
					{
						num12 = num17 + 1;
					}
				}
				num8 = num17;
				num16 = *(int*)(ptr + 144 + num8 * 56 + 24 + num2);
				num5 = num16;
				num14 = num5;
				while (true)
				{
					if (array2 != null)
					{
						if ((int)array2[6] == 1)
						{
							int num27 = (int)array2[3];
							int num28;
							if (num5 == -1)
							{
								num28 = -1;
							}
							else
							{
								num25 = *(int*)(ptr + num5 + 48 + num2);
								num21 = 0;
								num18 = 2;
								while (true)
								{
									num17 = (num21 + num18) / 2;
									num13 = *(int*)(ptr + 312 + num17 * 72 + 56 + num2);
									num12 = *(int*)(ptr + 312 + num17 * 72 + 8 + num2);
									if (num25 < num13 + num12)
									{
										if (num13 <= num25)
										{
											break;
										}
										num18 = num17 - 1;
									}
									else
									{
										num21 = num17 + 1;
									}
								}
								num16 = num17;
								num8 = *(int*)(ptr + 312 + num16 * 72 + 32 + num2);
								num28 = num8;
							}
							if (num27 != num28)
							{
								array2 = (object[])array2[1];
								continue;
							}
						}
						else
						{
							int num15 = (int)array2[5];
							if (num15 != 1 && num15 != 2 && num15 == 0)
							{
								break;
							}
							int num29 = (int)array2[3];
							int num30;
							if (num5 == -1)
							{
								num30 = -1;
							}
							else
							{
								num11 = *(int*)(ptr + num5 + 48 + num2);
								num12 = 0;
								num13 = 2;
								while (true)
								{
									num17 = (num12 + num13) / 2;
									num18 = *(int*)(ptr + 312 + num17 * 72 + 56 + num2);
									num21 = *(int*)(ptr + 312 + num17 * 72 + 8 + num2);
									if (num11 < num18 + num21)
									{
										if (num18 <= num11)
										{
											break;
										}
										num13 = num17 - 1;
									}
									else
									{
										num12 = num17 + 1;
									}
								}
								num8 = num17;
								num16 = *(int*)(ptr + 312 + num8 * 72 + 32 + num2);
								num30 = num16;
							}
							if (num29 != num30)
							{
								array2 = (object[])array2[1];
								continue;
							}
						}
					}
					if (-1 != num5)
					{
						num9 = *(int*)(ptr + num5 + 8 + num2);
						num11 = num9;
						while (num11 != -1)
						{
							num13 = *(int*)(ptr + num11 + 8 + num2);
							if (4 != num13)
							{
								goto IL_0769;
							}
							num12 = *(int*)(ptr + num11 + 24 + num2);
							if (num12 != -1)
							{
								object obj4 = array5[num12];
								if (obj4 == null)
								{
									array5[num12] = Type.GetTypeFromHandle(array6[num12]);
									obj4 = array5[num12];
								}
								if (!((Type)obj4).IsInstanceOfType((object?)ex3))
								{
									num11 = *(int*)(ptr + num11 + 32 + num2);
									continue;
								}
							}
							goto IL_07d1;
						}
						num5 = *(int*)(ptr + num5 + 64 + num2);
						continue;
					}
					goto IL_0696;
					IL_0769:
					if (0 != num13)
					{
						num5 = *(int*)(ptr + num5 + 64 + num2);
						continue;
					}
					goto IL_08f0;
				}
				goto IL_0209;
				IL_07d1:
				num25 = num11;
				num21 = *(int*)(ptr + *(int*)(ptr + num25 + 48 + num2) + 64 + num2);
				num18 = (num14 - num23) * ((num23 == -1) ? 1 : 0) + num23;
				while (true)
				{
					if (num18 == num21)
					{
						num26 = *(int*)(ptr + num25 + 40 + num2);
						ex2 = ex3;
						array3 = new object[8];
						array3[6] = 0;
						array3[1] = array2;
						array3[7] = ex3;
						array3[4] = num14;
						array3[3] = num25;
						array3[5] = 1;
						array2 = array3;
						num3 = *(int*)(ptr + num25 + 40 + num2);
						break;
					}
					num17 = *(int*)(ptr + num18 + 32 + num2);
					if (num17 != -1)
					{
						num26 = *(int*)(ptr + num17 + 40 + num2);
						array3 = new object[8];
						array3[6] = 0;
						array3[1] = array2;
						array3[7] = ex3;
						array3[4] = num14;
						array3[3] = num17;
						array3[0] = num25;
						array3[5] = 2;
						array2 = array3;
						num3 = *(int*)(ptr + num17 + 40 + num2);
						break;
					}
					num18 = *(int*)(ptr + num18 + 64 + num2);
				}
				goto IL_0062_2;
			}
			catch (Exception ex4)
			{
				if (num24 != 1)
				{
					ex3 = ex4;
					num23 = -1;
					try0062_dispatch = 1140;
					continue;
				}
				throw ex4;
			}
		}
	}

	public unsafe static void Subscribe<[GetPrimeHSTRINGHEADER(0)] T>(Action<T> handler) where T : Event
	{
		int num = 5;
		int num2 = 5;
		num2 = 5;
		int[] array = new int[15]
		{
			0, 0, 0, 0, 0, 1, 0, 2, 3, 4,
			5, 0, 6, 0, 7
		};
		Type typeFromHandle = default;
		List<Delegate> value = default;
		while (num2 != 0)
		{
			switch (array[num + 0])
			{
			default:
			{
				int num3 = ((handler != null) ? 1 : 0) * 1 + 7;
				num = num3;
				break;
			}
			case 2:
			{
				object obj;
				object value2 = (obj = new char[7]);
				((short[])obj)[0] = 104;
				((short[])obj)[1] = 97;
				((short[])obj)[2] = 110;
				((short[])obj)[3] = (short)(((byte*)Unsafe.AsPointer(ref cbAlignmentIIDIEnumSTOREDEPLOYMENTMETADATAPROPERTY.OSVERSIONINFOsetSecurityInfrastructure))[3] ^ 0x31);
				((short[])obj)[4] = (short)(((byte*)Unsafe.AsPointer(ref cbAlignmentIIDIEnumSTOREDEPLOYMENTMETADATAPROPERTY.OSVERSIONINFOsetSecurityInfrastructure))[4] ^ 0xA7);
				((short[])obj)[5] = (short)(((byte*)Unsafe.AsPointer(ref cbAlignmentIIDIEnumSTOREDEPLOYMENTMETADATAPROPERTY.OSVERSIONINFOsetSecurityInfrastructure))[5] ^ 3);
				((short[])obj)[6] = (short)(((byte*)Unsafe.AsPointer(ref cbAlignmentIIDIEnumSTOREDEPLOYMENTMETADATAPROPERTY.OSVERSIONINFOsetSecurityInfrastructure))[6] ^ 0x36);
				throw new ArgumentNullException(new string((char[]?)value2));
			}
			case 3:
			{
				typeFromHandle = typeof(T);
				int num3 = (ServerObjectTerminatorSinkMachineKeyset.TryGetValue(typeFromHandle, out value) ? 1 : 0) * 1 + 9;
				num = num3;
				break;
			}
			case 4:
			{
				value = new List<Delegate>();
				ServerObjectTerminatorSinkMachineKeyset.Add(typeFromHandle, value);
				int num3 = (value.Contains(handler) ? 1 : 0) * 2 + 12;
				num = num3;
				break;
			}
			case 5:
			{
				int num3 = (value.Contains(handler) ? 1 : 0) * 2 + 12;
				num = num3;
				break;
			}
			case 6:
				value.Add(handler);
				num2 = 0;
				break;
			case 7:
				num2 = 0;
				break;
			case 0:
				return;
			}
		}
		num2 = 5;
	}

	private static void IFormatProviderAddHookChannelUri(ref int P_0, ref int P_1, ref int P_2)
	{
		ServerObjectTerminatorSinkMachineKeyset.Clear();
		P_1 = 1;
	}

	private unsafe static void getIsEnumCreateReference()
	{
		NumEndNotImplementedException = new IntPtr[2];
		NumEndNotImplementedException[0] = (nint)(delegate*<ref int, ref int, ref int, void>)(&IFormatProviderAddHookChannelUri);
		NumEndNotImplementedException[1] = (nint)(delegate*<ref int, ref int, ref int, void>)(&IBindableVectorDefineByValArray);
	}
}
