using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_present2buff_infinite_pro_audit : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //唯一ID没意义
            public int present_id = 0; //礼物ID
            public int count = 0; //赠送数量
            public int nref = 0; //是否是计数逻辑
            public int queue_id = 0; //队列ID(同一个ID，划为一个队列)
            public int weight = 0; //权重
            public long attach_score = 0; //固定积分增加
            public string eff_battle = null; //表现效果ID(程序效果模块名)
            public string eff_couple = null; //表现效果ID(程序效果模块名)
            public int times = 0; //播放次数


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                present_id = buffer.ReadInt();
                count = buffer.ReadInt();
                nref = buffer.ReadInt();
                queue_id = buffer.ReadInt();
                weight = buffer.ReadInt();
                attach_score = buffer.ReadInt64();
                eff_battle = buffer.ReadString();
                eff_couple = buffer.ReadString();
                times = buffer.ReadInt();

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