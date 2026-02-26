using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_gamemodeinfo : FoxConfigBase
    {
        public partial class Item
        {
            public byte gamemodetype = 0; //模式Type
            public string scenenames = null; //场景


            public Item(BinaryReadBuffer buffer)
            {
                gamemodetype = buffer.ReadByte();
                scenenames = buffer.ReadString();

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
                m_dic.Add(newOne.gamemodetype, newOne);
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