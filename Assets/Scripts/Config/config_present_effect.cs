using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    public partial class config_present_effect : FoxConfigBase
    {
        public partial class Item
        {
            public int id = 0; //唯一ID
            public float queue_time = 0.0f; //队列播放之间间隔
            public float all_time = 0.0f; //锁的总时长
            public long othereffectid = 0; //特殊效果ID
            public string video = null; //视频
            public float replace_video_time = 0.0f; //视频
            public string effect_role_single = null; //个人特效-单人
            public string effect_role_couple = null; //个人特效-双人
            public string effect_scenezero = null; //场景特效
            public int effect_scene = 0; //场景特效
            public string effect_camera = null; //镜头特效
            public string effect_ui = null; //UI特效
            public bool is_need_effect_spotlight = false; //舞台聚光灯
            public string blackman_time = null; //小黑人
            public bool ismountenter = false; //是否有坐骑入场
            public string ani_name = null; //动作
            public float ani_time = 0.0f; //动作时长
            public int special_ani_type = 0; //特殊功能动作
            public string role_scale = null; //大小缩放
            public float camera_rect = 0.0f; //是否存在大镜头
            public string photobooth = null; //是否存在大头贴
            public float lookat_time = 0.0f; //是否主镜头lookat
            public bool islookatfocus = false; //是否主镜头lookat聚焦框
            public string attach_cloth = null; //挂载装备-红队
            public float attach_cloth_time = 0.0f; //挂载装备时间
            public bool attach_cloth_self = false; //是否只挂载自己
            public bool attach_cloth_give_other = false; //是否给予对方
            public float attach_cloth_give_other_time = 0.0f; //多少秒后给予对方
            public bool anicloth = false; //装备动作
            public bool top_player = false; //大佬入场
            public string timeline_single = null; //动作卡-单人
            public string timeline_couple = null; //动作卡-双人
            public string scenes_timeline = null; //场景动作卡
            public string sex_timeline = null; //性别动作卡
            public string enter_anim = null; //入场动作
            public string enter_camera = null; //入场相机聚焦点
            public string custom_present = null; //定制的效果


            public Item(BinaryReadBuffer buffer)
            {
                id = buffer.ReadInt();
                queue_time = buffer.ReadFloat();
                all_time = buffer.ReadFloat();
                othereffectid = buffer.ReadInt64();
                video = buffer.ReadString();
                replace_video_time = buffer.ReadFloat();
                effect_role_single = buffer.ReadString();
                effect_role_couple = buffer.ReadString();
                effect_scenezero = buffer.ReadString();
                effect_scene = buffer.ReadInt();
                effect_camera = buffer.ReadString();
                effect_ui = buffer.ReadString();
                is_need_effect_spotlight = buffer.ReadBool();
                blackman_time = buffer.ReadString();
                ismountenter = buffer.ReadBool();
                ani_name = buffer.ReadString();
                ani_time = buffer.ReadFloat();
                special_ani_type = buffer.ReadInt();
                role_scale = buffer.ReadString();
                camera_rect = buffer.ReadFloat();
                photobooth = buffer.ReadString();
                lookat_time = buffer.ReadFloat();
                islookatfocus = buffer.ReadBool();
                attach_cloth = buffer.ReadString();
                attach_cloth_time = buffer.ReadFloat();
                attach_cloth_self = buffer.ReadBool();
                attach_cloth_give_other = buffer.ReadBool();
                attach_cloth_give_other_time = buffer.ReadFloat();
                anicloth = buffer.ReadBool();
                top_player = buffer.ReadBool();
                timeline_single = buffer.ReadString();
                timeline_couple = buffer.ReadString();
                scenes_timeline = buffer.ReadString();
                sex_timeline = buffer.ReadString();
                enter_anim = buffer.ReadString();
                enter_camera = buffer.ReadString();
                custom_present = buffer.ReadString();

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