using System;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppGameModes.GameplayMode.Actors;
using Il2CppGameModes.GameplayMode.Players;
using Il2CppGameModes.LobbyMode;
using Il2CppGameModes.Shared.Models;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using SiriusV2.Imports;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;
using SiriusV2.Utils.Other;
using UnityEngine;
using UnityEngine.Rendering;

namespace SiriusV2.Functions.World;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public static class ChinaHat
{
	private static Action<ScriptableRenderContext, Camera> InlineStringGetXmlTypeForInteropType;

	private static Material ModuleRefFileWritableType;

	[CompilerGenerated]
	private static bool OnStopReflectionExtensions;

	public static Color HatColor;

	public static Color OutlineColor;

	public static int Segments;

	public static float RadiusMultiplier;

	public static float HeightMultiplier;

	public static float VerticalOffset;

	public static float MinimumRadius;

	public static float MaximumRadius;

	public static bool DrawOutline;

	public static bool DrawBottom;

	private static IntPtr[] GetNameSetIn;

	public unsafe static bool IsEnabled
	{
		[CompilerGenerated]
		get
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			bool result = default;
			int num3 = default;
			while (num2 != 2)
			{
				result = ((delegate*<ref int, ref int, ref int, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3);
			}
			num2 = 0;
			return result;
		}
		[CompilerGenerated]
		private set
		{
			int num = 1;
			int num2 = 1;
			num2 = 1;
			int num3 = default;
			while (num2 != 0)
			{
				((delegate*<ref int, ref int, ref int, bool, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, value);
			}
			num2 = 1;
		}
	}

	private static void SilentDecrement(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_1 = 0;
	}

	private static void getShortTimePatternRecordFixup(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		Camera main = Camera.main;
		P_4 = main;
		int num = ((!((Object)(object)P_4 != (Object)null)) ? 1 : 0) * 2 + 26;
		P_0 = num;
	}

	private static bool FImmediateBindSegmentSeparator(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Bounds val = P_11;
		P_4 = val;
		bool flag = true;
		P_3 = flag;
		P_0 = 73;
		bool result = default;
		return result;
	}

	private unsafe static void GetDocumentFUNCVIRTUAL(Camera camera)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref DeformatterAlgorithmGetVersion.getNextSinkVectorToCollectionAdapter);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 32;
		int num4 = 32;
		num4 = 32;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 1050:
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
							num10 = *(int*)(ptr + 128 + num9 * 64 + 24 + num2);
							num11 = *(int*)(ptr + 128 + num9 * 64 + num2);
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
						int num13 = *(int*)(ptr + 128 + num12 * 64 + 40 + num2);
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
									int num16 = (int)array[5];
									int num17;
									if (num14 == -1)
									{
										num17 = -1;
									}
									else
									{
										num18 = *(int*)(ptr + num14 + 56 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 320 + num9 * 80 + 24 + num2);
											num7 = *(int*)(ptr + 320 + num9 * 80 + num2);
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
										num12 = *(int*)(ptr + 320 + num13 * 80 + 48 + num2);
										num17 = num12;
									}
									if (num16 != num17)
									{
										array = (object[])array[0];
										continue;
									}
								}
								else
								{
									int num19 = (int)array[7];
									if (num19 != 2 && num19 != 1 && num19 == 0)
									{
										break;
									}
									int num20 = (int)array[5];
									int num21;
									if (num14 == -1)
									{
										num21 = -1;
									}
									else
									{
										num6 = *(int*)(ptr + num14 + 56 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 320 + num9 * 80 + 24 + num2);
											num11 = *(int*)(ptr + 320 + num9 * 80 + num2);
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
										num13 = *(int*)(ptr + 320 + num12 * 80 + 48 + num2);
										num21 = num13;
									}
									if (num20 != num21)
									{
										array = (object[])array[0];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + num2);
									if (1 != num8)
									{
										goto IL_0707;
									}
									num7 = *(int*)(ptr + num6 + 40 + num2);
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
											num6 = *(int*)(ptr + num6 + 32 + num2);
											continue;
										}
									}
									goto IL_076f;
								}
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_0638;
							IL_0707:
							if (0 != num8)
							{
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_088e;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[5] + 32 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + num2);
							if (1 != num22)
							{
								goto IL_01e3;
							}
							num14 = *(int*)(ptr + num5 + 40 + num2);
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
									num5 = *(int*)(ptr + num5 + 32 + num2);
									continue;
								}
							}
							goto IL_023e;
						}
						goto IL_03fb;
						IL_03fb:
						array = (object[])array[0];
						ex = (Exception)array4[2];
						num23 = (int)array4[4];
						continue;
						IL_076f:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 24 + num2) + 24 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + 56 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[3] = 1;
								array4[0] = array;
								array4[2] = ex;
								array4[4] = num15;
								array4[5] = num18;
								array4[7] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 56 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 40 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 56 + num2);
								array4 = new object[8];
								array4[3] = 1;
								array4[0] = array;
								array4[2] = ex;
								array4[4] = num15;
								array4[5] = num9;
								array4[1] = num18;
								array4[7] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 56 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 24 + num2);
						}
						break;
						IL_023e:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 24 + num2) + 24 + num2);
						num15 = (int)array4[4];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 56 + num2);
								ex2 = (Exception)array4[2];
								array = (object[])array[0];
								array5 = new object[8];
								array5[3] = 1;
								array5[0] = array;
								array5[2] = array4[2];
								array5[4] = (int)array4[4];
								array5[5] = num13;
								array5[7] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 56 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 40 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 56 + num2);
								array = (object[])array[0];
								array5 = new object[8];
								array5[3] = 1;
								array5[0] = array;
								array5[2] = array4[2];
								array5[4] = (int)array4[4];
								array5[5] = num19;
								array5[1] = num13;
								array5[7] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 56 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 24 + num2);
						}
						break;
						IL_088e:
						num24 = *(int*)(ptr + num6 + 16 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[3] = 1;
						array4[0] = array;
						array4[2] = ex;
						array4[4] = num15;
						array4[5] = num6;
						array4[7] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 16 + num2);
						break;
						IL_0638:
						num13 = num15;
						while (true)
						{
							if (num13 == -1)
							{
								num25 = 1;
								throw ex;
							}
							num12 = *(int*)(ptr + num13 + 40 + num2);
							if (num12 != -1)
							{
								break;
							}
							num13 = *(int*)(ptr + num13 + 24 + num2);
						}
						num18 = *(int*)(ptr + num12 + 56 + num2);
						array4 = new object[8];
						array4[3] = 1;
						array4[0] = array;
						array4[2] = ex;
						array4[4] = num15;
						array4[5] = -1;
						array4[1] = -1;
						array4[7] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 56 + num2);
						break;
						IL_01e3:
						if (0 != num22)
						{
							goto IL_03fb;
						}
						num6 = *(int*)(ptr + num5 + 16 + num2);
						ex2 = (Exception)array4[2];
						array = (object[])array[0];
						array5 = new object[8];
						array5[3] = 1;
						array5[0] = array;
						array5[2] = array4[2];
						array5[4] = (int)array4[4];
						array5[5] = num5;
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
						num4 = 32;
						return;
					case 4:
						num4 = 32;
						if ((int)array[3] != 0)
						{
							num10 = (int)array[1];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 24 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[5] + 24 + num2) + 24 + num2);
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
									Exception ex3 = (Exception)array[2];
									num19 = *(int*)(ptr + num10 + 56 + num2);
									ex2 = ex3;
									array = (object[])array[0];
									object[] array4 = new object[8];
									array4[3] = 1;
									array4[0] = array;
									array4[2] = ex3;
									array4[5] = num10;
									array4[7] = 2;
									array = array4;
									num3 = *(int*)(ptr + num10 + 56 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 40 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 56 + num2);
									array[5] = num9;
									array[7] = 1;
									num3 = *(int*)(ptr + num9 + 56 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 24 + num2);
							}
							continue;
						}
						num14 = (int)array[6];
						array = (object[])array[0];
						num27 = num14;
						break;
					case 6:
						num4 = 32;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, Camera, void>)GetNameSetIn[num3])(ref num3, ref num4, ref num26, ex2, camera);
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
						num7 = *(int*)(ptr + 128 + num6 * 64 + 24 + num2);
						num8 = *(int*)(ptr + 128 + num6 * 64 + num2);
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
					num19 = *(int*)(ptr + 128 + num15 * 64 + 40 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 128 + num5 * 64 + 24 + num2);
						num22 = *(int*)(ptr + 128 + num5 * 64 + num2);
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
					num9 = *(int*)(ptr + 128 + num15 * 64 + 40 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 320 + num6 * 80 + 24 + num2);
						num8 = *(int*)(ptr + 320 + num6 * 80 + num2);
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
					num10 = *(int*)(ptr + 320 + num15 * 80 + 48 + num2);
					num9 = num10;
					while (true)
					{
						if (array != null && (int)array[3] != 0)
						{
							int num28 = (int)array[5];
							int num29;
							if (num13 == -1)
							{
								num29 = -1;
							}
							else
							{
								int num11 = *(int*)(ptr + num13 + 56 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 320 + num6 * 80 + 24 + num2);
									num14 = *(int*)(ptr + 320 + num6 * 80 + num2);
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
								num15 = *(int*)(ptr + 320 + num10 * 80 + 48 + num2);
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
									goto IL_0b39;
								}
								num3 = num27;
								break;
							}
							if ((int)array[5] == num9)
							{
								num3 = num27;
								break;
							}
							array = (object[])array[0];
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
							goto IL_0c04;
						}
						num3 = num27;
						break;
						IL_0b39:
						num10 = *(int*)(ptr + num13 + 40 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 56 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[0] = array;
							array4[6] = num27;
							array4[5] = num10;
							array4[7] = 1;
							array = array4;
							num3 = *(int*)(ptr + num10 + 56 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 24 + num2);
						continue;
						IL_0c04:
						num14 = *(int*)(ptr + num13 + 40 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 56 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[0] = array;
							array4[6] = num27;
							array4[5] = num14;
							array4[7] = 1;
							array = array4;
							num3 = *(int*)(ptr + num14 + 56 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 24 + num2);
					}
				}
			}
			catch (Exception ex4)
			{
				if (num25 != 1)
				{
					ex = ex4;
					num23 = -1;
					try001a_dispatch = 1050;
					continue;
				}
				throw ex4;
			}
		}
	}

	private unsafe static bool UnderlyingFieldgetThreeLetterISORegionName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Shader P_4)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[48]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[0] ^ 0xD6);
		((short[])P_3)[1] = 104;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[2] ^ 0xAA);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[3] ^ 0x54);
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[5] ^ 0x2F);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[8] ^ 0xC6);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[9] ^ 0xB0);
		((short[])P_3)[10] = 72;
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[11] ^ 0xFA);
		((short[])P_3)[12] = 100;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[13] ^ 0x3B);
		((short[])P_3)[14] = 101;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[15] ^ 0x81);
		((short[])P_3)[16] = 47;
		((short[])P_3)[17] = 73;
		((short[])P_3)[18] = 110;
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[19] ^ 0x39);
		((short[])P_3)[20] = 101;
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[21] ^ 0x23);
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[22] ^ 0x2E);
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[23] ^ 0x96);
		((short[])P_3)[24] = 108;
		((short[])P_3)[25] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[25] ^ 0xEE);
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[26] ^ 4);
		((short[])P_3)[27] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[27] ^ 0xB0);
		((short[])P_3)[28] = 108;
		((short[])P_3)[29] = 111;
		((short[])P_3)[30] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[30] ^ 0x52);
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[31] ^ 0x38);
		((short[])P_3)[32] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[32] ^ 0xF8);
		((short[])P_3)[33] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[33] ^ 0xF1);
		((short[])P_3)[34] = 119;
		((short[])P_3)[35] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[35] ^ 0x58);
		((short[])P_3)[36] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[36] ^ 0x7D);
		((short[])P_3)[37] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[37] ^ 0xC7);
		((short[])P_3)[38] = 110;
		((short[])P_3)[39] = 111;
		((short[])P_3)[40] = 116;
		((short[])P_3)[41] = 32;
		((short[])P_3)[42] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[42] ^ 0xA9);
		((short[])P_3)[43] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[43] ^ 0x9C);
		((short[])P_3)[44] = (short)(((byte*)Unsafe.AsPointer(ref FileHashAlgorithmShadowCopyFiles.BaseBinaryQ))[44] ^ 0x26);
		((short[])P_3)[45] = 110;
		((short[])P_3)[46] = 100;
		((short[])P_3)[47] = 46;
		logger.Error(new string((char[]?)value));
		P_1 = 0;
		return false;
	}

	private static void FieldEntryDefineInitializedData(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = ((!IsEnabled) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	private static void FailIgnoreRemoveAccess(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = ((!((Object)(object)ModuleRefFileWritableType != (Object)null)) ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	private static void ExchangeAuthorityW(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		HatColor = UnmanagedUtils.UnmanagedStructToColor(CGUI.GetChinaHatColor());
		OutlineColor = UnmanagedUtils.UnmanagedStructToColor(CGUI.GetChinaHatOutline());
		GetDocumentFUNCVIRTUAL(P_8);
		P_1 = 4;
		P_2 = 31;
	}

	private static void GregorianCalendarTargetedPatchBand(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		int num = ((((int)Mod.CurrentMode == 2) ? 1 : 0) + -1) * -1 * 1 + 37;
		P_0 = num;
	}

	private unsafe static bool ExceptionMessageKindConsoleStream(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = 99;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref EVENTACTIVITYCTRLCREATEIDKerbSmartCardLogon.GuaranteesTEraToken))[1] ^ 0xE4);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref EVENTACTIVITYCTRLCREATEIDKerbSmartCardLogon.GuaranteesTEraToken))[2] ^ 0x16);
		((short[])P_4)[3] = 118;
		((short[])P_4)[4] = 97;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref EVENTACTIVITYCTRLCREATEIDKerbSmartCardLogon.GuaranteesTEraToken))[5] ^ 0x59);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 6 + 107;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void NumSpaceEvidenceCollection(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		int num = ((P_4 < P_3.Count) ? 1 : 0) * -6 + 50;
		P_0 = num;
	}

	private static bool ExportedTypesGlobalAssemblyCache(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((!(P_11.max.y <= P_7)) ? 1 : 0) + -1) * -1 * 1 + 74;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool TypeLibFuncFlagsRSAPKCSSignatureDeformatter(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Max(P_4.extents.x, P_4.extents.z) * 0.68f;
		P_13 = num;
		P_20 = Mathf.Min(P_12, P_13);
		P_20 = Mathf.Max(P_20, 0.15f);
		P_1 = 0;
		return true;
	}

	private static void SetCanceledResourceHelper(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, Vector3 P_4, float P_5, float P_6, int P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		VTCYNormalize(P_4, P_6, P_7);
		int num = ((!DrawOutline) ? 1 : 0) * 1 + 132;
		P_0 = num;
	}

	private static bool ArrayTypeMismatchExceptionLastNodeType(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float y = P_11.max.y;
		P_7 = y;
		Bounds val = P_11;
		P_6 = val;
		bool flag = true;
		P_5 = flag;
		int num = P_9 + 1;
		P_9 = num;
		int num2 = ((P_9 < P_8.Length) ? 1 : 0) * -9 + 77;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private static void IContextAttributegetIsGenericParameter(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		AtCDatasetShortDatePattern();
		P_1 = 6;
		P_2 = 40;
	}

	private static void CreateNodeCallbackBeginScope(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Count) ? 1 : 0) * -6 + 50;
		P_0 = num2;
	}

	private static bool RegisterTrackingHandlerGetEnvoySink(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Collider val = P_16[P_9];
		P_17 = val;
		int num = (((Object)(object)P_17 == (Object)null) ? 1 : 0) * 6 + 83;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool BgeSFormDDisallowUnassigned(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = P_9 + 1;
		P_9 = num;
		int num2 = ((P_9 < P_8.Length) ? 1 : 0) * -9 + 77;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private static void StreamWriterBufferedDataLostIVector(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10, Vector3 P_11)
	{
		GL.End();
		P_1 = 0;
	}

	private unsafe static bool NotAPortableExecutableImageLoop(float value)
	{
		int num = 126;
		int num2 = 126;
		num2 = 126;
		bool result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, float, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3, value);
		}
		num2 = 126;
		return result;
	}

	private static void ISOEncoderCausalitySource(ref int P_0, ref int P_1, ref int P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		HatColor = UnmanagedUtils.UnmanagedStructToColor(CGUI.GetChinaHatColor());
		OutlineColor = UnmanagedUtils.UnmanagedStructToColor(CGUI.GetChinaHatOutline());
		Segments = 40;
		RadiusMultiplier = 0.7f;
		HeightMultiplier = 0.38f;
		VerticalOffset = -0.025f;
		MinimumRadius = 0.17f;
		MaximumRadius = 0.52f;
		DrawOutline = true;
		DrawBottom = true;
		P_1 = 0;
	}

	private static bool UCOMIPersistFileGetFieldFromHandle(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Renderer val = P_8[P_9];
		P_10 = val;
		int num = ((!ByteTypeInfogetViewAndModify(P_10)) ? 1 : 0) * 6 + 69;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void TraceLoggingMetadataCollectorAssemblyBuilderData(ScriptableRenderContext context, Camera camera)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref TargetInvocationExceptionAdministerIsolatedStorageByUser.SecuritySafeCriticalAttributeRun);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 19;
		int num4 = 19;
		num4 = 19;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		Camera val = default;
		Exception ex3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 703:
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
							num10 = *(int*)(ptr + 176 + num9 * 48 + 32 + num2);
							num11 = *(int*)(ptr + 176 + num9 * 48 + 24 + num2);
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
						int num13 = *(int*)(ptr + 176 + num12 * 48 + num2);
						int num14 = num13;
						int num15 = num14;
						int num22;
						int num18;
						while (true)
						{
							if (array != null)
							{
								if ((int)array[5] == 1)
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
											num8 = *(int*)(ptr + 320 + num9 * 40 + 24 + num2);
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
										array = (object[])array[6];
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
											num10 = *(int*)(ptr + 320 + num9 * 40 + 24 + num2);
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
										array = (object[])array[6];
										continue;
									}
								}
							}
							if (-1 != num14)
							{
								num22 = *(int*)(ptr + num14 + 56 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 56 + num2);
									if (3 != num8)
									{
										goto IL_05a5;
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
									goto IL_060d;
								}
								num14 = *(int*)(ptr + num14 + 48 + num2);
								continue;
							}
							goto IL_04d7;
							IL_05a5:
							if (2 != num8)
							{
								num14 = *(int*)(ptr + num14 + 48 + num2);
								continue;
							}
							goto IL_071f;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[1] + 48 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 56 + num2);
							if (3 != num22)
							{
								goto IL_0095;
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
								if (!((Type)obj2).IsInstanceOfType(array4[7]))
								{
									num5 = *(int*)(ptr + num5 + 48 + num2);
									continue;
								}
							}
							goto IL_00f0;
						}
						goto IL_02a0;
						IL_02a0:
						array = (object[])array[6];
						ex = (Exception)array4[7];
						num23 = (int)array4[3];
						continue;
						IL_060d:
						num18 = num6;
						num11 = *(int*)(ptr + *(int*)(ptr + num18 + 64 + num2) + 48 + num2);
						num10 = (num15 - num23) * ((num23 == -1) ? 1 : 0) + num23;
						int num24;
						while (true)
						{
							if (num10 == num11)
							{
								num24 = *(int*)(ptr + num18 + num2);
								ex2 = ex;
								array4 = new object[8];
								array4[5] = 0;
								array4[6] = array;
								array4[7] = ex;
								array4[3] = num15;
								array4[1] = num18;
								array4[0] = 0;
								array = array4;
								num3 = *(int*)(ptr + num18 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 8 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + num2);
								array4 = new object[8];
								array4[5] = 0;
								array4[6] = array;
								array4[7] = ex;
								array4[3] = num15;
								array4[1] = num9;
								array4[4] = num18;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num9 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 48 + num2);
						}
						break;
						IL_00f0:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 64 + num2) + 48 + num2);
						num15 = (int)array4[3];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + num2);
								ex2 = (Exception)array4[7];
								array = (object[])array[6];
								array5 = new object[8];
								array5[5] = 0;
								array5[6] = array;
								array5[7] = array4[7];
								array5[3] = (int)array4[3];
								array5[1] = num13;
								array5[0] = 0;
								array = array5;
								num3 = *(int*)(ptr + num13 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 8 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + num2);
								array = (object[])array[6];
								array5 = new object[8];
								array5[5] = 0;
								array5[6] = array;
								array5[7] = array4[7];
								array5[3] = (int)array4[3];
								array5[1] = num19;
								array5[4] = num13;
								array5[0] = 2;
								array = array5;
								num3 = *(int*)(ptr + num19 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 48 + num2);
						}
						break;
						IL_071f:
						num24 = *(int*)(ptr + num6 + 88 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[5] = 0;
						array4[6] = array;
						array4[7] = ex;
						array4[3] = num15;
						array4[1] = num6;
						array4[0] = 1;
						array = array4;
						num3 = *(int*)(ptr + num6 + 88 + num2);
						break;
						IL_04d7:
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
							num13 = *(int*)(ptr + num13 + 48 + num2);
						}
						num18 = *(int*)(ptr + num12 + num2);
						array4 = new object[8];
						array4[5] = 0;
						array4[6] = array;
						array4[7] = ex;
						array4[3] = num15;
						array4[1] = -1;
						array4[4] = -1;
						array4[0] = 0;
						array = array4;
						num3 = *(int*)(ptr + num12 + num2);
						break;
						IL_0095:
						if (2 != num22)
						{
							goto IL_02a0;
						}
						num6 = *(int*)(ptr + num5 + 88 + num2);
						ex2 = (Exception)array4[7];
						array = (object[])array[6];
						array5 = new object[8];
						array5[5] = 0;
						array5[6] = array;
						array5[7] = array4[7];
						array5[3] = (int)array4[3];
						array5[1] = num5;
						array5[0] = 1;
						array = array5;
						num3 = *(int*)(ptr + num5 + 88 + num2);
						break;
					}
					break;
				}
				while (true)
				{
					switch (num4)
					{
					case 0:
						num4 = 19;
						return;
					case 4:
					{
						num4 = 19;
						int num14 = num26;
						int num27 = num14;
						int num12 = num3;
						int num22 = num12;
						num14 = 0;
						int num5 = 2;
						int num8;
						int num7;
						int num6;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 176 + num6 * 48 + 32 + num2);
							num8 = *(int*)(ptr + 176 + num6 * 48 + 24 + num2);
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
						int num19 = *(int*)(ptr + 176 + num15 * 48 + num2);
						int num13 = num19;
						num8 = num27;
						num7 = 0;
						num6 = 2;
						while (true)
						{
							num5 = (num7 + num6) / 2;
							num14 = *(int*)(ptr + 176 + num5 * 48 + 32 + num2);
							num22 = *(int*)(ptr + 176 + num5 * 48 + 24 + num2);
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
						int num9 = *(int*)(ptr + 176 + num15 * 48 + num2);
						num19 = num9;
						num22 = num27;
						num14 = 0;
						num5 = 2;
						while (true)
						{
							num6 = (num14 + num5) / 2;
							num7 = *(int*)(ptr + 320 + num6 * 40 + 24 + num2);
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
						int num10 = *(int*)(ptr + 320 + num15 * 40 + num2);
						num9 = num10;
						while (true)
						{
							if (array != null && (int)array[5] != 1)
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
										num5 = *(int*)(ptr + 320 + num6 * 40 + 24 + num2);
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
											num15 = *(int*)(ptr + num15 + 48 + num2);
											continue;
										}
										goto IL_09c7;
									}
									num3 = num27;
									break;
								}
								if ((int)array[1] == num9)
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
									num22 = *(int*)(ptr + num22 + 48 + num2);
									continue;
								}
								goto IL_0a8b;
							}
							num3 = num27;
							break;
							IL_09c7:
							num10 = *(int*)(ptr + num13 + 8 + num2);
							if (num10 != -1)
							{
								num22 = *(int*)(ptr + num10 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[6] = array;
								array4[2] = num27;
								array4[1] = num10;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num10 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 48 + num2);
							continue;
							IL_0a8b:
							num14 = *(int*)(ptr + num13 + 8 + num2);
							if (num14 != -1)
							{
								num5 = *(int*)(ptr + num14 + num2);
								object[] array4 = new object[8];
								array4[5] = 1;
								array4[6] = array;
								array4[2] = num27;
								array4[1] = num14;
								array4[0] = 2;
								array = array4;
								num3 = *(int*)(ptr + num14 + num2);
								break;
							}
							num13 = *(int*)(ptr + num13 + 48 + num2);
						}
						break;
					}
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)GetNameSetIn[num3])(ref num3, ref num4, ref num26, ex2, ref val, ref ex3, ref defaultInterpolatedStringHandler, ref obj3, camera);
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
					try001a_dispatch = 703;
					continue;
				}
				throw ex4;
			}
		}
	}

	private static bool PulseIsDynamic(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		float num = P_12;
		P_13 = num;
		P_20 = Mathf.Min(P_12, P_13);
		P_20 = Mathf.Max(P_20, 0.15f);
		P_1 = 0;
		return true;
	}

	private static void STORECATEGORYSUBCATEGORYHasFieldMarshal(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		List<Player> val = ObjectPublicObLi1PlInPlInObLi1Unique.Method_Public_Static_get_List_1_Player_1();
		P_3 = val;
		int num = ((P_3 != null) ? 1 : 0) * 1 + 42;
		P_0 = num;
	}

	private static void ISTOREENUMFILESFLAGSBooleanArray(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GL.Begin(GL11.GL_LINES);
		GL.Color(OutlineColor);
		int num = 0;
		P_3 = num;
		P_0 = 146;
	}

	private static bool GetFieldTypeAndNameFromXmlAttributeWriteAttributes(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		P_1 = 0;
		return false;
	}

	private static bool getMemberAccessRevertPermitOnly(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!NotAPortableExecutableImageLoop(P_3.y)) ? 1 : 0) * 8 + 117;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void EnvelopeEndCreateInstanceAndUnwrap(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		Player val = P_3[P_4];
		P_5 = val;
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 3 + 45;
		P_0 = num;
	}

	private unsafe static bool vmTpInitializedUCOMIEnumMoniker(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref SetStubDataCLAIMSECURITYATTRIBUTEINFORMATIONV.ImporterCallbackTraceOperationCompletion))[0] ^ 0x16);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref SetStubDataCLAIMSECURITYATTRIBUTEINFORMATIONV.ImporterCallbackTraceOperationCompletion))[1] ^ 0x3C);
		((short[])P_4)[2] = 99;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref SetStubDataCLAIMSECURITYATTRIBUTEINFORMATIONV.ImporterCallbackTraceOperationCompletion))[3] ^ 0xBA);
		((short[])P_4)[4] = 110;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref SetStubDataCLAIMSECURITYATTRIBUTEINFORMATIONV.ImporterCallbackTraceOperationCompletion))[5] ^ 0xDE);
		((short[])P_4)[6] = 109;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref SetStubDataCLAIMSECURITYATTRIBUTEINFORMATIONV.ImporterCallbackTraceOperationCompletion))[7] ^ 0x74);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 7 + 106;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static bool ByteTypeInfogetViewAndModify(Renderer renderer)
	{
		int num = 94;
		int num2 = 94;
		num2 = 94;
		bool result = default;
		int num3 = default;
		string text = default;
		object obj = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref text, ref obj, renderer);
		}
		num2 = 94;
		return result;
	}

	private static void StaticIndexRangePartitionVTVOID(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref float P_4, ref float P_5, ref float P_6, GameObject P_7)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp(P_4 * RadiusMultiplier, MinimumRadius, MaximumRadius);
		P_5 = num;
		float num2 = Mathf.Max(P_5 * HeightMultiplier, 0.07f);
		P_6 = num2;
		GetFilenamewVarFlags(P_3, P_5, P_6, Mathf.Clamp(Segments, 8, 128));
		P_1 = 0;
	}

	private unsafe static void GetDirectoriesInterfaceTypeAttribute(GameObject actorObject)
	{
		int num = 62;
		int num2 = 62;
		num2 = 62;
		int num3 = default;
		Vector3 val = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Vector3, ref float, ref float, ref float, GameObject, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref num4, ref num5, ref num6, actorObject);
		}
		num2 = 62;
	}

	private static bool IRegistrationServicesSearchForChildByTag(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Shader P_4)
	{
		P_1 = 0;
		return true;
	}

	private static bool CipherModeReflectionMemberAccess(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = ((P_9 < P_8.Length) ? 1 : 0) * -9 + 77;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void FDefaultCollelemXCertificate(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		int num = ((P_3 < P_7) ? 1 : 0) * -4 + 147;
		P_0 = num;
	}

	private static bool GenerategetUseAttribute(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = ((!P_5.enabled) ? 1 : 0) * 2 + 96;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void WindowApplicationLongPath(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		P_1 = 0;
	}

	private static void CompletedefaultPermissionSetID(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, Vector3 P_4, float P_5, float P_6, int P_7)
	{
		P_1 = 0;
	}

	private unsafe static void ConcurrentStackFastPopFailedgetLocalType()
	{
		int num = 41;
		int num2 = 41;
		num2 = 41;
		int num3 = default;
		List<Player> val = default;
		int num4 = default;
		Player val2 = default;
		Actor val3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref num4, ref val2, ref val3);
		}
		num2 = 41;
	}

	private static void PrintOperatorMemberCount(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_4.Count) ? 1 : 0) * -6 + 61;
		P_0 = num2;
	}

	private static void setChannelsetPercentGroupSeparator(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, Vector3 P_4, float P_5, float P_6, int P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		HasCreationContextgetOpen(P_4, P_3, P_6, P_7);
		P_1 = 0;
	}

	private static void addProgressChangedEraToken(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10)
	{
		GL.End();
		P_1 = 0;
	}

	private unsafe static bool IDisposablegetEventTagSection(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref CheckSecuritySettingsAsymmetricKeyExchangeFormatter.FailureKindSiteString))[0] ^ 0x47);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref CheckSecuritySettingsAsymmetricKeyExchangeFormatter.FailureKindSiteString))[1] ^ 0xE8);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref CheckSecuritySettingsAsymmetricKeyExchangeFormatter.FailureKindSiteString))[2] ^ 0x97);
		((short[])P_4)[3] = 107;
		((short[])P_4)[4] = 101;
		((short[])P_4)[5] = 114;
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 9 + 104;
		P_0 = num;
		bool result = default;
		return result;
	}

	public unsafe static void DisableChinaHat()
	{
		int num = 7;
		int num2 = 7;
		num2 = 7;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 7;
	}

	private static void getIsGlobalTypeDefTokenPathSeparator(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref float P_4, ref float P_5, ref float P_6, GameObject P_7)
	{
		int num = (ProcArchSafeCspKeyHandle(P_7, out P_3, out P_4) ? 1 : 0) * 1 + 63;
		P_0 = num;
	}

	private static void GetChannelSinkPropertiesDataPointer(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = (IsEnabled ? 1 : 0) * 1 + 8;
		P_0 = num;
	}

	private static bool RealProxyFlagsGetVariables(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Collider[] array = Il2CppArrayBase<Collider>.op_Implicit(P_21.GetComponentsInChildren<Collider>(true));
		bool flag = false;
		P_14 = flag;
		P_15 = default;
		float num = float.NegativeInfinity;
		P_7 = num;
		Collider[] array2 = array;
		P_16 = array2;
		int num2 = 0;
		P_9 = num2;
		P_0 = 90;
		bool result = default;
		return result;
	}

	private static bool BeepHMACSHA(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!((Component)P_17).gameObject.activeInHierarchy) ? 1 : 0) * 3 + 86;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool setCurrentCulturesUseRandomizedStringHashing(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = ((Object)((Component)P_5).gameObject).name.ToLowerInvariant();
		P_3 = text;
		string text2 = P_3;
		object obj;
		object value = (obj = new char[4]);
		P_4 = obj;
		((short[])P_4)[0] = 105;
		((short[])P_4)[1] = 99;
		((short[])P_4)[2] = 111;
		((short[])P_4)[3] = 110;
		int num = (text2.Contains(new string((char[]?)value)) ? 1 : 0) * 10 + 103;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static bool WSTRBufferMarshalerArrayList(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[8]);
		P_4 = obj;
		((short[])P_4)[0] = 112;
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref getPropagationFlagsGetGuidArray.getAceQualifierActivationArguments))[1] ^ 0xE8);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref getPropagationFlagsGetGuidArray.getAceQualifierActivationArguments))[2] ^ 0xAC);
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref getPropagationFlagsGetGuidArray.getAceQualifierActivationArguments))[3] ^ 0x3F);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref getPropagationFlagsGetGuidArray.getAceQualifierActivationArguments))[4] ^ 0x11);
		((short[])P_4)[5] = 99;
		((short[])P_4)[6] = 108;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref getPropagationFlagsGetGuidArray.getAceQualifierActivationArguments))[7] ^ 0x76);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 3 + 110;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void GetParentTokenRemotePropertyHolderAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		P_1 = 0;
	}

	private static void GetUnderlyingTypeGetMethodSigHelper(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		int num = ((!((Object)(object)P_8 != (Object)(object)P_4)) ? 1 : 0) * 1 + 27;
		P_0 = num;
	}

	private unsafe static bool CallSiteActivationAttributesPropertyBuilder(Bounds bounds)
	{
		int num = 115;
		int num2 = 115;
		num2 = 115;
		bool result = default;
		int num3 = default;
		Vector3 val = default;
		Vector3 val2 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref val2, ref bounds);
		}
		num2 = 115;
		return result;
	}

	private static void EventDispatcherGetDaysInYear(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		P_1 = 0;
	}

	private static void ConverterEventManifestOptions(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		GetDirectoriesInterfaceTypeAttribute(((Component)P_6).gameObject);
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_3.Count) ? 1 : 0) * -6 + 50;
		P_0 = num2;
	}

	private unsafe static void stringBuilderFieldDef(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		Object.Destroy((Object)(object)ModuleRefFileWritableType);
		ModuleRefFileWritableType = null;
		IsEnabled = false;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[18]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[0] ^ 0xA5);
		((short[])P_3)[1] = 104;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[2] ^ 0x81);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[3] ^ 0x1B);
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 72;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[6] ^ 0xFD);
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = 32;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[9] ^ 8);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[10] ^ 0xA9);
		((short[])P_3)[11] = 115;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[12] ^ 0xCB);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[13] ^ 0xA8);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[14] ^ 0);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[16] ^ 0x14);
		((short[])P_3)[17] = 46;
		logger.Msg(new string((char[]?)value));
		P_1 = 0;
	}

	private static bool FormIdnaArrayTypeMismatchException(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = ((!(P_5 is LineRenderer)) ? 1 : 0) * 1 + 101;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void SEPTimeObjectMode(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		int num = ((!IsEnabled) ? 1 : 0) * 2 + 20;
		P_0 = num;
	}

	private unsafe static bool SetBaseTypeConstraintCMSASSEMBLYREFERENCEDEPENDENTASSEMBLYFLAGRESOURCEFALLBACKCULTUREINTERNAL(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Shader P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		Material val = new Material(P_4);
		object obj;
		object value = (obj = new char[18]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[0] ^ 0x31);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[1] ^ 0xC);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[2] ^ 1);
		((short[])P_3)[3] = 105;
		((short[])P_3)[4] = 117;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[5] ^ 0x2F);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[6] ^ 0x46);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[7] ^ 0xE1);
		((short[])P_3)[8] = 104;
		((short[])P_3)[9] = 105;
		((short[])P_3)[10] = 110;
		((short[])P_3)[11] = 97;
		((short[])P_3)[12] = 72;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[13] ^ 0xEC);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref GuidSchemegetSafeFileHandle.IServiceProviderThreadTransferSendObj))[14] ^ 0xFD);
		((short[])P_3)[15] = 95;
		((short[])P_3)[16] = 71;
		((short[])P_3)[17] = 76;
		((Object)val).name = new string((char[]?)value);
		((Object)val).hideFlags = (HideFlags)61;
		ModuleRefFileWritableType = val;
		Material moduleRefFileWritableType = ModuleRefFileWritableType;
		object value2 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 83;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[2] ^ 0x34);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[3] ^ 0x36);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[4] ^ 0xA2);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[5] ^ 0x9E);
		((short[])P_3)[6] = 101;
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[7] ^ 5);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ParameterInfogetConfiguration.DeserializeMethodResponseTYPEFLAGFPROXY))[8] ^ 0x72);
		moduleRefFileWritableType.SetInt(new string((char[]?)value2), 5);
		Material moduleRefFileWritableType2 = ModuleRefFileWritableType;
		object value3 = (obj = new char[9]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[0] ^ 0x91);
		((short[])P_3)[1] = 68;
		((short[])P_3)[2] = 115;
		((short[])P_3)[3] = 116;
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[4] ^ 0xED);
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[5] ^ 0xD7);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[6] ^ 0);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[7] ^ 0x97);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref ISymbolMethodgetSecurityEnabled.RecordDelayedFixupTYPEFLAGFREVERSEBIND))[8] ^ 0xA2);
		moduleRefFileWritableType2.SetInt(new string((char[]?)value3), 10);
		Material moduleRefFileWritableType3 = ModuleRefFileWritableType;
		object value4 = (obj = new char[5]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 67;
		((short[])P_3)[2] = 117;
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref GetAllCustDatagetUserInteractive.getASCIIIIDICMS))[3] ^ 0xD2);
		((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref GetAllCustDatagetUserInteractive.getASCIIIIDICMS))[4] ^ 0x74);
		moduleRefFileWritableType3.SetInt(new string((char[]?)value4), 0);
		Material moduleRefFileWritableType4 = ModuleRefFileWritableType;
		object value5 = (obj = new char[7]);
		P_3 = obj;
		((short[])P_3)[0] = 95;
		((short[])P_3)[1] = 90;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref EnumCustomAttributesHashtableDebugView.RsaFullgetRequestedExecutionLevelUIAccess))[2] ^ 0xC3);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref EnumCustomAttributesHashtableDebugView.RsaFullgetRequestedExecutionLevelUIAccess))[3] ^ 0x2D);
		((short[])P_3)[4] = 105;
		((short[])P_3)[5] = 116;
		((short[])P_3)[6] = 101;
		moduleRefFileWritableType4.SetInt(new string((char[]?)value5), 0);
		Material moduleRefFileWritableType5 = ModuleRefFileWritableType;
		object value6 = (obj = new char[6]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReadDoubleSearchForChildByTag.LineSeparatorCeq))[0] ^ 0xF);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReadDoubleSearchForChildByTag.LineSeparatorCeq))[1] ^ 0xCC);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref ReadDoubleSearchForChildByTag.LineSeparatorCeq))[2] ^ 0xB3);
		((short[])P_3)[3] = 101;
		((short[])P_3)[4] = 115;
		((short[])P_3)[5] = 116;
		moduleRefFileWritableType5.SetInt(new string((char[]?)value6), 4);
		P_1 = 0;
		return true;
	}

	private static bool ReadAllTextgetFinalStringMapped(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static bool ArgumentInvalidRegistryKeyPermissionCheckEnd(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[9]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref DefineDynamicAssemblyappendNewLine.FromStringrule))[0] ^ 0xAF);
		((short[])P_4)[1] = 110;
		((short[])P_4)[2] = 100;
		((short[])P_4)[3] = 105;
		((short[])P_4)[4] = 99;
		((short[])P_4)[5] = 97;
		((short[])P_4)[6] = 116;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref DefineDynamicAssemblyappendNewLine.FromStringrule))[7] ^ 0xCA);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref DefineDynamicAssemblyappendNewLine.FromStringrule))[8] ^ 0x4A);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 1 + 112;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void SynchronizeAccountComputersSid(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		List<LobbyPlayer> val = ((LobbyControllerBase)P_3).players.Method_Public_get_List_1_LobbyPlayer_0();
		P_4 = val;
		int num = 0;
		P_5 = num;
		P_0 = 60;
	}

	private static void EditAndContinueHelperSecurityControlFlags(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10, Vector3 P_11)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		GL.Begin(GL11.GL_TRIANGLES);
		P_3 = new Color(Mathf.Clamp01(HatColor.r * 1.2f), Mathf.Clamp01(HatColor.g * 1.2f), Mathf.Clamp01(HatColor.b * 1.2f), HatColor.a);
		int num = 0;
		P_4 = num;
		P_0 = 136;
	}

	private static void SettingsgetCategoryMembershipData(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		LobbyPlayer val = P_4[P_5];
		P_6 = val;
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 3 + 56;
		P_0 = num;
	}

	private static bool AccountComputersSidsetHostContext(ref int P_0, ref int P_1, ref int P_2)
	{
		bool onStopReflectionExtensions = OnStopReflectionExtensions;
		P_1 = 2;
		return onStopReflectionExtensions;
	}

	private static void MethodImplOptionsUCOMIEnumConnections(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int num = (((int)P_8.cameraType == 1) ? 1 : 0) * 1 + 24;
		P_0 = num;
	}

	private static bool ReadOnlyArrayListClosedDelegateOnly(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[2]);
		P_4 = obj;
		((short[])P_4)[0] = 117;
		((short[])P_4)[1] = 105;
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 5 + 108;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool SecurityObjectToXmlStringContinuationResultTaskFromTask(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((!(P_3.x >= 100f)) ? 1 : 0) + -1) * -1 * 2 + 123;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void CMSTIMEUNITTYPEHOURSLogRemotingStage(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, Vector3 P_4, float P_5, float P_6, int P_7)
	{
		int num = ((!DrawOutline) ? 1 : 0) * 1 + 132;
		P_0 = num;
	}

	private static void IsBitOperatingSystemNamedArguments(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		Actor val = P_5.Method_Public_get_Actor_0();
		P_6 = val;
		int num = (((Object)(object)P_6 == (Object)null) ? 1 : 0) * 2 + 46;
		P_0 = num;
	}

	private static void getCerAddAuditRule(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, Vector3 P_4, float P_5, float P_6, int P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_4 + Vector3.up * P_5;
		P_3 = val;
		MemberPrimitiveUnTypedsetUI(P_4, P_3, P_6, P_7);
		int num = ((!DrawBottom) ? 1 : 0) * 1 + 130;
		P_0 = num;
	}

	private static void GetPartitionsNullTextReader(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((Object)(object)((Component)P_7).gameObject == (Object)null) ? 1 : 0) * 1 + 58;
		P_0 = num;
	}

	private static bool DomainSpecificRemotingDataDeleteFile(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static bool GetTypeDescriptionMetadataSuiteName(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Shader P_4)
	{
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected Obj, but got Unknown
		object obj;
		object value = (obj = new char[23]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[0] ^ 0x63);
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[1] ^ 0x87);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[2] ^ 0x42);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[3] ^ 0x90);
		((short[])P_3)[4] = 101;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[5] ^ 0x7C);
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[6] ^ 0x69);
		((short[])P_3)[7] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[7] ^ 0x7D);
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[8] ^ 0x8D);
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[9] ^ 0xDB);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[10] ^ 0x8D);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[11] ^ 0x5C);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[12] ^ 0x21);
		((short[])P_3)[13] = 97;
		((short[])P_3)[14] = 108;
		((short[])P_3)[15] = 45;
		((short[])P_3)[16] = 67;
		((short[])P_3)[17] = 111;
		((short[])P_3)[18] = 108;
		((short[])P_3)[19] = 111;
		((short[])P_3)[20] = 114;
		((short[])P_3)[21] = 101;
		((short[])P_3)[22] = (short)(((byte*)Unsafe.AsPointer(ref getSecurityContextAddProperty.getIsAutoLayoutgetCurrentlyExecutingTaskCount))[22] ^ 0xEB);
		Shader val = Shader.Find(new string((char[]?)value));
		P_4 = val;
		int num = ((!((Object)(object)P_4 == (Object)null)) ? 1 : 0) * 1 + 17;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool addDesignerNamespaceResolveCCRESERVED(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = (((Component)P_5).gameObject.activeInHierarchy ? 1 : 0) * 1 + 98;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool CodePageHeaderTypeNameConverter(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static bool LoadFromCryptoAPITransform(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[5]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref TokenHasRestrictionsApplicationState.NextOffsetGuidPropertySet))[0] ^ 0xD7);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref TokenHasRestrictionsApplicationState.NextOffsetGuidPropertySet))[1] ^ 0x52);
		((short[])P_4)[2] = 103;
		((short[])P_4)[3] = 104;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref TokenHasRestrictionsApplicationState.NextOffsetGuidPropertySet))[4] ^ 0x93);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 2 + 111;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void setBinderResourceManagerCultureNotFoundInConfigFile(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)P_4 / (float)P_8 * (float)Math.PI * 2f;
		P_5 = num;
		float num2 = (float)(P_4 + 1) / (float)P_8 * (float)Math.PI * 2f;
		P_6 = num2;
		Vector3 val = new Vector3(P_9.x + Mathf.Cos(P_5) * P_10, P_9.y, P_9.z + Mathf.Sin(P_5) * P_10);
		P_7 = new Vector3(P_9.x + Mathf.Cos(P_6) * P_10, P_9.y, P_9.z + Mathf.Sin(P_6) * P_10);
		GL.Color(P_3);
		GL.Vertex(P_9);
		GL.Color(P_3);
		GL.Vertex(P_7);
		GL.Color(P_3);
		GL.Vertex(val);
		int num3 = P_4 + 1;
		P_4 = num3;
		int num4 = ((P_4 < P_8) ? 1 : 0) * -2 + 141;
		P_0 = num4;
	}

	private static void ParseDisplayNameStrongNameKeyGen(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		GetDirectoriesInterfaceTypeAttribute(((Component)P_7).gameObject);
		int num = P_5 + 1;
		P_5 = num;
		int num2 = ((P_5 < P_4.Count) ? 1 : 0) * -6 + 61;
		P_0 = num2;
	}

	private static bool getDynamicBaseGetUniqueObjectForIUnknown(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = P_3.z < 100f;
		P_1 = 0;
		return result;
	}

	private static void setParameterCreatePermission(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		RenderPipelineManager.endCameraRendering -= InlineStringGetXmlTypeForInteropType;
		InlineStringGetXmlTypeForInteropType = null;
		int num = ((!((Object)(object)ModuleRefFileWritableType != (Object)null)) ? 1 : 0) * 1 + 12;
		P_0 = num;
	}

	private unsafe static bool CommandLineIServerFormatterSinkProvider(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[6]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref ReadOnlyArrayListUrlMembershipCondition.IMapSharedBool))[0] ^ 0x31);
		((short[])P_4)[1] = (short)(((byte*)Unsafe.AsPointer(ref ReadOnlyArrayListUrlMembershipCondition.IMapSharedBool))[1] ^ 0x4F);
		((short[])P_4)[2] = (short)(((byte*)Unsafe.AsPointer(ref ReadOnlyArrayListUrlMembershipCondition.IMapSharedBool))[2] ^ 0xA4);
		((short[])P_4)[3] = 101;
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref ReadOnlyArrayListUrlMembershipCondition.IMapSharedBool))[4] ^ 0xD2);
		((short[])P_4)[5] = 116;
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 4 + 109;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool DefineGlobalMethodaddContractFailed(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		P_4.Encapsulate(P_11);
		int num = (((!(P_11.max.y <= P_7)) ? 1 : 0) + -1) * -1 * 1 + 74;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool DebuggerHiddenAttributeDescriptionMetadataErrorReportUrl(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		P_19 = new Vector3(P_6.center.x, P_6.max.y + VerticalOffset, P_6.center.z);
		float num = Mathf.Max(P_6.extents.x, P_6.extents.z);
		P_12 = num;
		int num2 = (P_3 ? 1 : 0) * 1 + 79;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private static bool OutOfMemoryExceptionEventItfInfo(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((!(P_18.max.y <= P_7)) ? 1 : 0) + -1) * -1 * 1 + 88;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool OnSerializingAttributeFailed(ref int P_0, ref int P_1, ref int P_2, float P_3)
	{
		int num = (float.IsNaN(P_3) ? 1 : 0) * 1 + 127;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void ArraySubTypeSortedList(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		int num = (ModuleRefFileWritableType.SetPass(0) ? 1 : 0) * 1 + 33;
		P_0 = num;
	}

	private static bool GetGenericMethodDefinitiongetIconFile(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		P_19 = default;
		P_20 = 0f;
		int num = ((!((Object)(object)P_21 == (Object)null)) ? 1 : 0) * 1 + 66;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void VTPTRArraySingleString(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		int num = ((!((Object)(object)P_8 == (Object)null)) ? 1 : 0) * 1 + 22;
		P_0 = num;
	}

	private unsafe static void ValueTypeDependentHandle(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[39]);
		P_3 = obj;
		((short[])P_3)[0] = 67;
		((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[1] ^ 0x61);
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[2] ^ 0xA3);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[3] ^ 0xD3);
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 72;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[6] ^ 0xB3);
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = 58;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[9] ^ 0x17);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[10] ^ 3);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[11] ^ 0xCC);
		((short[])P_3)[12] = 105;
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[13] ^ 0xC8);
		((short[])P_3)[14] = 101;
		((short[])P_3)[15] = 100;
		((short[])P_3)[16] = 32;
		((short[])P_3)[17] = 116;
		((short[])P_3)[18] = 111;
		((short[])P_3)[19] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[19] ^ 0x1A);
		((short[])P_3)[20] = 99;
		((short[])P_3)[21] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[21] ^ 0x28);
		((short[])P_3)[22] = 101;
		((short[])P_3)[23] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[23] ^ 0x9F);
		((short[])P_3)[24] = 116;
		((short[])P_3)[25] = 101;
		((short[])P_3)[26] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[26] ^ 0xE3);
		((short[])P_3)[27] = 71;
		((short[])P_3)[28] = 76;
		((short[])P_3)[29] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[29] ^ 0x7D);
		((short[])P_3)[30] = 109;
		((short[])P_3)[31] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[31] ^ 0xEA);
		((short[])P_3)[32] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[32] ^ 0xB1);
		((short[])P_3)[33] = 101;
		((short[])P_3)[34] = 114;
		((short[])P_3)[35] = 105;
		((short[])P_3)[36] = 97;
		((short[])P_3)[37] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[37] ^ 0x5C);
		((short[])P_3)[38] = (short)(((byte*)Unsafe.AsPointer(ref LPArrayStateManagerRunningState.ArgumentNullExceptionThreadPoolWaitOrTimerCallback))[38] ^ 0xBC);
		logger.Error(new string((char[]?)value));
		P_1 = 0;
	}

	unsafe static ChinaHat()
	{
		getIsCompatibilityBehaviorDefinedThrowOnUnmappableCharUseAssem();
		int num = 148;
		int num2 = 148;
		num2 = 148;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, void>)GetNameSetIn[num])(ref num, ref num2, ref num3);
		}
		num2 = 148;
	}

	private static bool CreateNewLatencyMode(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		P_1 = 0;
		return false;
	}

	private static void ICustomPropertyProviderReplicator(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		P_1 = 0;
	}

	private static void GetDigitValueWriteByte(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)P_3 / (float)P_7 * (float)Math.PI * 2f;
		P_4 = num;
		float num2 = (float)(P_3 + 1) / (float)P_7 * (float)Math.PI * 2f;
		P_5 = num2;
		P_6 = new Vector3(P_8.x + Mathf.Cos(P_4) * P_9, P_8.y, P_8.z + Mathf.Sin(P_4) * P_9);
		Vector3 val = new Vector3(P_8.x + Mathf.Cos(P_5) * P_9, P_8.y, P_8.z + Mathf.Sin(P_5) * P_9);
		GL.Vertex(P_6);
		GL.Vertex(val);
		int num3 = ((P_3 % 5 != 0) ? 1 : 0) * 1 + 144;
		P_0 = num3;
	}

	private static bool CipherModegetExecutionContext(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float y = P_18.max.y;
		P_7 = y;
		Bounds val = P_18;
		P_15 = val;
		bool flag = true;
		P_14 = flag;
		int num = P_9 + 1;
		P_9 = num;
		int num2 = ((P_9 < P_16.Length) ? 1 : 0) * -9 + 91;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private static void ActionRemoveAll(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		int num = 0;
		P_4 = num;
		P_0 = 49;
	}

	private static void getApartmentStateMetadataSectionCdfIdentity(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		P_3 = new Color(HatColor.r * 0.65f, HatColor.g * 0.65f, HatColor.b * 0.65f, HatColor.a * 0.85f);
		GL.Begin(GL11.GL_TRIANGLES);
		int num = 0;
		P_4 = num;
		P_0 = 140;
	}

	private unsafe static bool NewGuidUNKNOWN(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[9]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[0] ^ 0x78);
		((short[])P_4)[1] = 97;
		((short[])P_4)[2] = 109;
		((short[])P_4)[3] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[3] ^ 0x99);
		((short[])P_4)[4] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[4] ^ 0x69);
		((short[])P_4)[5] = 108;
		((short[])P_4)[6] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[6] ^ 0x20);
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[7] ^ 0xF6);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref AssemblyFlagsAddClassAttribute.NewobjTYPEKIND))[8] ^ 0x83);
		int num = (text.Contains(new string((char[]?)value)) ? 1 : 0) * 8 + 105;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool XMLSpaceCreateAttribute(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Vector3 size = P_5.size;
		P_3 = size;
		Vector3 center = P_5.center;
		P_4 = center;
		int num = ((!NotAPortableExecutableImageLoop(P_3.x)) ? 1 : 0) * 9 + 116;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void TYPEFLAGFRESTRICTEDGetInteropFieldTypeAndNameFromXmlAttribute(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_1 = 0;
	}

	private static bool NoCodeDownloadEnsureByteCapacity(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((!(P_3.y >= 100f)) ? 1 : 0) + -1) * -1 * 1 + 124;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool getObjectUrlLowest(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!NotAPortableExecutableImageLoop(P_4.x)) ? 1 : 0) * 6 + 119;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void ObjectCloneHelpergetIsThreadOwnerTrackingEnabled(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_5 = P_3;
		Instance logger = Melon<Mod>.Logger;
		P_6 = new DefaultInterpolatedStringHandler(27, 1);
		object obj;
		object value = (obj = new char[27]);
		P_7 = obj;
		((short[])P_7)[0] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[0] ^ 0x33);
		((short[])P_7)[1] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[1] ^ 0xF7);
		((short[])P_7)[2] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[2] ^ 0xD8);
		((short[])P_7)[3] = 110;
		((short[])P_7)[4] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[4] ^ 0xC2);
		((short[])P_7)[5] = 72;
		((short[])P_7)[6] = 97;
		((short[])P_7)[7] = 116;
		((short[])P_7)[8] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[8] ^ 0x64);
		((short[])P_7)[9] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[9] ^ 0xBE);
		((short[])P_7)[10] = 101;
		((short[])P_7)[11] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[11] ^ 0x75);
		((short[])P_7)[12] = 100;
		((short[])P_7)[13] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[13] ^ 0xDA);
		((short[])P_7)[14] = 114;
		((short[])P_7)[15] = 32;
		((short[])P_7)[16] = 101;
		((short[])P_7)[17] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[17] ^ 0x92);
		((short[])P_7)[18] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[18] ^ 0x9A);
		((short[])P_7)[19] = 101;
		((short[])P_7)[20] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[20] ^ 0x3D);
		((short[])P_7)[21] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[21] ^ 0x30);
		((short[])P_7)[22] = (short)(((byte*)Unsafe.AsPointer(ref setKeySpecsetCurrencyDecimalSeparator.LoaderOptimizationPropertyName))[22] ^ 0x25);
		((short[])P_7)[23] = 111;
		((short[])P_7)[24] = 110;
		((short[])P_7)[25] = 58;
		((short[])P_7)[26] = 32;
		P_6.AppendLiteral(new string((char[]?)value));
		P_6.AppendFormatted(P_5);
		logger.Error(P_6.ToStringAndClear());
		P_1 = 4;
		P_2 = 31;
	}

	private static void GetSerialNumberCommonOemLinks(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		P_1 = 0;
	}

	private static void MCMkeysFaultgetEncoding(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		GL.PushMatrix();
		P_0 = 35;
	}

	private static void FnPtrPermission(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		int num = (((Object)(object)ModuleRefFileWritableType == (Object)null) ? 1 : 0) * 1 + 21;
		P_0 = num;
	}

	private static bool getIsFamilyAndAssemblyApplicationBasePath(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!NotAPortableExecutableImageLoop(P_4.z)) ? 1 : 0) * 4 + 121;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool FileSystemInfoXmlDecl(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = P_17.bounds;
		P_18 = bounds;
		int num = ((!CallSiteActivationAttributesPropertyBuilder(P_18)) ? 1 : 0) * 2 + 87;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool GetTokenForIMessage(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = ((P_5 is TrailRenderer) ? 1 : 0) * 1 + 100;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void RevertIServerChannelSinkProvider(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = ((!((MulticastDelegate)(object)InlineStringGetXmlTypeForInteropType != (MulticastDelegate)null)) ? 1 : 0) * 1 + 10;
		P_0 = num;
	}

	private static bool getKindHasCurrent(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = (P_14 ? 1 : 0) * 1 + 92;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool IIteratorResolvedAssemblyFiles(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = (((Object)(object)P_5 == (Object)null) ? 1 : 0) * 3 + 95;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool PrinterVarpush(ref int P_0, ref int P_1, ref int P_2, float P_3)
	{
		bool result = !float.IsInfinity(P_3);
		P_1 = 0;
		return result;
	}

	private unsafe static void GetFilenamewVarFlags(Vector3 baseCenter, float radius, float height, int segments)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int num = 129;
		int num2 = 129;
		num2 = 129;
		int num3 = default;
		Vector3 val = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, baseCenter, height, radius, segments);
		}
		num2 = 129;
	}

	private static bool getReturnValuePanicLevel(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = ((!P_5) ? 1 : 0) * 3 + 78;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void UnlockStreamWrapper(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		int num = (setFirstDayOfWeekBuiltinNetworkConfigurationOperatorsSid() ? 1 : 0) * 1 + 5;
		P_0 = num;
	}

	private unsafe static bool BinaryTrackInfoBigMul(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		string text = P_3;
		object obj;
		object value = (obj = new char[11]);
		P_4 = obj;
		((short[])P_4)[0] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetWindowClassEntry.AddClaimsCodePage))[0] ^ 0x4A);
		((short[])P_4)[1] = 110;
		((short[])P_4)[2] = 116;
		((short[])P_4)[3] = 101;
		((short[])P_4)[4] = 114;
		((short[])P_4)[5] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetWindowClassEntry.AddClaimsCodePage))[5] ^ 0x63);
		((short[])P_4)[6] = 99;
		((short[])P_4)[7] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetWindowClassEntry.AddClaimsCodePage))[7] ^ 0x89);
		((short[])P_4)[8] = (short)(((byte*)Unsafe.AsPointer(ref XMLSnippetWindowClassEntry.AddClaimsCodePage))[8] ^ 0xF6);
		((short[])P_4)[9] = 111;
		((short[])P_4)[10] = 110;
		int num = ((!text.Contains(new string((char[]?)value))) ? 1 : 0) * 1 + 113;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void getPathToObject(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GL.Vertex(P_6);
		GL.Vertex(P_10);
		int num = P_3 + 1;
		P_3 = num;
		int num2 = ((P_3 < P_7) ? 1 : 0) * -4 + 147;
		P_0 = num2;
	}

	private static void TimeSpanParseFaultCode(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		P_1 = 0;
	}

	private static void getEscapedCodeBaseGetLastWriteTime(ref int P_0, ref int P_1, ref int P_2, bool P_3)
	{
		OnStopReflectionExtensions = P_3;
		P_1 = 0;
	}

	private static bool SystemDirectoryAddOrUpdate(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref Shader P_4)
	{
		int num = ((!((Object)(object)ModuleRefFileWritableType != (Object)null)) ? 1 : 0) * 1 + 15;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void XmlNsForClrTypeWriteAllText(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!((Object)(object)((LobbyControllerBase)P_3).players == (Object)null)) ? 1 : 0) * 1 + 53;
		P_0 = num;
	}

	private static bool OtherNotAssignedCrossAppDomainSink(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		P_19 = new Vector3(P_15.center.x, P_15.max.y + VerticalOffset, P_15.center.z);
		P_20 = Mathf.Max(P_15.extents.x, P_15.extents.z);
		P_20 = Mathf.Max(P_20, 0.15f);
		P_1 = 0;
		return true;
	}

	private static void SaveDouble(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10)
	{
		int num = ((P_4 < P_8) ? 1 : 0) * -2 + 141;
		P_0 = num;
	}

	private static bool PermissionSetXmlSegmentNewEnum(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!P_17.enabled) ? 1 : 0) * 5 + 84;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void BlockSizeReaderWriterLock(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		GL.PopMatrix();
		P_1 = 4;
	}

	private static void ConstrainedgetSectionID(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		GL.End();
		P_1 = 0;
	}

	private unsafe static bool ProcArchSafeCspKeyHandle(GameObject actorObject, out Vector3 baseCenter, out float horizontalExtent)
	{
		int num = 65;
		int num2 = 65;
		num2 = 65;
		bool result = default;
		int num3 = default;
		bool flag = default;
		Bounds val = default;
		bool flag2 = default;
		Bounds val2 = default;
		float num4 = default;
		Renderer[] array = default;
		int num5 = default;
		Renderer val3 = default;
		Bounds val4 = default;
		float num6 = default;
		float num7 = default;
		bool flag3 = default;
		Bounds val5 = default;
		Collider[] array2 = default;
		Collider val6 = default;
		Bounds val7 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref flag, ref val, ref flag2, ref val2, ref num4, ref array, ref num5, ref val3, ref val4, ref num6, ref num7, ref flag3, ref val5, ref array2, ref val6, ref val7, ref baseCenter, ref horizontalExtent, actorObject);
		}
		num2 = 65;
		return result;
	}

	private static bool PrimaryInteropAssemblyAttributeDirectorySecurity(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = P_10.bounds;
		P_11 = bounds;
		int num = ((!CallSiteActivationAttributesPropertyBuilder(P_11)) ? 1 : 0) * 5 + 70;
		P_0 = num;
		bool result = default;
		return result;
	}

	private unsafe static void GetObjectgetIsValueType(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		InlineStringGetXmlTypeForInteropType = DelegateSupport.ConvertDelegate<Action<ScriptableRenderContext, Camera>>((Delegate)new Action<ScriptableRenderContext, Camera>(TraceLoggingMetadataCollectorAssemblyBuilderData));
		RenderPipelineManager.endCameraRendering += InlineStringGetXmlTypeForInteropType;
		IsEnabled = true;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[17]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[0] ^ 0xC5);
		((short[])P_3)[1] = 104;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[2] ^ 0x3C);
		((short[])P_3)[3] = 110;
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[5] ^ 0xC8);
		((short[])P_3)[6] = 97;
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[8] ^ 0xA5);
		((short[])P_3)[9] = 101;
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[10] ^ 0xAE);
		((short[])P_3)[11] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[11] ^ 0xE0);
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[12] ^ 0x4E);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[13] ^ 0xA4);
		((short[])P_3)[14] = 101;
		((short[])P_3)[15] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[15] ^ 0xE);
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref VARFLAGFSOURCERegisterTypeForComClients.MethodSignatureGetStandardSandbox))[16] ^ 0x7B);
		logger.Msg(new string((char[]?)value));
		P_1 = 0;
	}

	private static void TwoLetterISOLanguageNameAddMemoryPressure(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref float P_4, ref float P_5, ref float P_6, GameObject P_7)
	{
		P_1 = 0;
	}

	private static bool ValueTypeFixupInfogetRelativeSearchPath(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((Object)(object)((Component)P_17).gameObject == (Object)null) ? 1 : 0) * 4 + 85;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void VARFLAGFNONBROWSABLEForkJoin(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_1 = 0;
	}

	private static void getInfrastructureMethodBuilderInstantiation(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10, Vector3 P_11)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)P_4 / (float)P_8 * (float)Math.PI * 2f;
		P_5 = num;
		float num2 = (float)(P_4 + 1) / (float)P_8 * (float)Math.PI * 2f;
		P_6 = num2;
		P_7 = new Vector3(P_9.x + Mathf.Cos(P_5) * P_10, P_9.y, P_9.z + Mathf.Sin(P_5) * P_10);
		Vector3 val = new Vector3(P_9.x + Mathf.Cos(P_6) * P_10, P_9.y, P_9.z + Mathf.Sin(P_6) * P_10);
		GL.Color(P_3);
		GL.Vertex(P_11);
		GL.Color(HatColor);
		GL.Vertex(P_7);
		GL.Color(HatColor);
		GL.Vertex(val);
		int num3 = P_4 + 1;
		P_4 = num3;
		int num4 = ((P_4 < P_8) ? 1 : 0) * -2 + 137;
		P_0 = num4;
	}

	private static void AcquireWriterLockgetSerializationFormatter(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		P_1 = 0;
	}

	private static bool WriteArrayConstrainedCopy(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		int num = (((Object)(object)((Component)P_5).gameObject == (Object)null) ? 1 : 0) * 1 + 97;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool XmlAttributeIsValueCreated(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = P_9 + 1;
		P_9 = num;
		int num2 = ((P_9 < P_16.Length) ? 1 : 0) * -9 + 91;
		P_0 = num2;
		bool result = default;
		return result;
	}

	private unsafe static void ReleaseComObjectgetResourceFallbackCulture(ref int P_0, ref int P_1, ref int P_2, ref object P_3)
	{
		IsEnabled = false;
		Instance logger = Melon<Mod>.Logger;
		object obj;
		object value = (obj = new char[18]);
		P_3 = obj;
		((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[0] ^ 0xA5);
		((short[])P_3)[1] = 104;
		((short[])P_3)[2] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[2] ^ 0x81);
		((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[3] ^ 0x1B);
		((short[])P_3)[4] = 97;
		((short[])P_3)[5] = 72;
		((short[])P_3)[6] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[6] ^ 0xFD);
		((short[])P_3)[7] = 116;
		((short[])P_3)[8] = 32;
		((short[])P_3)[9] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[9] ^ 8);
		((short[])P_3)[10] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[10] ^ 0xA9);
		((short[])P_3)[11] = 115;
		((short[])P_3)[12] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[12] ^ 0xCB);
		((short[])P_3)[13] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[13] ^ 0xA8);
		((short[])P_3)[14] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[14] ^ 0);
		((short[])P_3)[15] = 101;
		((short[])P_3)[16] = (short)(((byte*)Unsafe.AsPointer(ref CMSFILEHASHALGORITHMSHAsetRole.DateTimeTypeInfoDynamicPartitionEnumeratorForIndexRangeAbstract))[16] ^ 0x14);
		((short[])P_3)[17] = 46;
		logger.Msg(new string((char[]?)value));
		P_1 = 0;
	}

	private static void ChannelUrisThreadAbortException(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_0 = 29;
	}

	private static void SchemaVersionDecoderUTFFallbackBuffer(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		ConcurrentStackFastPopFailedgetLocalType();
		P_1 = 6;
		P_2 = 40;
	}

	private unsafe static bool setFirstDayOfWeekBuiltinNetworkConfigurationOperatorsSid()
	{
		int num = 14;
		int num2 = 14;
		num2 = 14;
		bool result = default;
		int num3 = default;
		object obj = default;
		Shader val = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref obj, ref val);
		}
		num2 = 14;
		return result;
	}

	private static bool OffsetLowIsJITOptimizerDisabled(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Renderer[] array = Il2CppArrayBase<Renderer>.op_Implicit(P_21.GetComponentsInChildren<Renderer>(true));
		bool flag = false;
		P_3 = flag;
		P_4 = default;
		bool flag2 = false;
		P_5 = flag2;
		P_6 = default;
		float num = float.NegativeInfinity;
		P_7 = num;
		Renderer[] array2 = array;
		P_8 = array2;
		int num2 = 0;
		P_9 = num2;
		P_0 = 76;
		bool result = default;
		return result;
	}

	private static void MessageIdsetPrivateBinPath(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		P_1 = 0;
	}

	private static bool GetTypeAndMethodNameFromSoapActionLimitSize(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!NotAPortableExecutableImageLoop(P_3.z)) ? 1 : 0) * 7 + 118;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool FindComponentsByDefinitiongetPathDiscovery(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = (P_3 ? 1 : 0) * 1 + 71;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void CreateConstructionReturnMessageRuntimeFieldInfo(ref int P_0, ref int P_1, ref int P_2, ref List<Player> P_3, ref int P_4, ref Player P_5, ref Actor P_6)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = (((Object)(object)((Component)P_6).gameObject == (Object)null) ? 1 : 0) * 1 + 47;
		P_0 = num;
	}

	private static void CommonStartMenuGetFileLineNumber(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref Camera P_4, ref Exception P_5, ref DefaultInterpolatedStringHandler P_6, ref object P_7, Camera P_8)
	{
		P_1 = 0;
	}

	private static bool getReflectionOnlyIsNestedFamORAssem(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!NotAPortableExecutableImageLoop(P_4.y)) ? 1 : 0) * 5 + 120;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool TristateMoveFile(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		P_1 = 0;
		return false;
	}

	private unsafe static void HasCreationContextgetOpen(Vector3 baseCenter, Vector3 tip, float radius, int segments)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int num = 142;
		int num2 = 142;
		num2 = 142;
		int num3 = default;
		int num4 = default;
		float num5 = default;
		float num6 = default;
		Vector3 val = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref num4, ref num5, ref num6, ref val, segments, baseCenter, radius, tip);
		}
		num2 = 142;
	}

	private static bool RenewOnCallTimeReplicator(ref int P_0, ref int P_1, ref int P_2, ref Vector3 P_3, ref Vector3 P_4, ref Bounds P_5)
	{
		int num = (((!(P_3.sqrMagnitude <= 0.0001f)) ? 1 : 0) + -1) * -1 * 3 + 122;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static void GetUpperBoundMultiDomainHost(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		LobbyController val = LobbyController.Method_Public_Static_get_LobbyController_PDM_0();
		P_3 = val;
		int num = (((Object)(object)P_3 == (Object)null) ? 1 : 0) * 1 + 52;
		P_0 = num;
	}

	private static bool ASMCACHEFirstFourDayWeek(ref int P_0, ref int P_1, ref int P_2, ref string P_3, ref object P_4, Renderer P_5)
	{
		P_1 = 0;
		return true;
	}

	private static void getByteLengthChildren(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		ActorModel val = P_6.field_Public_LobbyCharacter_0.Method_Public_get_ActorModel_0();
		P_7 = val;
		int num = (((Object)(object)P_7 == (Object)null) ? 1 : 0) * 2 + 57;
		P_0 = num;
	}

	private static void SEPUnkAppDomainManagerAssembly(ref int P_0, ref int P_1, ref int P_2, ref LobbyController P_3, ref List<LobbyPlayer> P_4, ref int P_5, ref LobbyPlayer P_6, ref ActorModel P_7)
	{
		int num = ((P_5 < P_4.Count) ? 1 : 0) * -6 + 61;
		P_0 = num;
	}

	private unsafe static void MemberPrimitiveUnTypedsetUI(Vector3 baseCenter, Vector3 tip, float radius, int segments)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int num = 134;
		int num2 = 134;
		num2 = 134;
		int num3 = default;
		Color val = default;
		int num4 = default;
		float num5 = default;
		float num6 = default;
		Vector3 val2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref num4, ref num5, ref num6, ref val2, segments, baseCenter, radius, tip);
		}
		num2 = 134;
	}

	private unsafe static void AtCDatasetShortDatePattern()
	{
		int num = 51;
		int num2 = 51;
		num2 = 51;
		int num3 = default;
		LobbyController val = default;
		List<LobbyPlayer> val2 = default;
		int num4 = default;
		LobbyPlayer val3 = default;
		ActorModel val4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref val2, ref num4, ref val3, ref val4);
		}
		num2 = 51;
	}

	private static void getUrlGetMinute(ref int P_0, ref int P_1, ref int P_2, ref Color P_3, ref int P_4, ref float P_5, ref float P_6, ref Vector3 P_7, int P_8, Vector3 P_9, float P_10, Vector3 P_11)
	{
		int num = ((P_4 < P_8) ? 1 : 0) * -2 + 137;
		P_0 = num;
	}

	private static bool CMSSECTIONIDPERMISSIONSETSECTIONUCOMIExpando(ref int P_0, ref int P_1, ref int P_2, ref bool P_3, ref Bounds P_4, ref bool P_5, ref Bounds P_6, ref float P_7, ref Renderer[] P_8, ref int P_9, ref Renderer P_10, ref Bounds P_11, ref float P_12, ref float P_13, ref bool P_14, ref Bounds P_15, ref Collider[] P_16, ref Collider P_17, ref Bounds P_18, ref Vector3 P_19, ref float P_20, GameObject P_21)
	{
		int num = ((P_9 < P_16.Length) ? 1 : 0) * -9 + 91;
		P_0 = num;
		bool result = default;
		return result;
	}

	private static bool ToUpperDouble(ref int P_0, ref int P_1, ref int P_2, float P_3)
	{
		P_1 = 0;
		return false;
	}

	public unsafe static void EnableChinaHat()
	{
		int num = 2;
		int num2 = 2;
		num2 = 2;
		int num3 = default;
		object obj = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref object, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref obj);
		}
		num2 = 2;
	}

	private unsafe static void VTCYNormalize(Vector3 center, float radius, int segments)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int num = 138;
		int num2 = 138;
		num2 = 138;
		int num3 = default;
		Color val = default;
		int num4 = default;
		float num5 = default;
		float num6 = default;
		Vector3 val2 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, void>)GetNameSetIn[num])(ref num, ref num2, ref num3, ref val, ref num4, ref num5, ref num6, ref val2, segments, center, radius);
		}
		num2 = 138;
	}

	private static void bufferSizeConstrained(ref int P_0, ref int P_1, ref int P_2, ref int P_3, ref float P_4, ref float P_5, ref Vector3 P_6, int P_7, Vector3 P_8, float P_9, Vector3 P_10)
	{
		int num = P_3 + 1;
		P_3 = num;
		int num2 = ((P_3 < P_7) ? 1 : 0) * -4 + 147;
		P_0 = num2;
	}

	private static void SuppressFinalizeExceptionTypeToken(ref int P_0, ref int P_1, ref int P_2, Exception P_3, Camera P_4)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		GL.LoadProjectionMatrix(P_4.projectionMatrix);
		GL.modelview = P_4.worldToCameraMatrix;
		int num = ((!CGUI.IsChinaHatInLobby()) ? 1 : 0) * 2 + 36;
		P_0 = num;
	}

	private unsafe static void getIsCompatibilityBehaviorDefinedThrowOnUnmappableCharUseAssem()
	{
		GetNameSetIn = new IntPtr[149];
		GetNameSetIn[0] = (nint)(delegate*<ref int, ref int, ref int, bool>)(&AccountComputersSidsetHostContext);
		GetNameSetIn[1] = (nint)(delegate*<ref int, ref int, ref int, bool, void>)(&getEscapedCodeBaseGetLastWriteTime);
		GetNameSetIn[2] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&FieldEntryDefineInitializedData);
		GetNameSetIn[3] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&EventDispatcherGetDaysInYear);
		GetNameSetIn[4] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&UnlockStreamWrapper);
		GetNameSetIn[5] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&ValueTypeDependentHandle);
		GetNameSetIn[6] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&GetObjectgetIsValueType);
		GetNameSetIn[7] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&GetChannelSinkPropertiesDataPointer);
		GetNameSetIn[8] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&WindowApplicationLongPath);
		GetNameSetIn[9] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&RevertIServerChannelSinkProvider);
		GetNameSetIn[10] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&setParameterCreatePermission);
		GetNameSetIn[11] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&FailIgnoreRemoveAccess);
		GetNameSetIn[12] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&stringBuilderFieldDef);
		GetNameSetIn[13] = (nint)(delegate*<ref int, ref int, ref int, ref object, void>)(&ReleaseComObjectgetResourceFallbackCulture);
		GetNameSetIn[14] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)(&SystemDirectoryAddOrUpdate);
		GetNameSetIn[15] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)(&IRegistrationServicesSearchForChildByTag);
		GetNameSetIn[16] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)(&GetTypeDescriptionMetadataSuiteName);
		GetNameSetIn[17] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)(&UnderlyingFieldgetThreeLetterISORegionName);
		GetNameSetIn[18] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref Shader, bool>)(&SetBaseTypeConstraintCMSASSEMBLYREFERENCEDEPENDENTASSEMBLYFLAGRESOURCEFALLBACKCULTUREINTERNAL);
		GetNameSetIn[19] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&SEPTimeObjectMode);
		GetNameSetIn[20] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&FnPtrPermission);
		GetNameSetIn[21] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&VTPTRArraySingleString);
		GetNameSetIn[22] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&VARFLAGFNONBROWSABLEForkJoin);
		GetNameSetIn[23] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&MethodImplOptionsUCOMIEnumConnections);
		GetNameSetIn[24] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&SilentDecrement);
		GetNameSetIn[25] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&getShortTimePatternRecordFixup);
		GetNameSetIn[26] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&GetUnderlyingTypeGetMethodSigHelper);
		GetNameSetIn[27] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&CommonStartMenuGetFileLineNumber);
		GetNameSetIn[28] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&ChannelUrisThreadAbortException);
		GetNameSetIn[29] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&ExchangeAuthorityW);
		GetNameSetIn[30] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&ObjectCloneHelpergetIsThreadOwnerTrackingEnabled);
		GetNameSetIn[31] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref Camera, ref Exception, ref DefaultInterpolatedStringHandler, ref object, Camera, void>)(&TYPEFLAGFRESTRICTEDGetInteropFieldTypeAndNameFromXmlAttribute);
		GetNameSetIn[32] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&ArraySubTypeSortedList);
		GetNameSetIn[33] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&GetParentTokenRemotePropertyHolderAttribute);
		GetNameSetIn[34] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&MCMkeysFaultgetEncoding);
		GetNameSetIn[35] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&SuppressFinalizeExceptionTypeToken);
		GetNameSetIn[36] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&GregorianCalendarTargetedPatchBand);
		GetNameSetIn[37] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&IContextAttributegetIsGenericParameter);
		GetNameSetIn[38] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&SchemaVersionDecoderUTFFallbackBuffer);
		GetNameSetIn[39] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&BlockSizeReaderWriterLock);
		GetNameSetIn[40] = (nint)(delegate*<ref int, ref int, ref int, Exception, Camera, void>)(&GetSerialNumberCommonOemLinks);
		GetNameSetIn[41] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&STORECATEGORYSUBCATEGORYHasFieldMarshal);
		GetNameSetIn[42] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&MessageIdsetPrivateBinPath);
		GetNameSetIn[43] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&ActionRemoveAll);
		GetNameSetIn[44] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&EnvelopeEndCreateInstanceAndUnwrap);
		GetNameSetIn[45] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&IsBitOperatingSystemNamedArguments);
		GetNameSetIn[46] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&CreateConstructionReturnMessageRuntimeFieldInfo);
		GetNameSetIn[47] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&ConverterEventManifestOptions);
		GetNameSetIn[48] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&CreateNodeCallbackBeginScope);
		GetNameSetIn[49] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&NumSpaceEvidenceCollection);
		GetNameSetIn[50] = (nint)(delegate*<ref int, ref int, ref int, ref List<Player>, ref int, ref Player, ref Actor, void>)(&AcquireWriterLockgetSerializationFormatter);
		GetNameSetIn[51] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&GetUpperBoundMultiDomainHost);
		GetNameSetIn[52] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&XmlNsForClrTypeWriteAllText);
		GetNameSetIn[53] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&TimeSpanParseFaultCode);
		GetNameSetIn[54] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&SynchronizeAccountComputersSid);
		GetNameSetIn[55] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&SettingsgetCategoryMembershipData);
		GetNameSetIn[56] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&getByteLengthChildren);
		GetNameSetIn[57] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&GetPartitionsNullTextReader);
		GetNameSetIn[58] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&ParseDisplayNameStrongNameKeyGen);
		GetNameSetIn[59] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&PrintOperatorMemberCount);
		GetNameSetIn[60] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&SEPUnkAppDomainManagerAssembly);
		GetNameSetIn[61] = (nint)(delegate*<ref int, ref int, ref int, ref LobbyController, ref List<LobbyPlayer>, ref int, ref LobbyPlayer, ref ActorModel, void>)(&ICustomPropertyProviderReplicator);
		GetNameSetIn[62] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref float, ref float, ref float, GameObject, void>)(&getIsGlobalTypeDefTokenPathSeparator);
		GetNameSetIn[63] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref float, ref float, ref float, GameObject, void>)(&TwoLetterISOLanguageNameAddMemoryPressure);
		GetNameSetIn[64] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref float, ref float, ref float, GameObject, void>)(&StaticIndexRangePartitionVTVOID);
		GetNameSetIn[65] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&GetGenericMethodDefinitiongetIconFile);
		GetNameSetIn[66] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&CodePageHeaderTypeNameConverter);
		GetNameSetIn[67] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&OffsetLowIsJITOptimizerDisabled);
		GetNameSetIn[68] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&UCOMIPersistFileGetFieldFromHandle);
		GetNameSetIn[69] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&PrimaryInteropAssemblyAttributeDirectorySecurity);
		GetNameSetIn[70] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&FindComponentsByDefinitiongetPathDiscovery);
		GetNameSetIn[71] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&FImmediateBindSegmentSeparator);
		GetNameSetIn[72] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&DefineGlobalMethodaddContractFailed);
		GetNameSetIn[73] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&ExportedTypesGlobalAssemblyCache);
		GetNameSetIn[74] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&ArrayTypeMismatchExceptionLastNodeType);
		GetNameSetIn[75] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&BgeSFormDDisallowUnassigned);
		GetNameSetIn[76] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&CipherModeReflectionMemberAccess);
		GetNameSetIn[77] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&getReturnValuePanicLevel);
		GetNameSetIn[78] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&DebuggerHiddenAttributeDescriptionMetadataErrorReportUrl);
		GetNameSetIn[79] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&PulseIsDynamic);
		GetNameSetIn[80] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&TypeLibFuncFlagsRSAPKCSSignatureDeformatter);
		GetNameSetIn[81] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&RealProxyFlagsGetVariables);
		GetNameSetIn[82] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&RegisterTrackingHandlerGetEnvoySink);
		GetNameSetIn[83] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&PermissionSetXmlSegmentNewEnum);
		GetNameSetIn[84] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&ValueTypeFixupInfogetRelativeSearchPath);
		GetNameSetIn[85] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&BeepHMACSHA);
		GetNameSetIn[86] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&FileSystemInfoXmlDecl);
		GetNameSetIn[87] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&OutOfMemoryExceptionEventItfInfo);
		GetNameSetIn[88] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&CipherModegetExecutionContext);
		GetNameSetIn[89] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&XmlAttributeIsValueCreated);
		GetNameSetIn[90] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&CMSSECTIONIDPERMISSIONSETSECTIONUCOMIExpando);
		GetNameSetIn[91] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&getKindHasCurrent);
		GetNameSetIn[92] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&ReadAllTextgetFinalStringMapped);
		GetNameSetIn[93] = (nint)(delegate*<ref int, ref int, ref int, ref bool, ref Bounds, ref bool, ref Bounds, ref float, ref Renderer[], ref int, ref Renderer, ref Bounds, ref float, ref float, ref bool, ref Bounds, ref Collider[], ref Collider, ref Bounds, ref Vector3, ref float, GameObject, bool>)(&OtherNotAssignedCrossAppDomainSink);
		GetNameSetIn[94] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&IIteratorResolvedAssemblyFiles);
		GetNameSetIn[95] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&GenerategetUseAttribute);
		GetNameSetIn[96] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&WriteArrayConstrainedCopy);
		GetNameSetIn[97] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&addDesignerNamespaceResolveCCRESERVED);
		GetNameSetIn[98] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&GetFieldTypeAndNameFromXmlAttributeWriteAttributes);
		GetNameSetIn[99] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&GetTokenForIMessage);
		GetNameSetIn[100] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&FormIdnaArrayTypeMismatchException);
		GetNameSetIn[101] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&CreateNewLatencyMode);
		GetNameSetIn[102] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&setCurrentCulturesUseRandomizedStringHashing);
		GetNameSetIn[103] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&IDisposablegetEventTagSection);
		GetNameSetIn[104] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&NewGuidUNKNOWN);
		GetNameSetIn[105] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&vmTpInitializedUCOMIEnumMoniker);
		GetNameSetIn[106] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&ExceptionMessageKindConsoleStream);
		GetNameSetIn[107] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&ReadOnlyArrayListClosedDelegateOnly);
		GetNameSetIn[108] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&CommandLineIServerFormatterSinkProvider);
		GetNameSetIn[109] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&WSTRBufferMarshalerArrayList);
		GetNameSetIn[110] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&LoadFromCryptoAPITransform);
		GetNameSetIn[111] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&ArgumentInvalidRegistryKeyPermissionCheckEnd);
		GetNameSetIn[112] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&BinaryTrackInfoBigMul);
		GetNameSetIn[113] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&TristateMoveFile);
		GetNameSetIn[114] = (nint)(delegate*<ref int, ref int, ref int, ref string, ref object, Renderer, bool>)(&ASMCACHEFirstFourDayWeek);
		GetNameSetIn[115] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&XMLSpaceCreateAttribute);
		GetNameSetIn[116] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&getMemberAccessRevertPermitOnly);
		GetNameSetIn[117] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&GetTypeAndMethodNameFromSoapActionLimitSize);
		GetNameSetIn[118] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&getObjectUrlLowest);
		GetNameSetIn[119] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&getReflectionOnlyIsNestedFamORAssem);
		GetNameSetIn[120] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&getIsFamilyAndAssemblyApplicationBasePath);
		GetNameSetIn[121] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&RenewOnCallTimeReplicator);
		GetNameSetIn[122] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&SecurityObjectToXmlStringContinuationResultTaskFromTask);
		GetNameSetIn[123] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&NoCodeDownloadEnsureByteCapacity);
		GetNameSetIn[124] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&getDynamicBaseGetUniqueObjectForIUnknown);
		GetNameSetIn[125] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, ref Vector3, ref Bounds, bool>)(&DomainSpecificRemotingDataDeleteFile);
		GetNameSetIn[126] = (nint)(delegate*<ref int, ref int, ref int, float, bool>)(&OnSerializingAttributeFailed);
		GetNameSetIn[127] = (nint)(delegate*<ref int, ref int, ref int, float, bool>)(&PrinterVarpush);
		GetNameSetIn[128] = (nint)(delegate*<ref int, ref int, ref int, float, bool>)(&ToUpperDouble);
		GetNameSetIn[129] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)(&getCerAddAuditRule);
		GetNameSetIn[130] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)(&SetCanceledResourceHelper);
		GetNameSetIn[131] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)(&CMSTIMEUNITTYPEHOURSLogRemotingStage);
		GetNameSetIn[132] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)(&setChannelsetPercentGroupSeparator);
		GetNameSetIn[133] = (nint)(delegate*<ref int, ref int, ref int, ref Vector3, Vector3, float, float, int, void>)(&CompletedefaultPermissionSetID);
		GetNameSetIn[134] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&EditAndContinueHelperSecurityControlFlags);
		GetNameSetIn[135] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&getInfrastructureMethodBuilderInstantiation);
		GetNameSetIn[136] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&getUrlGetMinute);
		GetNameSetIn[137] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&StreamWriterBufferedDataLostIVector);
		GetNameSetIn[138] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, void>)(&getApartmentStateMetadataSectionCdfIdentity);
		GetNameSetIn[139] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, void>)(&setBinderResourceManagerCultureNotFoundInConfigFile);
		GetNameSetIn[140] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, void>)(&SaveDouble);
		GetNameSetIn[141] = (nint)(delegate*<ref int, ref int, ref int, ref Color, ref int, ref float, ref float, ref Vector3, int, Vector3, float, void>)(&addProgressChangedEraToken);
		GetNameSetIn[142] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&ISTOREENUMFILESFLAGSBooleanArray);
		GetNameSetIn[143] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&GetDigitValueWriteByte);
		GetNameSetIn[144] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&getPathToObject);
		GetNameSetIn[145] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&bufferSizeConstrained);
		GetNameSetIn[146] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&FDefaultCollelemXCertificate);
		GetNameSetIn[147] = (nint)(delegate*<ref int, ref int, ref int, ref int, ref float, ref float, ref Vector3, int, Vector3, float, Vector3, void>)(&ConstrainedgetSectionID);
		GetNameSetIn[148] = (nint)(delegate*<ref int, ref int, ref int, void>)(&ISOEncoderCausalitySource);
	}
}
