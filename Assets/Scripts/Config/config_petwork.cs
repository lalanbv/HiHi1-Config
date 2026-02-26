using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_petwork : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //唯一ID
            public string name = null; //工作名称
            public byte worktype = 0; //工作类型
            public string needtype = null; //条件类型及数值
            public int needtime = 0; //消耗时间
            public string getall = null; //获得类型及数值


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                name = buffer.ReadString();
                worktype = buffer.ReadByte();
                needtype = buffer.ReadString();
                needtime = buffer.ReadInt();
                getall = buffer.ReadString();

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