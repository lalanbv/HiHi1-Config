using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_moonrank : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //id
            public string name = null; //名字
            public long itemid = 0; //需要加载的道具ID
            public string icon = null; //道具图标
            public string singleani = null; //单人动作
            public string doubleani = null; //双人动作


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                itemid = buffer.ReadInt64();
                icon = buffer.ReadString();
                singleani = buffer.ReadString();
                doubleani = buffer.ReadString();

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