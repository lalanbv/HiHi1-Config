using System;
using System.Collections.Generic;
using System.Text;

namespace Fox.BinaryConfig
{
	/// <summary>
	/// 基本类型转换
	/// </summary>
	public class TypeConvert
	{
		public static byte[] ShortToBytes(short data)
		{
			byte[] bytesRet = new byte[2];
			bytesRet[0] = (byte)((data >> 8) & 0xFF);
			bytesRet[1] = (byte)(data & 0xFF);
			return bytesRet;
		}

		public static short BytesToShort(byte[] b)
		{
			short sRet = 0;
			sRet += (short)((b[0] & 0xFF) << 8);
			sRet += (short)(b[1] & 0xFF);
			return sRet;
		}

		public static byte[] IntToBytes(int data)
		{
			byte[] b = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				b[i] = (byte)(data >> (24 - i * 8));
			}
			return b;
		}

		public static int BytesToInt(byte[] b)
		{
			int value = 0;
			for (int i = 0; i < b.Length; i++)
			{
				int shift = (b.Length - 1 - i) * 8;
				value += (b[i] & 0xFF) << shift;
			}
			return value;
		}

		public static byte[] StringToBytes(string data)
		{
			if (data != null && data.Length > 0)
			{
				byte[] m = null;
				m = Encoding.UTF8.GetBytes(data);
				if (m != null && m.Length > 0)
				{
					byte[] n = new byte[m.Length + 2];
					Array.Copy(m, 0, n, 2, m.Length);
					byte[] k = ShortToBytes((short)m.Length);
					Array.Copy(k, 0, n, 0, 2);
					return n;
				}
			}
			return ShortToBytes((short)0);
		}

		/// <summary>
		/// 支持汉语、韩语、日文等
		/// </summary>
		public static List<byte[]> String2Bytes(string strVal)
		{
			if (string.IsNullOrEmpty(strVal)) return null;

			List<byte[]> list = new List<byte[]>();

			byte[] b = Encoding.UTF8.GetBytes(strVal);
			int length = b.Length;

			int index = 0;
			while (index < length)
			{
				int split = 0;

				byte val0 = b[index];
				if (val0 > 0x7F)
				{
					if (val0 >= 0xC0 && val0 <= 0xDF)
					{
						split = 2;
					}
					else if (val0 >= 0xE0 && val0 <= 0xEF)
					{
						split = 3;
					}
					else if (val0 >= 0xF0 && val0 <= 0xF7)
					{
						split = 4;
					}
					else if (val0 >= 0xF8 && val0 <= 0xFB)
					{
						split = 5;
					}
					else if (val0 >= 0xFC)
					{
						split = 6;
					}
					else
					{
						split = 1;
					}
				}
				else
				{
					split = 1;
				}

				byte[] dest = new byte[split];
				Array.Copy(b, index, dest, 0, dest.Length);
				list.Add(dest);

				index = index + split;
			}

			return list;
		}

		/// <summary>
		/// 反转数组
		/// </summary>
		public static byte[] ReverseBytes(byte[] inArray)
		{
			byte temp = 0;
			int highCtr = inArray.Length - 1;
			for (int ctr = 0; ctr < inArray.Length / 2; ctr++)
			{
				temp = inArray[ctr];
				inArray[ctr] = inArray[highCtr];
				inArray[highCtr] = temp;
				highCtr -= 1;
			}
			return inArray;
		}

		/// <summary>
		/// 将字节转成二进制
		/// <returns>数组（高位~低位）</returns>
		/// </summary>
		public static byte[] Byte2Binary(byte b)
		{
			byte[] val = new byte[8];
			for (int i = 7; i >= 0; i--)
			{
				val[7 - i] = (byte)((b >> i) & 0x01);
			}

			return val;
		}

		/// <summary>
		/// 将字节数组转为byte
		/// </summary>
		/// <param name="arr">数组（高位~低位）</param>
		/// <returns></returns>
		public static byte Binary2Byte(byte[] arr)
		{
			byte b = 0;
			for (int i = 0; i < arr.Length; ++i)
			{
				b |= (byte)(arr[i] << (7 - i));
			}

			return b;
		}
	}
}