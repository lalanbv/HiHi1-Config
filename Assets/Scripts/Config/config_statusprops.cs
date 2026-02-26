using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_statusprops : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //唯一ID
            public string name = null; //名字
            public string icon = null; //icon名字
            public byte type = 0; //一级类型
            public string singleid = null; //单人效果ID
            public string doubleid = null; //双人效果ID


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                icon = buffer.ReadString();
                type = buffer.ReadByte();
                singleid = buffer.ReadString();
                doubleid = buffer.ReadString();

            }
        }

        private Dictionary<long, Item> m_dic = new Dictionary<long, Item>();

        public override bool Parse(byte[] bytes)
        {
            m_dic.Clear();
            if(!base.Parse(bytes))
            {
                return false;
            }

            BinaryReadBuffer reader = new BinaryReadBuffer(bytes);
            ushort nCount = reader.ReadUShort();
            for (int i = 0; i < nCount; i++)
            {
                var newOne = new Item(reader);
                m_dic.Add(newOne.id, newOne);
            }

            return true;
        }

        public Item Get(long key)
        {
            if (m_dic.TryGetValue(key, out var one))
            {
                return one;
            }
            return null;
        }
    }
}