using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_mount : FoxConfigBase
    {
        public partial class Item
        {
            public long id = 0; //唯一ID
            public string name = null; //名字
            public string icon = null; //icon名字
            public long singlemountenterid = 0; //单人入场坐骑ID
            public long duetmountenterid = 0; //双人入场坐骑ID
            public string singleplayerenteraction = null; //单人入场动作
            public string duetplayerenteraction = null; //双人入场动作
            public long singlemountidleid = 0; //单人待机坐骑ID
            public long duetmountidleid = 0; //双人待机坐骑ID
            public string singleplayeridleaction = null; //单人待机动作
            public string duetplayeridleaction = null; //双人待机动作


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt64();
                name = buffer.ReadString();
                icon = buffer.ReadString();
                singlemountenterid = buffer.ReadInt64();
                duetmountenterid = buffer.ReadInt64();
                singleplayerenteraction = buffer.ReadString();
                duetplayerenteraction = buffer.ReadString();
                singlemountidleid = buffer.ReadInt64();
                duetmountidleid = buffer.ReadInt64();
                singleplayeridleaction = buffer.ReadString();
                duetplayeridleaction = buffer.ReadString();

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