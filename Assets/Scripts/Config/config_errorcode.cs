using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_errorcode : FoxConfigBase
    {
        public partial class Item
        {
            public int code = 0; //唯一ID
            public string des = null; //描述
            public int type = 0; //提示类型


            public Item(BinaryReadBuffer buffer)
            {
                code = buffer.ReadInt();
                des = buffer.ReadString();
                type = buffer.ReadInt();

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
                m_dic.Add(newOne.code, newOne);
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