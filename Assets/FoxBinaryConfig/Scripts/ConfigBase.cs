using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fox.BinaryConfig
{
    // 基类,方便外部循环解析;
    public class FoxConfigBase
    {
        public virtual bool Parse(byte[] bytes)
        {
            if (bytes == null)
            {
                Debug.Log("<-class-> Parse,  bytes can not be null");
                return false;
            }
            if (bytes.Length == 0)
            {
                Debug.Log("<-class-> Parse,  bytes.Length can not be null");
                return false;
            }

            return true;
        }

        public virtual void ParseCustom()
        {
            // 上层继承的类使用 partial,方便联合代码,做自定义解析.
        }
    }
}
