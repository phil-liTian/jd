using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 线下平台类型
    /// </summary>
    public enum OffLinePlatformType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        Ali = 1,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeiXin = 2,
        /// <summary>
        /// 云闪付
        /// </summary>
        [Description("云闪付")]
        YunShanFu = 3,
        /// <summary>
        /// 美团
        /// </summary>
        [Description("美团")]
        MeiTuan = 4,
    }
}
