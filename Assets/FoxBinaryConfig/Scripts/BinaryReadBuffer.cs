using System;
using System.Text;
using UnityEngine;

namespace Fox.BinaryConfig
{
	public class BinaryReadBuffer : MemoryBuffer
	{
		private int m_nCurReadPos = 0;  //当前读取位置
		private int m_OriBufferLen = 0; //原始Buffer大小

		public BinaryReadBuffer(int len) : base(len)
		{
			m_OriBufferLen = len;
		}

		public BinaryReadBuffer(byte[] Buffer) : base(Buffer)
		{
			m_OriBufferLen = Buffer.Length;
		}

		public override void Clear()
		{
			base.Clear();

			m_nCurReadPos = 0;
		}

		public bool HasRemaining()
		{
			return (m_nBufferPos > m_nCurReadPos);
		}

		public int GetRemaining()
		{
			return (m_nBufferPos - m_nCurReadPos);
		}

		/// <summary>
		/// 设置读取游标位置
		/// </summary>
		public void SetReadPos(int value)
		{
			m_nCurReadPos = value;
			if (m_nCurReadPos < 0)
			{
				m_nCurReadPos = 0;
			}
			if (m_nCurReadPos > m_nBufferPos)
			{
				m_nCurReadPos = m_nBufferPos;
			}
		}

		public int GetReadPos()
		{
			return m_nCurReadPos;
		}

		public void Settle()
		{
			if (m_nBufferPos > 0)
			{
				if (m_nCurReadPos < m_nBufferPos)
				{
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, m_Buffer, 0, m_nBufferPos - m_nCurReadPos);
					m_nBufferPos = m_nBufferPos - m_nCurReadPos;
					m_nCurReadPos = 0;
					if (m_nBufferPos < 0)
					{
						m_nBufferPos = 0;
					}
				}
				else
				{
					Clear();
				}

				//重置容量
				if (m_nBufferPos < m_OriBufferLen && m_nBufferMaxLen > m_OriBufferLen)
				{
					byte[] buffer = new byte[m_OriBufferLen];
					Buffer.BlockCopy(m_Buffer, 0, buffer, 0, m_OriBufferLen);
					m_Buffer = buffer;
					m_nBufferMaxLen = m_OriBufferLen;
				}
			}
		}

		public bool ReadBool()
		{
			return (ReadByte() != 0);
		}

		public sbyte ReadsByte()
		{
			sbyte num = 0;
			try
			{
				num = (sbyte)m_Buffer[m_nCurReadPos];
				m_nCurReadPos++;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return num;
		}

		public byte ReadByte()
		{
			byte num = 0;
			try
			{
				num = m_Buffer[m_nCurReadPos];
				m_nCurReadPos++;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return num;
		}

		public float ReadFloat()
		{
			float num = 0f;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[4];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 4);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToSingle(bytes, 0);
				}
				else
				{
					num = BitConverter.ToSingle(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 4;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return num;
		}

		public int ReadInt()
		{
			int num = 0;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[4];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 4);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToInt32(bytes, 0);
				}
				else
				{
					num = BitConverter.ToInt32(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 4;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return num;
		}

		public long ReadInt64()
		{
			long num = 0L;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[8];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 8);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToInt64(bytes, 0);
				}
				else
				{
					num = BitConverter.ToInt64(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 8;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return num;
		}

		public short ReadShort()
		{
			short num = 0;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[2];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 2);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToInt16(bytes, 0);
				}
				else
				{
					num = BitConverter.ToInt16(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 2;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}
			return num;
		}

		public uint ReadUInt()
		{
			uint num = 0;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[4];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 4);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToUInt32(bytes, 0);
				}
				else
				{
					num = BitConverter.ToUInt32(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 4;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}
			return num;
		}

		public ushort ReadUShort()
		{
			ushort num = 0;
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					byte[] bytes = new byte[2];
					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, 2);
					bytes = TypeConvert.ReverseBytes(bytes);

					num = BitConverter.ToUInt16(bytes, 0);
				}
				else
				{
					num = BitConverter.ToUInt16(m_Buffer, m_nCurReadPos);
				}
				m_nCurReadPos += 2;
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}
			return num;
		}

		public string ReadString()
		{
			int count = 0;
			string str = null;
			try
			{
				count = ReadUShort();
				if (count >= 0)
				{
					if (BitConverter.IsLittleEndian)
					{
						byte[] bytes = new byte[count];
						Buffer.BlockCopy(m_Buffer, m_nCurReadPos, bytes, 0, count);
						bytes = TypeConvert.ReverseBytes(bytes);
						str = Encoding.UTF8.GetString(bytes, 0, count);
					}
					else
					{
						str = Encoding.UTF8.GetString(m_Buffer, m_nCurReadPos, count);
					}
					m_nCurReadPos += count;
				}
			}
			catch (ArgumentException exception)
			{
				Debug.LogException(exception);
			}

			return str;
		}

		public byte[] ReadBytes(int length)
		{
			byte[] dst = null;

			if (GetRemaining() >= length)
			{
				dst = new byte[length];

				Buffer.BlockCopy(m_Buffer, m_nCurReadPos, dst, 0, length);
				m_nCurReadPos += length;
			}

			return dst;
		}

		public byte[] ReadBytes()
		{
			byte[] dst = null;

			if (GetRemaining() >= 4)
			{
				int length = ReadInt();
				if ((length > 0) && (GetRemaining() >= length))
				{
					dst = new byte[length];

					Buffer.BlockCopy(m_Buffer, m_nCurReadPos, dst, 0, length);
					m_nCurReadPos += length;
				}
			}

			return dst;
		}
	}
}