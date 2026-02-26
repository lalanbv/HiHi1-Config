using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_toyeffect : FoxConfigBase
    {
        public partial class Item
        {
            public string id = null; //唯一ID
            public string name = null; //名字
            public float time = 0.0f; //时长
            public bool isinteractive = false; //是否可互动
            public bool isdouble = false; //是否是单双人
            public string action = null; //动作
            public long model = 0; //模型
            public string follow = null; //跟随玩家部位


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadString();
                name = buffer.ReadString();
                time = buffer.ReadFloat();
                isinteractive = buffer.ReadBool();
                isdouble = buffer.ReadBool();
                action = buffer.ReadString();
                model = buffer.ReadInt64();
                follow = buffer.ReadString();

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