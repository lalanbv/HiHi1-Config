using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_equipmentsynthesis : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //被合成的道具
            public string aid = null; //合成道具A
            public string bid = null; //合成道具B
            public bool hidea = false; //是否隐藏role1
            public bool hideb = false; //是否隐藏role2
            public long attacha = 0; //是否隐藏role1
            public long attachb = 0; //是否隐藏role2


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                aid = buffer.ReadString();
                bid = buffer.ReadString();
                hidea = buffer.ReadBool();
                hideb = buffer.ReadBool();
                attacha = buffer.ReadInt64();
                attachb = buffer.ReadInt64();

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