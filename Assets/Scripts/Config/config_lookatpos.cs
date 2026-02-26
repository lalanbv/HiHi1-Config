using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_lookatpos : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //唯一ID
            public string name = null; //名字
            public byte type = 0; //类型
            public float transx = 0.0f; //坐标X
            public float transy = 0.0f; //坐标Y
            public float transz = 0.0f; //坐标Z
            public float rotax = 0.0f; //旋转X
            public float rotay = 0.0f; //旋转Y
            public float rotaz = 0.0f; //旋转Z


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                type = buffer.ReadByte();
                transx = buffer.ReadFloat();
                transy = buffer.ReadFloat();
                transz = buffer.ReadFloat();
                rotax = buffer.ReadFloat();
                rotay = buffer.ReadFloat();
                rotaz = buffer.ReadFloat();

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