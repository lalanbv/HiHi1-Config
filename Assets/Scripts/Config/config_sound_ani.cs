using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_sound_ani : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //唯一ID
            public string key = null; //识别ID
            public int type = 0; //类型
            public string res = null; //资源名字
            public float delay = 0.0f; //延迟时间


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                key = buffer.ReadString();
                type = buffer.ReadInt();
                res = buffer.ReadString();
                delay = buffer.ReadFloat();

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