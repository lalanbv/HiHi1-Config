using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_propsexternal : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //道具ID
            public string name = null; //道具名
            public string effectids = null; //效果ID


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                effectids = buffer.ReadString();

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