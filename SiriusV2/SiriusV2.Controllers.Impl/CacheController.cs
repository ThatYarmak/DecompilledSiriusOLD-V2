using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppGameModes.GameplayMode.Interactables.InventoryItems;
using Il2CppGameModes.GameplayMode.Levels.Basement.Objectives;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MelonLoader;
using SiriusV2.Events;
using SiriusV2.Events.Impl;
using SiriusV2.Events.Impl.Game.Items;
using SiriusV2.Imports;
using SiriusV2.Information;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;
using SiriusV2.Utils.Other;
using UnityEngine;

namespace SiriusV2.Controllers.Impl;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class CacheController : Controller
{
	private static Type DTDSubsetgetDeclaringMethod;

	private static Type getStandardNameremoveEventSourceCreated;

	private static IntPtr[] ShlAbbreviatedDayNames;

	private unsafe static void SecurityCriticalScopeBuiltinGuestsSid(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ItemSpawnEvent P_4)
	{
		WorldInformation.Keys.Add(((Il2CppObjectBase)P_4.InventoryItem).Cast<KeyInventoryItem>());
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[11]);
		P_3 = obj;
		((short[])P_3)[0] = 65;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ILOnlyJustification.GetTypeArrayGenericTypeArguments))[1] ^ 0xC8);
		((short[])P_3)[2] = 100;
		((short[])P_3)[3] = 101;
		((short[])P_3)[4] = 100;
		((short[])P_3)[5] = 32;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ILOnlyJustification.GetTypeArrayGenericTypeArguments))[6] ^ 0xE8);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ILOnlyJustification.GetTypeArrayGenericTypeArguments))[7] ^ 0xA1);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ILOnlyJustification.GetTypeArrayGenericTypeArguments))[8] ^ 0xC3);
		((short[])P_3)[9] = 58;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref ILOnlyJustification.GetTypeArrayGenericTypeArguments))[10] ^ 0x6F);
		logger.Msg(new string((char[]?)value) + ((Object)P_4.InventoryItem).name);
		P_1 = 0;
	}

	private static void PrintScreenGCNotificationStatus(ref int P_0, ref int P_1, ref int P_2, CacheController P_3)
	{
		P_1 = 3;
	}

	private static void GetSubKeyNamesDefinitionToTextBuffer(ref int P_0, ref int P_1, ref int P_2)
	{
		DTDSubsetgetDeclaringMethod = Il2CppType.Of<KeyInventoryItem>();
		getStandardNameremoveEventSourceCreated = Il2CppType.Of<RifleInventoryItem>();
		P_1 = 0;
	}

	private static void VTCYDigestValueSize(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		((IDisposable)P_5/*cast due to constrained. prefix*/).Dispose();
		P_1 = 18;
	}

	private unsafe static void GuidTypeInfoComAliasNameAttribute(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ItemSpawnEvent P_4)
	{
		WorldInformation.Rifles.Add(((Il2CppObjectBase)P_4.InventoryItem).Cast<RifleInventoryItem>());
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[13]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[0] ^ 0xE7);
		((short[])P_3)[1] = 100;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[2] ^ 0x23);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[3] ^ 0xAA);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[4] ^ 0x7F);
		((short[])P_3)[5] = 32;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[6] ^ 0xAB);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[7] ^ 0xD8);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[8] ^ 0x22);
		((short[])P_3)[9] = 108;
		((short[])P_3)[10] = 101;
		((short[])P_3)[11] = 58;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref InvalidComObjectExceptionTraceFormat.IsReadyIsHeld))[12] ^ 0x1A);
		logger.Msg(new string((char[]?)value) + ((Object)P_4.InventoryItem).name);
		P_1 = 0;
	}

	private unsafe void InternalGCCollectionModeIsVerified(SwitchGameModeEvent e)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref getCodePageToOACurrency.VisualizerTypeNamesetCursorVisible);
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
		List<SpawnableItem> list = default;
		List<SpawnableItem>.Enumerator enumerator = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0017_dispatch)
				{
				case 1058:
					while (true)
					{
						int num5 = num3;
						int num6 = num5;
						int num7 = 0;
						int num8 = 4;
						int num11;
						int num10;
						int num9;
						while (true)
						{
							num9 = (num7 + num8) / 2;
							num10 = *(int*)(ptr + 336 + num9 * 40 + 32 + num2);
							num11 = *(int*)(ptr + 336 + num9 * 40 + 8 + num2);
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
						int num13 = *(int*)(ptr + 336 + num12 * 40 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[6] == 1)
								{
									int num16 = (int)array[0];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 80 + num2);
										num11 = 0;
										num10 = 4;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 536 + num9 * 80 + 64 + num2);
											num7 = *(int*)(ptr + 536 + num9 * 80 + 24 + num2);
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
										num12 = *(int*)(ptr + 536 + num13 * 80 + 8 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[2];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[7];
									if (num19 != 1 && num19 != 2 && num19 == 0)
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
										num6 = *(int*)(ptr + num14 + 80 + num2);
										num7 = 0;
										num8 = 4;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 536 + num9 * 80 + 64 + num2);
											num11 = *(int*)(ptr + 536 + num9 * 80 + 24 + num2);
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
										num13 = *(int*)(ptr + 536 + num12 * 80 + 8 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[2];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 24 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 24 + num2);
									if (4 != num8)
									{
										goto IL_0717;
									}
									num7 = *(int*)(ptr + num6 + 8 + num2);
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
									goto IL_077e;
								}
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_0643;
							IL_0717:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 72 + num2);
								continue;
							}
							goto IL_089c;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[0] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 24 + num2);
							if (4 != num22)
							{
								goto IL_01ed;
							}
							num14 = *(int*)(ptr + num5 + 8 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[3]))
								{
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_0247;
						}
						goto IL_0403;
						IL_0403:
						array = (object[])array[2];
						ex = (Exception)array4[3];
						num23 = (int)array4[4];
						continue;
						IL_077e:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 64 + num2) + 72 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 72 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[6] = 0;
								array4[2] = array;
								array4[3] = ex;
								array4[4] = num15;
								array4[0] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num18 + 72 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 8 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 72 + num2);
								array4 = new object[8];
								array4[6] = 0;
								array4[2] = array;
								array4[3] = ex;
								array4[4] = num15;
								array4[0] = num9;
								array4[5] = num18;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + 72 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 72 + num2);
						}
						break;
						IL_0247:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 64 + num2) + 72 + num2);
						num15 = (int)array4[4];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 72 + num2);
								ex2 = (Exception)array4[3];
								array = (object[])array[2];
								array5 = new object[8];
								array5[6] = 0;
								array5[2] = array;
								array5[3] = array4[3];
								array5[4] = (int)array4[4];
								array5[0] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num13 + 72 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 8 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 72 + num2);
								array = (object[])array[2];
								array5 = new object[8];
								array5[6] = 0;
								array5[2] = array;
								array5[3] = array4[3];
								array5[4] = (int)array4[4];
								array5[0] = num19;
								array5[5] = num13;
								array5[7] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + 72 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 72 + num2);
						}
						break;
						IL_089c:
						num24 = *(int*)(ptr + num6 + 16 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[6] = 0;
						array4[2] = array;
						array4[3] = ex;
						array4[4] = num15;
						array4[0] = num6;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 16 + num2);
						break;
						IL_0643:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 8 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 72 + num2);
						}
						num18 = *(int*)(ptr + num12 + 72 + num2);
						array4 = new object[8];
						array4[6] = 0;
						array4[2] = array;
						array4[3] = ex;
						array4[4] = num15;
						array4[0] = -1;
						array4[5] = -1;
						array4[7] = 1;
						array = array4;
						num3 = *(int*)(ptr + num12 + 72 + num2);
						break;
						IL_01ed:
						if (1 != num22)
						{
							goto IL_0403;
						}
						num6 = *(int*)(ptr + num5 + 16 + num2);
						ex2 = (Exception)array4[3];
						array = (object[])array[2];
						array5 = new object[8];
						array5[6] = 0;
						array5[2] = array;
						array5[3] = array4[3];
						array5[4] = (int)array4[4];
						array5[0] = num5;
						array5[7] = 0;
						array = array5;
						num3 = *(int*)(ptr + num5 + 16 + num2);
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
					case 0:
						num4 = 3;
						return;
					case 18:
						num4 = 3;
						if ((int)array[6] != 1)
						{
							num10 = (int)array[5];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 64 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[0] + 64 + num2) + 72 + num2);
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
									Exception ex4 = (Exception)array[3];
									num19 = *(int*)(ptr + num10 + 72 + num2);
									ex2 = ex4;
									array = (object[])array[2];
									object[] array4 = new object[8];
									array4[6] = 0;
									array4[2] = array;
									array4[3] = ex4;
									array4[0] = num10;
									array4[7] = 1;
									array = array4;
									num3 = *(int*)(ptr + num10 + 72 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 8 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 72 + num2);
									array[0] = num9;
									array[7] = 2;
									num3 = *(int*)(ptr + num9 + 72 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 72 + num2);
							}
							continue;
						}
						num14 = (int)array[1];
						array = (object[])array[2];
						num27 = num14;
						break;
					case 17:
						num4 = 3;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)ShlAbbreviatedDayNames[num3])(ref num3, ref num4, ref num26, ex2, ref list, ref enumerator, ref defaultInterpolatedStringHandler, ref obj3, ref ex3, ref defaultInterpolatedStringHandler2, e);
						continue;
					}
					int num12 = num3;
					num22 = num12;
					num14 = 0;
					int num5 = 4;
					int num8;
					int num7;
					int num6;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 336 + num6 * 40 + 32 + num2);
						num8 = *(int*)(ptr + 336 + num6 * 40 + 8 + num2);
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
					num19 = *(int*)(ptr + 336 + num15 * 40 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 4;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 336 + num5 * 40 + 32 + num2);
						num22 = *(int*)(ptr + 336 + num5 * 40 + 8 + num2);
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
					num9 = *(int*)(ptr + 336 + num15 * 40 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 4;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 536 + num6 * 80 + 64 + num2);
						num8 = *(int*)(ptr + 536 + num6 * 80 + 24 + num2);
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
					num10 = *(int*)(ptr + 536 + num15 * 80 + 8 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[6] != 1)
						{
							int num28 = (int)array[0];
							int num29;
							if (num13 == -1)
							{
								num29 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 80 + num2);
								num8 = 0;
								num7 = 4;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 536 + num6 * 80 + 64 + num2);
									num14 = *(int*)(ptr + 536 + num6 * 80 + 24 + num2);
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
								num15 = *(int*)(ptr + 536 + num10 * 80 + 8 + num2);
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
									goto IL_0b49;
								}
								num3 = num27;
								break;
							}
							if ((int)array[0] == num9)
							{
								num3 = num27;
								break;
							}
							array = (object[])array[2];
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
							goto IL_0c13;
						}
						num3 = num27;
						break;
						IL_0b49:
						num10 = *(int*)(ptr + num13 + 8 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 72 + num2);
							object[] array4 = new object[8];
							array4[6] = 1;
							array4[2] = array;
							array4[1] = num27;
							array4[0] = num10;
							array4[7] = 2;
							array = array4;
							num3 = *(int*)(ptr + num10 + 72 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 72 + num2);
						continue;
						IL_0c13:
						num14 = *(int*)(ptr + num13 + 8 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 72 + num2);
							object[] array4 = new object[8];
							array4[6] = 1;
							array4[2] = array;
							array4[1] = num27;
							array4[0] = num14;
							array4[7] = 2;
							array = array4;
							num3 = *(int*)(ptr + num14 + 72 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 72 + num2);
					}
				}
			}
			catch (Exception ex5)
			{
				if (num25 != 1)
				{
					ex = ex5;
					num23 = -1;
					try0017_dispatch = 1058;
					continue;
				}
				throw ex5;
			}
		}
	}

	private static void getSettingsEras(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		int num = (P_5.MoveNext() ? 1 : 0) * -2 + 12;
		P_0 = num;
	}

	private static void EagerlyGenerateRandomAsymmKeysDoNotVerify(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ItemSpawnEvent P_4)
	{
		int num = ((!DTDSubsetgetDeclaringMethod.IsAssignableFrom(((Object)P_4.InventoryItem).GetIl2CppType())) ? 1 : 0) * 1 + 18;
		P_0 = num;
	}

	private unsafe void PinDeploymentMerge(ItemSpawnEvent e)
	{
		int num = 17;
		int num2 = 17;
		num2 = 17;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)ShlAbbreviatedDayNames[num])(ref num, ref num2, ref num3, ref obj, e);
		}
		num2 = 17;
	}

	private static void IndexerNameAttributeDirectoryNotFoundException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		P_1 = 0;
	}

	private static void PushrefSystemOperator(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ItemSpawnEvent P_4)
	{
		int num = ((!getStandardNameremoveEventSourceCreated.IsAssignableFrom(((Object)P_4.InventoryItem).GetIl2CppType())) ? 1 : 0) * 1 + 20;
		P_0 = num;
	}

	private unsafe static void SpinUntilArrayTypeMismatchException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		Instance logger = Melon<Mod>.Logger;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
		P_6 = defaultInterpolatedStringHandler;
		object obj;
		object value = (obj = new char[23]);
		P_7 = obj;
		((short[])P_7)[0] = 91;
		((short[])P_7)[1] = 67;
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[2] ^ 0x5B);
		((short[])P_7)[3] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[3] ^ 0xFE);
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[4] ^ 0x7F);
		((short[])P_7)[5] = 101;
		((short[])P_7)[6] = 67;
		((short[])P_7)[7] = 111;
		((short[])P_7)[8] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[8] ^ 0xE3);
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[9] ^ 0xBB);
		((short[])P_7)[10] = 114;
		((short[])P_7)[11] = 111;
		((short[])P_7)[12] = 108;
		((short[])P_7)[13] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[13] ^ 2);
		((short[])P_7)[14] = 101;
		((short[])P_7)[15] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[15] ^ 0xF4);
		((short[])P_7)[16] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[16] ^ 0x1B);
		((short[])P_7)[17] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[17] ^ 0xA);
		((short[])P_7)[18] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[18] ^ 0x80);
		((short[])P_7)[19] = (short)(((byte*)Unsafe.AsPointer(ref RegisterSoapActionForMethodBaseaddTracingStatusChanged.OldNamesIComparable))[19] ^ 0x79);
		((short[])P_7)[20] = 110;
		((short[])P_7)[21] = 116;
		((short[])P_7)[22] = 32;
		P_6.AppendLiteral(new string((char[]?)value));
		P_6.AppendFormatted(P_4.Count);
		object value2 = (obj = new char[23]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[0] ^ 0x25);
		((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[1] ^ 0x5D);
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[2] ^ 0x32);
		((short[])P_7)[3] = 97;
		((short[])P_7)[4] = 119;
		((short[])P_7)[5] = 110;
		((short[])P_7)[6] = 97;
		((short[])P_7)[7] = 98;
		((short[])P_7)[8] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[8] ^ 0x75);
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[9] ^ 0x59);
		((short[])P_7)[10] = 32;
		((short[])P_7)[11] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[11] ^ 0xD2);
		((short[])P_7)[12] = 116;
		((short[])P_7)[13] = 101;
		((short[])P_7)[14] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[14] ^ 0x35);
		((short[])P_7)[15] = 115;
		((short[])P_7)[16] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[16] ^ 0xCA);
		((short[])P_7)[17] = 116;
		((short[])P_7)[18] = 111;
		((short[])P_7)[19] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[19] ^ 0x8F);
		((short[])P_7)[20] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[20] ^ 0x32);
		((short[])P_7)[21] = (short)(((byte*)Unsafe.AsPointer(ref ToValueTupletoExclusive.DynamicDirectoryNativeException))[21] ^ 0x60);
		((short[])P_7)[22] = 46;
		P_6.AppendLiteral(new string((char[]?)value2));
		logger.Msg(P_6.ToStringAndClear());
		P_1 = 17;
		P_2 = 16;
	}

	private static void InteractiveJaggedOffset(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		CGUI.PushSpawnableItem(P_5.Current);
		int num = (P_5.MoveNext() ? 1 : 0) * -2 + 12;
		P_0 = num;
	}

	private static void ComEventInterfaceAttributeMetadataSectionManifestHash(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		P_0 = 11;
	}

	private static void NativeRegisterRegisterGetApplicationStateFilesystemLocation(ref int P_0, ref int P_1, ref int P_2, CacheController P_3)
	{
		((Controller)P_3)._002Ector();
		P_1 = 0;
	}

	private static void ComObjectvmTpInitialized(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		P_0 = 8;
	}

	private static void ObjectNullMultiplegetIsNestedFamORAssem(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_10.CurrentGameMode == 13) ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	private unsafe static void StartMenuLongRunning(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ItemSpawnEvent P_4)
	{
		WorldInformation.Items.Add(P_4.InventoryItem);
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[12]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[0] ^ 0x84);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[1] ^ 0xF1);
		((short[])P_3)[2] = 100;
		((short[])P_3)[3] = 101;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[4] ^ 0x8E);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[5] ^ 0xA7);
		((short[])P_3)[6] = 105;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[7] ^ 0x95);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[8] ^ 0x34);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref NoFailureLogGetDeclaredMethod.SecurityActionAccess))[9] ^ 0x5B);
		((short[])P_3)[10] = 58;
		((short[])P_3)[11] = 32;
		logger.Msg(new string((char[]?)value) + ((Object)P_4.InventoryItem).name);
		P_1 = 0;
	}

	public unsafe override void Initialize()
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 3)
		{
			((delegate*<ref int, ref int, ref int, CacheController, void>)ShlAbbreviatedDayNames[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 0;
	}

	private static void GetLastWinErrorContinueWith(ref int P_0, ref int P_1, ref int P_2, CacheController P_3)
	{
		EventManager.Subscribe<ItemSpawnEvent>(P_3.PinDeploymentMerge);
		EventManager.Subscribe<SwitchGameModeEvent>(P_3.InternalGCCollectionModeIsVerified);
		P_3.Initialized = true;
		P_1 = 3;
	}

	private static void AssemblyReferenceDependentAssemblyCodebaseXml(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		CGUI.ClearSpawnableItems();
		WorldInformation.Keys.Clear();
		WorldInformation.Rifles.Clear();
		WorldInformation.Items.Clear();
		P_1 = 0;
	}

	unsafe static CacheController()
	{
		NaNHashDefinition();
		int num = 23;
		int num2 = 23;
		num2 = 23;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)ShlAbbreviatedDayNames[num])(ref num, ref num2, ref num3);
		}
		num2 = 23;
	}

	private static void SEPDateOrOffsetTrimStart(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		P_1 = 17;
		P_2 = 14;
	}

	public unsafe CacheController()
	{
		int num = 22;
		int num2 = 22;
		num2 = 22;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, CacheController, void>)ShlAbbreviatedDayNames[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 22;
	}

	private static void WindowClassEntryFieldIdIsFinal(ref int P_0, ref int P_1, ref int P_2, CacheController P_3)
	{
		int num = ((!P_3.Initialized) ? 1 : 0) * 1 + 1;
		P_0 = num;
	}

	private unsafe static void getTokenTypeOpenText(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		P_8 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_9 = new DefaultInterpolatedStringHandler(51, 1);
		object obj;
		object value = (obj = new char[51]);
		P_7 = obj;
		((short[])P_7)[0] = 91;
		((short[])P_7)[1] = 67;
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[2] ^ 0xD);
		((short[])P_7)[3] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[3] ^ 0x4F);
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[4] ^ 0xEB);
		((short[])P_7)[5] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[5] ^ 0xDB);
		((short[])P_7)[6] = 67;
		((short[])P_7)[7] = 111;
		((short[])P_7)[8] = 110;
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[9] ^ 0x84);
		((short[])P_7)[10] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[10] ^ 0x7E);
		((short[])P_7)[11] = 111;
		((short[])P_7)[12] = 108;
		((short[])P_7)[13] = 108;
		((short[])P_7)[14] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[14] ^ 0xF5);
		((short[])P_7)[15] = 114;
		((short[])P_7)[16] = 93;
		((short[])P_7)[17] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[17] ^ 0xB1);
		((short[])P_7)[18] = 70;
		((short[])P_7)[19] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[19] ^ 0x17);
		((short[])P_7)[20] = 105;
		((short[])P_7)[21] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[21] ^ 8);
		((short[])P_7)[22] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[22] ^ 0xD8);
		((short[])P_7)[23] = 100;
		((short[])P_7)[24] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[24] ^ 0xD);
		((short[])P_7)[25] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[25] ^ 0x79);
		((short[])P_7)[26] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[26] ^ 0xB9);
		((short[])P_7)[27] = 32;
		((short[])P_7)[28] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[28] ^ 0xDB);
		((short[])P_7)[29] = 97;
		((short[])P_7)[30] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[30] ^ 0xB6);
		((short[])P_7)[31] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[31] ^ 0x55);
		((short[])P_7)[32] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[32] ^ 0xED);
		((short[])P_7)[33] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[33] ^ 0x78);
		((short[])P_7)[34] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[34] ^ 0x4D);
		((short[])P_7)[35] = 112;
		((short[])P_7)[36] = 97;
		((short[])P_7)[37] = 119;
		((short[])P_7)[38] = 110;
		((short[])P_7)[39] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[39] ^ 0xF2);
		((short[])P_7)[40] = 98;
		((short[])P_7)[41] = 108;
		((short[])P_7)[42] = 101;
		((short[])P_7)[43] = 32;
		((short[])P_7)[44] = 105;
		((short[])P_7)[45] = 116;
		((short[])P_7)[46] = 101;
		((short[])P_7)[47] = 109;
		((short[])P_7)[48] = 115;
		((short[])P_7)[49] = (short)(((byte*)Unsafe.AsPointer(ref UnlockIn.LoaderAllocatorScoutGetGroup))[49] ^ 0x53);
		((short[])P_7)[50] = 32;
		P_9.AppendLiteral(new string((char[]?)value));
		P_9.AppendFormatted(P_8);
		logger.Error(P_9.ToStringAndClear());
		P_1 = 17;
		P_2 = 16;
	}

	private static void DNMgetRead(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		int num = (true ? 1 : 0) * 1 + 6;
		P_0 = num;
	}

	private static void ClaimValueTypesParallelLoopResult(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_10.CurrentGameMode == 1) ? 1 : 0) * 1 + 4;
		P_0 = num;
	}

	private static void NoCodeDownloadArgument(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref List<SpawnableItem> P_4, ref List<SpawnableItem>.Enumerator P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, ref Exception P_8, ref DefaultInterpolatedStringHandler P_9, SwitchGameModeEvent P_10)
	{
		List<SpawnableItem> allSpawnablesItemsIdsAsSpawnableItem = WorldUtils.GetAllSpawnablesItemsIdsAsSpawnableItem();
		P_4 = allSpawnablesItemsIdsAsSpawnableItem;
		CGUI.ClearSpawnableItems();
		List<SpawnableItem>.Enumerator enumerator = P_4.GetEnumerator();
		P_5 = enumerator;
		P_0 = 9;
	}

	private unsafe static void NaNHashDefinition()
	{
		ShlAbbreviatedDayNames = new IntPtr[24];
		ShlAbbreviatedDayNames[0] = (nint)(delegate*<ref int, ref int, ref int, CacheController, void>)(&WindowClassEntryFieldIdIsFinal);
		ShlAbbreviatedDayNames[1] = (nint)(delegate*<ref int, ref int, ref int, CacheController, void>)(&PrintScreenGCNotificationStatus);
		ShlAbbreviatedDayNames[2] = (nint)(delegate*<ref int, ref int, ref int, CacheController, void>)(&GetLastWinErrorContinueWith);
		ShlAbbreviatedDayNames[3] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&ClaimValueTypesParallelLoopResult);
		ShlAbbreviatedDayNames[4] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&ObjectNullMultiplegetIsNestedFamORAssem);
		ShlAbbreviatedDayNames[5] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&DNMgetRead);
		ShlAbbreviatedDayNames[6] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&AssemblyReferenceDependentAssemblyCodebaseXml);
		ShlAbbreviatedDayNames[7] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&ComObjectvmTpInitialized);
		ShlAbbreviatedDayNames[8] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&NoCodeDownloadArgument);
		ShlAbbreviatedDayNames[9] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&ComEventInterfaceAttributeMetadataSectionManifestHash);
		ShlAbbreviatedDayNames[10] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&InteractiveJaggedOffset);
		ShlAbbreviatedDayNames[11] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&getSettingsEras);
		ShlAbbreviatedDayNames[12] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&SEPDateOrOffsetTrimStart);
		ShlAbbreviatedDayNames[13] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&VTCYDigestValueSize);
		ShlAbbreviatedDayNames[14] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&SpinUntilArrayTypeMismatchException);
		ShlAbbreviatedDayNames[15] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&getTokenTypeOpenText);
		ShlAbbreviatedDayNames[16] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref List<SpawnableItem>, ref List<SpawnableItem>.Enumerator, ref DefaultInterpolatedStringHandler, ref object, ref Exception, ref DefaultInterpolatedStringHandler, SwitchGameModeEvent, void>)(&IndexerNameAttributeDirectoryNotFoundException);
		ShlAbbreviatedDayNames[17] = (nint)(delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)(&EagerlyGenerateRandomAsymmKeysDoNotVerify);
		ShlAbbreviatedDayNames[18] = (nint)(delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)(&SecurityCriticalScopeBuiltinGuestsSid);
		ShlAbbreviatedDayNames[19] = (nint)(delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)(&PushrefSystemOperator);
		ShlAbbreviatedDayNames[20] = (nint)(delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)(&GuidTypeInfoComAliasNameAttribute);
		ShlAbbreviatedDayNames[21] = (nint)(delegate*<ref int, ref int, ref int, ref object, ItemSpawnEvent, void>)(&StartMenuLongRunning);
		ShlAbbreviatedDayNames[22] = (nint)(delegate*<ref int, ref int, ref int, CacheController, void>)(&NativeRegisterRegisterGetApplicationStateFilesystemLocation);
		ShlAbbreviatedDayNames[23] = (nint)(delegate*<ref int, ref int, ref int, void>)(&GetSubKeyNamesDefinitionToTextBuffer);
	}
}
