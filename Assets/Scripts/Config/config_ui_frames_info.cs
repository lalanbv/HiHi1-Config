using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_ui_frames_info : FoxConfigBase
    {
        public partial class Item
        {
            public string name = null; //唯一ID
            public int x = 0; //行数
            public int y = 0; //列数
            public float z = 0.0f; //速度


            public Item(BinaryReadBuffer buffer)
            {
                name = buffer.ReadString();
                x = buffer.ReadInt();
                y = buffer.ReadInt();
                z = buffer.ReadFloat();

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
                m_dic.Add(newOne.name, newOne);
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