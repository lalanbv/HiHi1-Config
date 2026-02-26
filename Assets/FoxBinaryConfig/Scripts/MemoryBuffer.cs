using System;

namespace Fox.BinaryConfig
{
	/// <summary>
	/// 读取网络数据缓冲池
	/// </summary>
	public class MemoryBuffer
	{
		protected int m_nBufferPos = 0;   //当前数据指针位置
		public int m_nBufferMaxLen = 0;
		public byte[] m_Buffer = null;

		public MemoryBuffer(int len)
		{
			m_nBufferMaxLen = len;
			m_Buffer = new byte[len];
			Array.Clear(m_Buffer, 0, m_nBufferMaxLen);
			m_nBufferPos = 0;
		}

		public MemoryBuffer(byte[] buffer)
		{
			m_nBufferMaxLen = buffer.Length;
			m_Buffer = buffer;
			m_nBufferPos = 0;
		}

		public virtual void Clear()
		{
			Array.Clear(m_Buffer, 0, m_nBufferMaxLen);
			m_nBufferPos = 0;
		}

		/// <summary>
		/// 扩容
		/// </summary>
		/// <param name="expandSize">扩大的容量</param>
		public void ExpandCapacity(int expandSize)
		{
			int length = m_Buffer.Length + expandSize;
			byte[] buffer = new byte[length];
			Buffer.BlockCopy(m_Buffer, 0, buffer, 0, m_Buffer.Length);
			m_Buffer = buffer;
			m_nBufferMaxLen = length;
		}

		public int GetCapability()
		{
			return (m_nBufferMaxLen - m_nBufferPos);
		}

		public int GetBufferPos()
		{
			return m_nBufferPos;
		}

		public void SetBufferPos(int pos)
		{
			m_nBufferPos = pos;
		}
	}
}