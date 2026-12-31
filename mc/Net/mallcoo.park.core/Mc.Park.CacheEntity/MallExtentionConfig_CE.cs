using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 商场扩展信息配置
    /// </summary>
    public class MallExtentionConfig_CE
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///名称 - Key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// 值 - Value
        /// </summary>
        public string ConfigValue { get; set; }


        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_MallExtentionConfig, key);
        }
    }
}
