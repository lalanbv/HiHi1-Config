using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_weddinganniversarymodel : FoxConfigBase
    {
        public partial class Item
        {
            public byte level = 0; //当前等级
            public string name = null; //名字
            public string modelname = null; //icon名字
            public long score = 0; //分数
            public long nextscore = 0; //下一级分数


            public Item(BinaryReadBuffer buffer)
            {
                level = buffer.ReadByte();
                name = buffer.ReadString();
                modelname = buffer.ReadString();
                score = buffer.ReadInt64();
                nextscore = buffer.ReadInt64();

            }
        }

        private Dictionary<byte, Item> m_dic = new Dictionary<byte, Item>();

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
                m_dic.Add(newOne.level, newOne);
            }

            return true;
        }

        public Item Get(byte key)
        {
            if (m_dic.TryGetValue(key, out var one))
            {
                return one;
            }
            return null;
        }
    }
}