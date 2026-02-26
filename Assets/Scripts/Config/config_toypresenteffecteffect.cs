using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_toypresenteffecteffect : FoxConfigBase
    {
        public partial class Item
        {
            public string id = null; //唯一ID
            public string name = null; //名字
            public float time = 0.0f; //时长
            public string mainaction = null; //主动作
            public string otheraction = null; //副动作
            public long model = 0; //模型


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadString();
                name = buffer.ReadString();
                time = buffer.ReadFloat();
                mainaction = buffer.ReadString();
                otheraction = buffer.ReadString();
                model = buffer.ReadInt64();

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