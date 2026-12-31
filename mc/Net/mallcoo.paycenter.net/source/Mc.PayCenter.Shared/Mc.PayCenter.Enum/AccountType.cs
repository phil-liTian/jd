using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付账号类型
    /// </summary>
    public enum AccountType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None =0,
        /// <summary>
        /// 猫酷账号
        /// </summary>
        [Description("猫酷账号")]
        Mallcoo =1,
        /// <summary>
        /// 集团账号
        /// </summary>
        [Description("集团账号")]
        Project =2,
        /// <summary>
        /// 商场账号
        /// </summary>
        [Description("商场账号")]
        Mall =3,
        /// <summary>
        /// 商场应用账号
        /// </summary>
        [Description("商场应用账号")]
        MallApp =4,
        /// <summary>
        /// 应用路由账号
        /// </summary>
        [Description("应用路由账号")]
        Customer =5,
    }
}
