using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_toyeffectinteractive : FoxConfigBase
    {
        public partial class Item
        {
            public string id = null; //唯一ID
            public string name = null; //名字
            public int type = 0; //类型
            public string winneraction = null; //获胜者动作
            public string loseraction = null; //失败者动作


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadString();
                name = buffer.ReadString();
                type = buffer.ReadInt();
                winneraction = buffer.ReadString();
                loseraction = buffer.ReadString();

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
                m_dic.Add(newOne.id, newOne);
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