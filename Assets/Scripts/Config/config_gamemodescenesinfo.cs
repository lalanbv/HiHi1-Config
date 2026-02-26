using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_gamemodescenesinfo : FoxConfigBase
    {
        public partial class Item
        {
            public string scenename = null; //场景名
            public byte scenetype = 0; //场景Type
            public string icon = null; //场景Icon


            public Item(BinaryReadBuffer buffer)
            {
                scenename = buffer.ReadString();
                scenetype = buffer.ReadByte();
                icon = buffer.ReadString();

            }
        }

        private Dictionary<string, Item> m_dic = new Dictionary<string, Item>();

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
                m_dic.Add(newOne.scenename, newOne);
            }

            return true;
        }

        public Item Get(string key)
        {
            if (m_dic.TryGetValue(key, out var one))
            {
                return one;
            }
            return null;
        }
    }
}