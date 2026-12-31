using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 线下支付渠道枚举
    /// </summary>
    public enum OffLinePayChannel: int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 口碑
        /// </summary>
        [Description("口碑")]
        AliKouBei = 1,
        /// <summary>
        /// 微信商圈
        /// </summary>
        [Description("微信商圈")]
        WeiXinMall = 2,
        /// <summary>
        /// 天猫云Mall
        /// </summary>
        [Description("支付宝")]
        TMallCloudMall = 3,
        /// <summary>
        /// 云闪付
        /// </summary>
        [Description("云闪付")]
        YunShanFuMall = 4,

        /// <summary>
        /// 微信商圈2.0
        /// </summary>
        [Description("微信商圈2.0")]
        WeiXinMallVTwo = 5,
        /// <summary>
        /// 美团
        /// </summary>
        [Description("美团")]
        MeiTuanMall = 6,
    }
}
