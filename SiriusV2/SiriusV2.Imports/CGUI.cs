using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SiriusV2.Information.ContainsKeygetMajor;
using SiriusV2.Information.getMaxDegreeOfParallelismAssemblyInformationalVersionAttribute;
using SiriusV2.Structures;

namespace SiriusV2.Imports;

[getAccessEntriesRestore(1)]
[GetPrimeHSTRINGHEADER(0)]
public class CGUI
{
	[GetPrimeHSTRINGHEADER(0)]
	public struct PlayerListEntry
	{
		public IntPtr Player;

		[MarshalAs(UnmanagedType.LPStr)]
		public string Nickname;

		[MarshalAs(UnmanagedType.LPStr)]
		public string Id;

		[MarshalAs(UnmanagedType.I1)]
		public bool IsNeighbor;

		public int Index;

		private static IntPtr[] RegisterAssemblyBINDOPTS;

		private unsafe static void NetworkServiceSidWaitDelegate(ref int P_0, ref int P_1, ref int P_2, ref object P_3, ref PlayerListEntry P_4, IntPtr P_5, string P_6, string P_7, bool P_8, int P_9)
		{
			P_4.Player = P_5;
			string text = P_6;
			if (text == null)
			{
				object obj;
				object value = (obj = new char[7]);
				P_3 = obj;
				((short[])P_3)[0] = (short)(((byte*)Unsafe.AsPointer(ref SiteStringSend.CultureDataEndGetRequestStream))[0] ^ 0xBB);
				((short[])P_3)[1] = (short)(((byte*)Unsafe.AsPointer(ref SiteStringSend.CultureDataEndGetRequestStream))[1] ^ 0x6F);
				((short[])P_3)[2] = 107;
				((short[])P_3)[3] = (short)(((byte*)Unsafe.AsPointer(ref SiteStringSend.CultureDataEndGetRequestStream))[3] ^ 0xE2);
				((short[])P_3)[4] = (short)(((byte*)Unsafe.AsPointer(ref SiteStringSend.CultureDataEndGetRequestStream))[4] ^ 0xB1);
				((short[])P_3)[5] = 119;
				((short[])P_3)[6] = 110;
				text = new string((char[]?)value);
			}
			P_4.Nickname = text;
			P_4.Id = P_7 ?? string.Empty;
			P_4.IsNeighbor = P_8;
			P_4.Index = P_9;
			P_1 = 2;
		}

		public unsafe PlayerListEntry(IntPtr player, string nickname, string id, bool isNeighbor, int index)
		{
			int num = 0;
			int num2 = 0;
			num2 = 0;
			int num3 = default;
			object obj = default;
			while (num2 != 2)
			{
				((delegate*<ref int, ref int, ref int, ref object, ref PlayerListEntry, IntPtr, string, string, bool, int, void>)RegisterAssemblyBINDOPTS[num])(ref num, ref num2, ref num3, ref obj, ref this, player, nickname, id, isNeighbor, index);
			}
			num2 = 0;
		}

		static PlayerListEntry()
		{
			StaticTRACEQUERYINFOCLASS();
		}

		private unsafe static void StaticTRACEQUERYINFOCLASS()
		{
			RegisterAssemblyBINDOPTS = new IntPtr[1];
			RegisterAssemblyBINDOPTS[0] = (nint)(delegate*<ref int, ref int, ref int, ref object, ref PlayerListEntry, IntPtr, string, string, bool, int, void>)(&NetworkServiceSidWaitDelegate);
		}
	}

	[GetPrimeHSTRINGHEADER(0)]
	public sealed class PlayerListItem<[GetPrimeHSTRINGHEADER(2)] TPlayer>
	{
		[CompilerGenerated]
		private readonly TPlayer RemotingXmlConfigFileDataResourceScope;

		[CompilerGenerated]
		private readonly string VTHRESULTStrongNameTokenFromAssembly;

		[CompilerGenerated]
		private readonly string DateTimeParseRecord;

		[CompilerGenerated]
		private readonly bool IsSubsetOfTypeSByte;

		[CompilerGenerated]
		private readonly int TryGetReturnMessage;

		public TPlayer Player
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				int[] array = new int[7] { 0, 0, 0, 0, 0, 1, 0 };
				TPlayer result = default;
				while (true)
				{
					if (num2 == 0)
					{
						num2 = 5;
						break;
					}
					switch (array[num + 0])
					{
					default:
						goto IL_002f;
					case 0:
						break;
					}
					break;
					IL_002f:
					TPlayer val = RemotingXmlConfigFileDataResourceScope;
					num2 = 0;
					result = val;
				}
				return result;
			}
		}

		public string Nickname
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				int[] array = new int[7] { 0, 0, 0, 0, 0, 1, 0 };
				string result = default;
				while (true)
				{
					if (num2 == 0)
					{
						num2 = 5;
						break;
					}
					switch (array[num + 0])
					{
					default:
						goto IL_002f;
					case 0:
						break;
					}
					break;
					IL_002f:
					string text = VTHRESULTStrongNameTokenFromAssembly;
					num2 = 0;
					result = text;
				}
				return result;
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				int[] array = new int[7] { 0, 0, 0, 0, 0, 1, 0 };
				string result = default;
				while (true)
				{
					if (num2 == 0)
					{
						num2 = 5;
						break;
					}
					switch (array[num + 0])
					{
					default:
						goto IL_002f;
					case 0:
						break;
					}
					break;
					IL_002f:
					string text = DateTimeParseRecord;
					num2 = 0;
					result = text;
				}
				return result;
			}
		}

		public bool IsNeighbor
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				int[] array = new int[7] { 0, 0, 0, 0, 0, 1, 0 };
				bool result = default;
				while (true)
				{
					if (num2 == 0)
					{
						num2 = 5;
						break;
					}
					switch (array[num + 0])
					{
					default:
						goto IL_002f;
					case 0:
						break;
					}
					break;
					IL_002f:
					bool flag = IsSubsetOfTypeSByte;
					num2 = 0;
					result = flag;
				}
				return result;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				int num = 5;
				int num2 = 5;
				num2 = 5;
				int[] array = new int[7] { 0, 0, 0, 0, 0, 1, 0 };
				int result = default;
				while (true)
				{
					if (num2 == 0)
					{
						num2 = 5;
						break;
					}
					switch (array[num + 0])
					{
					default:
						goto IL_002f;
					case 0:
						break;
					}
					break;
					IL_002f:
					int num3 = TryGetReturnMessage;
					num2 = 0;
					result = num3;
				}
				return result;
			}
		}

		public unsafe PlayerListItem(TPlayer player, string nickname, string id, bool isNeighbor, int index)
		{
			int num = 6;
			int num2 = 6;
			num2 = 6;
			int[] array = new int[7] { 0, 0, 0, 0, 0, 0, 1 };
			while (num2 != 0)
			{
				switch (array[num + 0])
				{
				case 0:
					return;
				}
				base._002Ector();
				RemotingXmlConfigFileDataResourceScope = player;
				string text = nickname;
				if (text == null)
				{
					object obj;
					object value = (obj = new char[7]);
					((short[])obj)[0] = 85;
					((short[])obj)[1] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionTOKENSTATISTICS.RegisterTrackingHandlerIContextProperty))[1] ^ 0xA3);
					((short[])obj)[2] = 107;
					((short[])obj)[3] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionTOKENSTATISTICS.RegisterTrackingHandlerIContextProperty))[3] ^ 0x52);
					((short[])obj)[4] = 111;
					((short[])obj)[5] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionTOKENSTATISTICS.RegisterTrackingHandlerIContextProperty))[5] ^ 0x6C);
					((short[])obj)[6] = (short)(((byte*)Unsafe.AsPointer(ref OSVersionTOKENSTATISTICS.RegisterTrackingHandlerIContextProperty))[6] ^ 0x17);
					text = new string((char[]?)value);
				}
				VTHRESULTStrongNameTokenFromAssembly = text;
				DateTimeParseRecord = id ?? string.Empty;
				IsSubsetOfTypeSByte = isNeighbor;
				TryGetReturnMessage = index;
				num2 = 0;
			}
			num2 = 6;
		}
	}

	[getAccessEntriesRestore(0)]
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate void SelectPlayerDelegate(IntPtr player, [MarshalAs(UnmanagedType.I1)] bool lobby);

	private static IntPtr[] InternalMessageWrapperGetEvents;

	private static void GetArgObjectMode(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		P_3[P_4] = P_5[P_4];
		int num = P_4 + 1;
		P_4 = num;
		int num2 = ((P_4 < P_5.Count) ? 1 : 0) * -2 + 7;
		P_0 = num2;
	}

	[DllImport("GUI.dll")]
	public static extern void SetUserData([MarshalAs(UnmanagedType.LPStr)] string username, [MarshalAs(UnmanagedType.LPStr)] string expiry, bool loginned);

	[DllImport("GUI.dll")]
	public static extern bool IsUnlockSkinsEnabled();

	private static void getDirectoryWinNative(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.playfabid);
		int num = ((!(P_4.lobbypass != IntPtr.Zero)) ? 1 : 0) * 1 + 19;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsCrossEmotionsEnabled();

	private static void ArgumentOutOfRangeNeedNonNegNumCancel(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.lobbyname != IntPtr.Zero)) ? 1 : 0) * 1 + 21;
		P_0 = num;
	}

	private static void RegisteredChannelGetResult(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.lobbypass != IntPtr.Zero)) ? 1 : 0) * 1 + 19;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsInitialized();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetChinaHatColor();

	[DllImport("GUI.dll")]
	public static extern int GetOtherItemsChamsMode();

	private static void MacCodePageWellKnownClientTypeEntry(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.nickname != IntPtr.Zero)) ? 1 : 0) * 1 + 15;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetOtherKeyColor();

	[DllImport("GUI.dll")]
	public static extern int GetCurrentSeason();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerChamsNeighborColor();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerESPNeighborBoxColor();

	public unsafe CGUI()
	{
		int num = 26;
		int num2 = 26;
		num2 = 26;
		int num3 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, CGUI, void>)InternalMessageWrapperGetEvents[num])(ref num, ref num2, ref num3, this);
		}
		num2 = 26;
	}

	[DllImport("GUI.dll")]
	public static extern float GetViewModelOffsetZ();

	private static void getAlgorithmIdCallConvThiscall(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.gamemode);
		int num = ((!(P_4.nickname != IntPtr.Zero)) ? 1 : 0) * 1 + 15;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern float GetSkyboxAnimationSpeed();

	[DllImport("GUI.dll")]
	public static extern bool IsTimeIsUpPressed();

	private static void flushStreamHS(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.position);
		P_1 = 2;
	}

	private static void ConsoleKeyGetResourceSet(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		string text = P_6;
		if (text == null)
		{
			object obj;
			object value = (obj = new char[0]);
			P_5 = obj;
			text = new string((char[]?)value);
		}
		P_4.gamemode = Marshal.StringToHGlobalAnsi(text);
		string text2 = P_7;
		if (text2 == null)
		{
			object obj;
			object value2 = (obj = new char[0]);
			P_5 = obj;
			text2 = new string((char[]?)value2);
		}
		P_4.nickname = Marshal.StringToHGlobalAnsi(text2);
		string text3 = P_8;
		if (text3 == null)
		{
			object obj;
			object value3 = (obj = new char[0]);
			P_5 = obj;
			text3 = new string((char[]?)value3);
		}
		P_4.playfabid = Marshal.StringToHGlobalAnsi(text3);
		string text4 = P_9;
		if (text4 == null)
		{
			object obj;
			object value4 = (obj = new char[0]);
			P_5 = obj;
			text4 = new string((char[]?)value4);
		}
		P_4.lobbypass = Marshal.StringToHGlobalAnsi(text4);
		string text5 = P_10;
		if (text5 == null)
		{
			object obj;
			object value5 = (obj = new char[0]);
			P_5 = obj;
			text5 = new string((char[]?)value5);
		}
		P_4.lobbyname = Marshal.StringToHGlobalAnsi(text5);
		string text6 = P_11;
		if (text6 == null)
		{
			object obj;
			object value6 = (obj = new char[0]);
			P_5 = obj;
			text6 = new string((char[]?)value6);
		}
		P_4.position = Marshal.StringToHGlobalAnsi(text6);
		SendGameData(ref P_4);
		P_1 = 5;
		P_2 = 25;
	}

	[DllImport("GUI.dll")]
	public static extern void ClearSpawnableItems();

	[DllImport("GUI.dll")]
	public static extern bool IsFlyEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsPlayerESPShowDistanceEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsSilentAimEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerESPKidNameColor();

	public unsafe static void SetPlayers(bool lobby, IReadOnlyList<PlayerListEntry> players)
	{
		int num = 1;
		int num2 = 1;
		num2 = 1;
		int num3 = default;
		PlayerListEntry[] array = default;
		int num4 = default;
		while (num2 != 0)
		{
			((delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)InternalMessageWrapperGetEvents[num])(ref num, ref num2, ref num3, ref array, ref num4, players, lobby);
		}
		num2 = 1;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsCustomWorldEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetSkyboxTintColor();

	public unsafe static void PrepareAndSend(string mode, string nick, string pfid, string pass, string name, string pos)
	{
		byte* ptr = (byte*)Unsafe.AsPointer(ref InfoSoapXmlNsForClrType.HasInfoProviderName);
		int num = 1;
		int num2 = *(sbyte*)(&num) * 4;
		int num3 = 10;
		int num4 = 10;
		num4 = 10;
		int try001a_dispatch = -1;
		object[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		Exception ex = default;
		int num23 = default;
		Exception ex2 = default;
		int num25 = default;
		int num26 = default;
		GameData gameData = default;
		object obj3 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try001a_dispatch)
				{
				case 1064:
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
							num10 = *(int*)(ptr + 144 + num9 * 64 + 24 + num2);
							num11 = *(int*)(ptr + 144 + num9 * 64 + 32 + num2);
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
						int num13 = *(int*)(ptr + 144 + num12 * 64 + 40 + num2);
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
										num18 = *(int*)(ptr + num14 + 48 + num2);
										num11 = 0;
										num10 = 2;
										while (true)
										{
											num9 = (num11 + num10) / 2;
											num8 = *(int*)(ptr + 336 + num9 * 72 + 32 + num2);
											num7 = *(int*)(ptr + 336 + num9 * 72 + 24 + num2);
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
										num12 = *(int*)(ptr + 336 + num13 * 72 + 48 + num2);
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
									int num19 = (int)array[6];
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
										num6 = *(int*)(ptr + num14 + 48 + num2);
										num7 = 0;
										num8 = 2;
										while (true)
										{
											num9 = (num7 + num8) / 2;
											num10 = *(int*)(ptr + 336 + num9 * 72 + 32 + num2);
											num11 = *(int*)(ptr + 336 + num9 * 72 + 24 + num2);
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
										num13 = *(int*)(ptr + 336 + num12 * 72 + 48 + num2);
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
								num22 = *(int*)(ptr + num14 + 32 + num2);
								num6 = num22;
								while (num6 != -1)
								{
									num8 = *(int*)(ptr + num6 + 40 + num2);
									if (2 != num8)
									{
										goto IL_0724;
									}
									num7 = *(int*)(ptr + num6 + 56 + num2);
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
											num6 = *(int*)(ptr + num6 + 72 + num2);
											continue;
										}
									}
									goto IL_078c;
								}
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_064f;
							IL_0724:
							if (1 != num8)
							{
								num14 = *(int*)(ptr + num14 + 24 + num2);
								continue;
							}
							goto IL_08ab;
						}
						object[] array4 = array;
						num5 = *(int*)(ptr + (int)array4[5] + 72 + num2);
						while (num5 != -1)
						{
							num22 = *(int*)(ptr + num5 + 40 + num2);
							if (2 != num22)
							{
								goto IL_01f1;
							}
							num14 = *(int*)(ptr + num5 + 56 + num2);
							if (num14 != -1)
							{
								object obj2 = array2[num14];
								if (obj2 == null)
								{
									array2[num14] = Type.GetTypeFromHandle(array3[num14]);
									obj2 = array2[num14];
								}
								if (!((Type)obj2).IsInstanceOfType(array4[1]))
								{
									num5 = *(int*)(ptr + num5 + 72 + num2);
									continue;
								}
							}
							goto IL_024c;
						}
						goto IL_0409;
						IL_0409:
						array = (object[])array[4];
						ex = (Exception)array4[1];
						num23 = (int)array4[7];
						continue;
						IL_078c:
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
								array4[4] = array;
								array4[1] = ex;
								array4[7] = num15;
								array4[5] = num18;
								array4[6] = 2;
								array = array4;
								num3 = *(int*)(ptr + num18 + 48 + num2);
								break;
							}
							num9 = *(int*)(ptr + num10 + 40 + num2);
							if (num9 != -1)
							{
								num24 = *(int*)(ptr + num9 + 48 + num2);
								array4 = new object[8];
								array4[3] = 1;
								array4[4] = array;
								array4[1] = ex;
								array4[7] = num15;
								array4[5] = num9;
								array4[2] = num18;
								array4[6] = 1;
								array = array4;
								num3 = *(int*)(ptr + num9 + 48 + num2);
								break;
							}
							num10 = *(int*)(ptr + num10 + 24 + num2);
						}
						break;
						IL_024c:
						num13 = num5;
						num12 = *(int*)(ptr + *(int*)(ptr + num13 + 32 + num2) + 24 + num2);
						num15 = (int)array4[7];
						object[] array5;
						while (true)
						{
							if (num15 == num12)
							{
								num6 = *(int*)(ptr + num13 + 48 + num2);
								ex2 = (Exception)array4[1];
								array = (object[])array[4];
								array5 = new object[8];
								array5[3] = 1;
								array5[4] = array;
								array5[1] = array4[1];
								array5[7] = (int)array4[7];
								array5[5] = num13;
								array5[6] = 2;
								array = array5;
								num3 = *(int*)(ptr + num13 + 48 + num2);
								break;
							}
							int num19 = *(int*)(ptr + num15 + 40 + num2);
							if (num19 != -1)
							{
								num6 = *(int*)(ptr + num19 + 48 + num2);
								array = (object[])array[4];
								array5 = new object[8];
								array5[3] = 1;
								array5[4] = array;
								array5[1] = array4[1];
								array5[7] = (int)array4[7];
								array5[5] = num19;
								array5[2] = num13;
								array5[6] = 1;
								array = array5;
								num3 = *(int*)(ptr + num19 + 48 + num2);
								break;
							}
							num15 = *(int*)(ptr + num15 + 24 + num2);
						}
						break;
						IL_08ab:
						num24 = *(int*)(ptr + num6 + 16 + num2);
						ex2 = ex;
						array4 = new object[8];
						array4[3] = 1;
						array4[4] = array;
						array4[1] = ex;
						array4[7] = num15;
						array4[5] = num6;
						array4[6] = 0;
						array = array4;
						num3 = *(int*)(ptr + num6 + 16 + num2);
						break;
						IL_064f:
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
						num18 = *(int*)(ptr + num12 + 48 + num2);
						array4 = new object[8];
						array4[3] = 1;
						array4[4] = array;
						array4[1] = ex;
						array4[7] = num15;
						array4[5] = -1;
						array4[2] = -1;
						array4[6] = 2;
						array = array4;
						num3 = *(int*)(ptr + num12 + 48 + num2);
						break;
						IL_01f1:
						if (1 != num22)
						{
							goto IL_0409;
						}
						num6 = *(int*)(ptr + num5 + 16 + num2);
						ex2 = (Exception)array4[1];
						array = (object[])array[4];
						array5 = new object[8];
						array5[3] = 1;
						array5[4] = array;
						array5[1] = array4[1];
						array5[7] = (int)array4[7];
						array5[5] = num5;
						array5[6] = 0;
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
						num4 = 10;
						return;
					case 2:
						num4 = 10;
						if ((int)array[3] != 0)
						{
							num10 = (int)array[2];
							if (num10 == -1)
							{
								num22 = -1;
								num15 = -1;
							}
							else
							{
								num22 = *(int*)(ptr + num10 + 32 + num2);
								num15 = *(int*)(ptr + *(int*)(ptr + (int)array[5] + 32 + num2) + 24 + num2);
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
									Exception ex3 = (Exception)array[1];
									num19 = *(int*)(ptr + num10 + 48 + num2);
									ex2 = ex3;
									array = (object[])array[4];
									object[] array4 = new object[8];
									array4[3] = 1;
									array4[4] = array;
									array4[1] = ex3;
									array4[5] = num10;
									array4[6] = 2;
									array = array4;
									num3 = *(int*)(ptr + num10 + 48 + num2);
									break;
								}
								num9 = *(int*)(ptr + num15 + 40 + num2);
								if (num9 != -1)
								{
									num19 = *(int*)(ptr + num9 + 48 + num2);
									array[5] = num9;
									array[6] = 1;
									num3 = *(int*)(ptr + num9 + 48 + num2);
									break;
								}
								num15 = *(int*)(ptr + num15 + 24 + num2);
							}
							continue;
						}
						num14 = (int)array[0];
						array = (object[])array[4];
						num27 = num14;
						break;
					case 5:
						num4 = 10;
						num9 = num26;
						num27 = num9;
						break;
					default:
						((delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)InternalMessageWrapperGetEvents[num3])(ref num3, ref num4, ref num26, ex2, ref gameData, ref obj3, mode, nick, pfid, pass, name, pos);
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
						num7 = *(int*)(ptr + 144 + num6 * 64 + 24 + num2);
						num8 = *(int*)(ptr + 144 + num6 * 64 + 32 + num2);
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
					num19 = *(int*)(ptr + 144 + num15 * 64 + 40 + num2);
					int num13 = num19;
					num8 = num27;
					num7 = 0;
					num6 = 2;
					while (true)
					{
						num5 = (num7 + num6) / 2;
						num14 = *(int*)(ptr + 144 + num5 * 64 + 24 + num2);
						num22 = *(int*)(ptr + 144 + num5 * 64 + 32 + num2);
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
					num9 = *(int*)(ptr + 144 + num15 * 64 + 40 + num2);
					num19 = num9;
					num22 = num27;
					num14 = 0;
					num5 = 2;
					while (true)
					{
						num6 = (num14 + num5) / 2;
						num7 = *(int*)(ptr + 336 + num6 * 72 + 32 + num2);
						num8 = *(int*)(ptr + 336 + num6 * 72 + 24 + num2);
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
					num10 = *(int*)(ptr + 336 + num15 * 72 + 48 + num2);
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
								int num11 = *(int*)(ptr + num13 + 48 + num2);
								num8 = 0;
								num7 = 2;
								while (true)
								{
									num6 = (num8 + num7) / 2;
									num5 = *(int*)(ptr + 336 + num6 * 72 + 32 + num2);
									num14 = *(int*)(ptr + 336 + num6 * 72 + 24 + num2);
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
								num15 = *(int*)(ptr + 336 + num10 * 72 + 48 + num2);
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
									goto IL_0b62;
								}
								num3 = num27;
								break;
							}
							if ((int)array[5] == num9)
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
								num22 = *(int*)(ptr + num22 + 24 + num2);
								continue;
							}
							goto IL_0c2d;
						}
						num3 = num27;
						break;
						IL_0b62:
						num10 = *(int*)(ptr + num13 + 40 + num2);
						if (num10 != -1)
						{
							num22 = *(int*)(ptr + num10 + 48 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[4] = array;
							array4[0] = num27;
							array4[5] = num10;
							array4[6] = 1;
							array = array4;
							num3 = *(int*)(ptr + num10 + 48 + num2);
							break;
						}
						num13 = *(int*)(ptr + num13 + 24 + num2);
						continue;
						IL_0c2d:
						num14 = *(int*)(ptr + num13 + 40 + num2);
						if (num14 != -1)
						{
							num5 = *(int*)(ptr + num14 + 48 + num2);
							object[] array4 = new object[8];
							array4[3] = 0;
							array4[4] = array;
							array4[0] = num27;
							array4[5] = num14;
							array4[6] = 1;
							array = array4;
							num3 = *(int*)(ptr + num14 + 48 + num2);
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
					try001a_dispatch = 1064;
					continue;
				}
				throw ex4;
			}
		}
	}

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetBlueKeyColor();

	[DllImport("GUI.dll")]
	public static extern bool IsUnlockEmotionsEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetYellowKeyColor();

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void ClearSelectedPlayer([MarshalAs(UnmanagedType.I1)] bool lobby);

	private static void MultiByteSetFault(ref int P_0, ref int P_1, ref int P_2, CGUI P_3)
	{
		((object)P_3)._002Ector();
		P_1 = 0;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsKeyChamsEnabled();

	public unsafe static string GetNameForChange()
	{
		int num = 9;
		int num2 = 9;
		num2 = 9;
		string result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, string>)InternalMessageWrapperGetEvents[num])(ref num, ref num2, ref num3);
		}
		num2 = 9;
		return result;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsJumpCirclesEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsAntiPasswordsEnabled();

	[DllImport("GUI.dll")]
	public static extern int GetFlySpeed();

	[DllImport("GUI.dll")]
	public static extern bool IsManInHatPressed();

	[DllImport("GUI.dll")]
	public static extern bool IsRifleInfinityAmmoEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsChinaHatInLobby();

	[DllImport("GUI.dll")]
	public static extern bool IsCustomWorldInLobby();

	[DllImport("GUI.dll")]
	public static extern float GetSkyboxRotationSpeed();

	private static void DXNNDScArgs(ref int P_0, ref int P_1, ref int P_2, ref SpawnableItem P_3)
	{
		DNdContractFailedEventArgs(P_3.Name, P_3.Index);
		P_1 = 2;
	}

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "PushSpawnableItem")]
	private static extern void DNdContractFailedEventArgs([MarshalAs(UnmanagedType.LPStr)] string name, int index);

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetupSpawnerPreviewPointer(IntPtr pointer);

	[DllImport("GUI.dll")]
	public static extern int GetPlayerChamsMode();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetChinaHatOutline();

	[DllImport("GUI.dll")]
	public static extern bool IsCustomWorldFogEnabled();

	[DllImport("GUI.dll")]
	public static extern int GetRifleChamsMode();

	[DllImport("GUI.dll")]
	public static extern bool IsSpeedUpBuff();

	[DllImport("GUI.dll")]
	public static extern bool IsEasterSnowPressed();

	public unsafe static IntPtr GetSelectedPlayerPointer(bool lobby)
	{
		int num = 8;
		int num2 = 8;
		num2 = 8;
		IntPtr result = default;
		int num3 = default;
		while (num2 != 0)
		{
			result = ((delegate*<ref int, ref int, ref int, bool, IntPtr>)InternalMessageWrapperGetEvents[num])(ref num, ref num2, ref num3, lobby);
		}
		num2 = 8;
		return result;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsRiflePatcherEnabled();

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SendGameData(ref GameData data);

	[DllImport("GUI.dll")]
	public static extern bool IsNoStaminaDrainBuff();

	[DllImport("GUI.dll")]
	public static extern int GetFlyKeybind();

	private static void opInequalityt(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.lobbyname);
		int num = ((!(P_4.position != IntPtr.Zero)) ? 1 : 0) * 1 + 23;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern void SetupSpawnItemPointer(IntPtr pointer);

	[DllImport("GUI.dll")]
	public static extern bool IsStrengthBuff();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetRifleChamsColor();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetJumpCirclesColor();

	private static void getStackTraceLoaderOptimizationAttribute(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		PlayerListEntry[] array = new PlayerListEntry[P_5.Count];
		P_3 = array;
		int num = 0;
		P_4 = num;
		P_0 = 6;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsLucyPressed();

	[DllImport("GUI.dll")]
	public static extern bool IsClickGUIEnabled();

	private static string LogicalSetDataDriveInfo(ref int P_0, ref int P_1, ref int P_2)
	{
		string? result = Marshal.PtrToStringAnsi(_GetNameForChange());
		P_1 = 0;
		return result;
	}

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetRedKeyColor();

	[DllImport("GUI.dll")]
	public static extern bool IsViewModelEnabled();

	[DllImport("GUI.dll")]
	public static extern void RaiseHardError();

	[DllImport("GUI.dll")]
	public static extern bool IsUnlockTrophiesEnabled();

	[DllImport("GUI.dll")]
	public static extern int GetCustomSkyboxMode();

	private static void TRequireDashes(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		int num = ((P_5.Count != 0) ? 1 : 0) * 1 + 3;
		P_0 = num;
	}

	private static void GetAbbreviatedEraNameIsNotPublic(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.playfabid != IntPtr.Zero)) ? 1 : 0) * 1 + 17;
		P_0 = num;
	}

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetupPlayerSelectPointer(IntPtr pointer);

	[DllImport("GUI.dll")]
	public static extern bool IsMayakPressed();

	[DllImport("GUI.dll")]
	public static extern bool IsChinaHatForAll();

	[DllImport("GUI.dll")]
	public static extern bool IsOtherItemsChamsEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsCustomActorModelEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsCustomFOVEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsWeatherChangerEnabled();

	private static void SystemDirectorygetResourceTypeIdString(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		getFormPrivateBinPathProbe(P_6, Array.Empty<PlayerListEntry>(), 0);
		P_1 = 0;
	}

	[DllImport("GUI.dll")]
	public static extern int GetCustomActorModelModel();

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SetPlayerList")]
	private static extern void getFormPrivateBinPathProbe([MarshalAs(UnmanagedType.I1)] bool lobby, [In] PlayerListEntry[] players, int count);

	[DllImport("GUI.dll")]
	public static extern int GetFogEndValue();

	[DllImport("GUI.dll", EntryPoint = "GetNameForChange")]
	public static extern IntPtr _GetNameForChange();

	[DllImport("GUI.dll")]
	public static extern bool IsMyBuffsEnabled();

	[DllImport("GUI.dll")]
	public static extern float GetTimerValue();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetFogColorValue();

	private static void IComparableAccessEntries(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		P_1 = 2;
	}

	[DllImport("GUI.dll")]
	public static extern void SetClickGUIEnabled(bool value);

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetPlayerAvatarBytes([MarshalAs(UnmanagedType.I1)] bool lobby, IntPtr player, byte[] data, int size);

	private static void ConcurrentBagTryPeekStealsIssuer(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		P_1 = 0;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsKidsWinPressed();

	[DllImport("GUI.dll")]
	public static extern int GetKeyChamsMode();

	[DllImport("GUI.dll")]
	public static extern bool IsPlayerESPShowNameEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsRifleNoCooldownEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsRocketPressed();

	public unsafe static void PushSpawnableItem(SpawnableItem item)
	{
		int num = 0;
		int num2 = 0;
		num2 = 0;
		int num3 = default;
		while (num2 != 2)
		{
			((delegate*<ref int, ref int, ref int, ref SpawnableItem, void>)InternalMessageWrapperGetEvents[num])(ref num, ref num2, ref num3, ref item);
		}
		num2 = 0;
	}

	[DllImport("GUI.dll")]
	public static extern float GetSkyboxExposure();

	private static IntPtr CLAIMSECURITYATTRIBUTEOCTETSTRINGVALUECallerMemberNameAttribute(ref int P_0, ref int P_1, ref int P_2, bool P_3)
	{
		IntPtr selectedPlayer = GetSelectedPlayer(P_3);
		P_1 = 0;
		return selectedPlayer;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsPlayerChamsEnabled();

	private static void TransformNamesExceptionMessageKind(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		int num = ((P_5 == null) ? 1 : 0) * 1 + 2;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern int GetFOVValue();

	[DllImport("GUI.dll")]
	public static extern bool IsRifleChamsEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetOtherItemsChamsColor();

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int GetSpawnerBind(int index);

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetSpawnerPreview(int index, IntPtr nativeTexture);

	[DllImport("GUI.dll")]
	public static extern float GetViewModelOffsetY();

	[DllImport("GUI.dll")]
	public static extern bool IsNeighborWinPressed();

	private static void DynamicSecurityMethodAttributeCondBranch(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.position != IntPtr.Zero)) ? 1 : 0) * 1 + 23;
		P_0 = num;
	}

	private static void ParseFailureKindGetArgName(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		int num = ((P_4 < P_5.Count) ? 1 : 0) * -2 + 7;
		P_0 = num;
	}

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void ResetSpawnerPreviews();

	[DllImport("GUI.dll")]
	public static extern bool IsUnlockerEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsPlayerESPEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetBulletTracerColor();

	[DllImport("GUI.dll")]
	public static extern int GetTimerKeybind();

	private static void LevelTokenBasedSet(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		int num = ((!(P_4.gamemode != IntPtr.Zero)) ? 1 : 0) * 1 + 13;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsBlendCameraBackgroundEnabled();

	private static void IsPermissionElementObjectNull(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.nickname);
		int num = ((!(P_4.playfabid != IntPtr.Zero)) ? 1 : 0) * 1 + 17;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern int GetClickGUIKeybind();

	private static void getIsSecurityTransparentGetNextAssembly(ref int P_0, ref int P_1, ref int P_2, ref PlayerListEntry[] P_3, ref int P_4, IReadOnlyList<PlayerListEntry> P_5, bool P_6)
	{
		getFormPrivateBinPathProbe(P_6, P_3, P_3.Length);
		P_1 = 0;
	}

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetPlayerAvatar([MarshalAs(UnmanagedType.I1)] bool lobby, IntPtr player, IntPtr nativeTexture);

	[DllImport("GUI.dll")]
	public static extern int GetCustomWorldFogMode();

	[DllImport("GUI.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr GetSelectedPlayer([MarshalAs(UnmanagedType.I1)] bool lobby);

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerESPKidBoxColor();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerChamsKidsColor();

	[DllImport("GUI.dll")]
	public static extern float GetFogDensityValue();

	[DllImport("GUI.dll")]
	public static extern bool IsTimerEnabled();

	[DllImport("GUI.dll")]
	public static extern void SetTimerEnabled(bool value);

	private static void TypeLibImporterFlagsToOADate(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		Marshal.FreeHGlobal(P_4.lobbypass);
		int num = ((!(P_4.lobbyname != IntPtr.Zero)) ? 1 : 0) * 1 + 21;
		P_0 = num;
	}

	[DllImport("GUI.dll")]
	public static extern bool IsChinaHatEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsPlayerESPShowInventoryEnabled();

	[DllImport("GUI.dll")]
	public static extern int GetFogStartValue();

	[DllImport("GUI.dll")]
	public static extern void SetFlyEnabled(bool value);

	[DllImport("GUI.dll")]
	public static extern bool IsQuestionPressed();

	[DllImport("GUI.dll")]
	public static extern bool IsBulletTracerEnabled();

	[DllImport("GUI.dll")]
	public static extern bool IsValid();

	private static void FUNCKINDCSharp(ref int P_0, ref int P_1, ref int P_2, Exception P_3, ref GameData P_4, ref object P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
	{
		P_4 = default;
		P_0 = 11;
	}

	[DllImport("GUI.dll")]
	public static extern float GetViewModelOffsetX();

	[DllImport("GUI.dll")]
	public static extern bool IsAntiKickEnabled();

	[DllImport("GUI.dll")]
	public static extern ColorRGBA GetPlayerESPNeighborNameColor();

	[DllImport("GUI.dll")]
	public static extern bool IsInvincibleBuff();

	[DllImport("GUI.dll")]
	public static extern bool IsNameChangePressed();

	[DllImport("GUI.dll")]
	public static extern int GetCurrentWeather();

	static CGUI()
	{
		EvidenceTypeDescriptorDependentOSData();
	}

	private unsafe static void EvidenceTypeDescriptorDependentOSData()
	{
		InternalMessageWrapperGetEvents = new IntPtr[27];
		InternalMessageWrapperGetEvents[0] = (nint)(delegate*<ref int, ref int, ref int, ref SpawnableItem, void>)(&DXNNDScArgs);
		InternalMessageWrapperGetEvents[1] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&TransformNamesExceptionMessageKind);
		InternalMessageWrapperGetEvents[2] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&TRequireDashes);
		InternalMessageWrapperGetEvents[3] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&SystemDirectorygetResourceTypeIdString);
		InternalMessageWrapperGetEvents[4] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&getStackTraceLoaderOptimizationAttribute);
		InternalMessageWrapperGetEvents[5] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&GetArgObjectMode);
		InternalMessageWrapperGetEvents[6] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&ParseFailureKindGetArgName);
		InternalMessageWrapperGetEvents[7] = (nint)(delegate*<ref int, ref int, ref int, ref PlayerListEntry[], ref int, IReadOnlyList<PlayerListEntry>, bool, void>)(&getIsSecurityTransparentGetNextAssembly);
		InternalMessageWrapperGetEvents[8] = (nint)(delegate*<ref int, ref int, ref int, bool, IntPtr>)(&CLAIMSECURITYATTRIBUTEOCTETSTRINGVALUECallerMemberNameAttribute);
		InternalMessageWrapperGetEvents[9] = (nint)(delegate*<ref int, ref int, ref int, string>)(&LogicalSetDataDriveInfo);
		InternalMessageWrapperGetEvents[10] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&FUNCKINDCSharp);
		InternalMessageWrapperGetEvents[11] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&ConsoleKeyGetResourceSet);
		InternalMessageWrapperGetEvents[12] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&LevelTokenBasedSet);
		InternalMessageWrapperGetEvents[13] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&getAlgorithmIdCallConvThiscall);
		InternalMessageWrapperGetEvents[14] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&MacCodePageWellKnownClientTypeEntry);
		InternalMessageWrapperGetEvents[15] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&IsPermissionElementObjectNull);
		InternalMessageWrapperGetEvents[16] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&GetAbbreviatedEraNameIsNotPublic);
		InternalMessageWrapperGetEvents[17] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&getDirectoryWinNative);
		InternalMessageWrapperGetEvents[18] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&RegisteredChannelGetResult);
		InternalMessageWrapperGetEvents[19] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&TypeLibImporterFlagsToOADate);
		InternalMessageWrapperGetEvents[20] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&ArgumentOutOfRangeNeedNonNegNumCancel);
		InternalMessageWrapperGetEvents[21] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&opInequalityt);
		InternalMessageWrapperGetEvents[22] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&DynamicSecurityMethodAttributeCondBranch);
		InternalMessageWrapperGetEvents[23] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&flushStreamHS);
		InternalMessageWrapperGetEvents[24] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&IComparableAccessEntries);
		InternalMessageWrapperGetEvents[25] = (nint)(delegate*<ref int, ref int, ref int, Exception, ref GameData, ref object, string, string, string, string, string, string, void>)(&ConcurrentBagTryPeekStealsIssuer);
		InternalMessageWrapperGetEvents[26] = (nint)(delegate*<ref int, ref int, ref int, CGUI, void>)(&MultiByteSetFault);
	}
}
