using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_buff : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //BuffID
            public int type = 0; //类型BuffType
            public int param = 0; //数值
            public int round = 0; //持续回合数


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                type = buffer.ReadInt();
                param = buffer.ReadInt();
                round = buffer.ReadInt();

            }
        }

        private Dictionary<int, Item> m_dic = new Dictionary<int, Item>();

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

        public Item Get(int key)
        {
            if (m_dic.TryGetValue(key, out var one))
            {
                return one;
            }
            return null;
        }
    }
}