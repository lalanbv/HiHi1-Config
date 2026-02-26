using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_badgeitem : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //成就ID
            public long type = 0; //成就类型
            public string name = null; //成就名称
            public string desc = null; //描述（均在成就推出后生效）
            public long icon = 0; //成就ICON
            public long badgeid = 0; //徽章ID


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                type = buffer.ReadInt64();
                name = buffer.ReadString();
                desc = buffer.ReadString();
                icon = buffer.ReadInt64();
                badgeid = buffer.ReadInt64();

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