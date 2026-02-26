using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_othereffect : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //ID
            public int presenteffectid = 0; //特效ID
            public float alltime = 0.0f; //效果总时长
            public string video = null; //视频
            public string effecttype = null; //效果类型
            public float additionaltime = 0.0f; //附加时间


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                presenteffectid = buffer.ReadInt();
                alltime = buffer.ReadFloat();
                video = buffer.ReadString();
                effecttype = buffer.ReadString();
                additionaltime = buffer.ReadFloat();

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