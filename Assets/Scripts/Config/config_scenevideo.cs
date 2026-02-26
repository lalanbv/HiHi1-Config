using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_scenevideo : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //id
            public string videoresname = null; //资源名
            public string videoname = null; //名字
            public int time = 0; //播放时长
            public byte gametype = 0; //视频所在模式
            public bool isdefaultscene = false; //默认视频


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                videoresname = buffer.ReadString();
                videoname = buffer.ReadString();
                time = buffer.ReadInt();
                gametype = buffer.ReadByte();
                isdefaultscene = buffer.ReadBool();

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