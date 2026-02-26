using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_clothanimationeffect : FoxConfigBase
    {
        public partial class Item
        {
            public string id = null; //唯一ID
            public long clothid = 0; //原装备ID
            public string name = null; //名字
            public byte weight = 0; //权重
            public string playerani = null; //人物动作
            public float anitime = 0.0f; //动作时长
            public string defaulteffect = null; //原装备附加效果
            public long defaulteffectadditem = 0; //原装备附加装备
            public bool defaulItemenable = false; //原装备是否隐藏
            public long cpadditionalequipment = 0; //CP附加装备
            public long selfadditionalequipment = 0; //自己附加装备


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadString();
                clothid = buffer.ReadInt64();
                name = buffer.ReadString();
                weight = buffer.ReadByte();
                playerani = buffer.ReadString();
                anitime = buffer.ReadFloat();
                defaulteffect = buffer.ReadString();
                defaulteffectadditem = buffer.ReadInt64();
                defaulItemenable = buffer.ReadBool();
                cpadditionalequipment = buffer.ReadInt64();
                selfadditionalequipment = buffer.ReadInt64();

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