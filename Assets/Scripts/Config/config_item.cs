using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_item : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //唯一ID
            public string name = null; //名字
            public byte type = 0; //一级类型
            public int part = 0; //二级类型
            public byte sex = 0; //性别
            public string icon = null; //icon名字
            public string tag = null; //标签
            public byte quality = 0; //品质
            public string gene = null; //基因-额外附加解析内容
            public bool vprivate = false; //私有共有区分
            public bool isdontgiveaway = false; //是否不可赠送
            public bool isbreakdown = false; //是否可分解
            public long breakdownvalue = 0; //分解值
            public string collisionlist = null; //新衣服碰撞
            public string animations = null; //新衣服附加的动作
            public string part3 = null; //三级类型(节点位置)
            public string searchtext = null; //搜索


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                type = buffer.ReadByte();
                part = buffer.ReadInt();
                sex = buffer.ReadByte();
                icon = buffer.ReadString();
                tag = buffer.ReadString();
                quality = buffer.ReadByte();
                gene = buffer.ReadString();
                vprivate = buffer.ReadBool();
                isdontgiveaway = buffer.ReadBool();
                isbreakdown = buffer.ReadBool();
                breakdownvalue = buffer.ReadInt64();
                collisionlist = buffer.ReadString();
                animations = buffer.ReadString();
                part3 = buffer.ReadString();
                searchtext = buffer.ReadString();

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