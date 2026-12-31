using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 注册开卡配置，目前仅使用IsWXCreatUser字段
    /// </summary>
    public class MallCardSetting_CE
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static string GetKey(long mallId)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.MallCardSetting, mallId);
        }
    }
}
