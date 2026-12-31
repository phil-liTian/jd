using System.ComponentModel;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 统计渠道
    /// </summary>
    public enum CanalType
    {
        /// <summary>
        /// APP  Android or iOS
        /// </summary>
        [Description("APP")]
        APP = 1,

        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WX = 2,

        /// <summary>
        ///轻应用
        /// </summary>
        [Description("轻应用")]
        LAPP = 3,

        /// <summary>
        /// 新版APP
        /// </summary>
        [Description("APP")]
        NewAPP = 4
    }
}
