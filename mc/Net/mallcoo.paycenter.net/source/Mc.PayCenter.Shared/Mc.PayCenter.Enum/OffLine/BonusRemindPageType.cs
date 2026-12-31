using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 补录积分页面类型
    /// </summary>
    public enum BonusRemindPageType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 小程序首页
        /// </summary>
        [Description("小程序首页")]
        MiniIndex = 1,
        /// <summary>
        /// 个人中心
        /// </summary>
        [Description("个人中心")]
        PersonalCenter = 2,
        /// <summary>
        /// 停车缴费首页
        /// </summary>
        [Description("停车缴费首页")]
        ParkIndex = 3,
    }
}
