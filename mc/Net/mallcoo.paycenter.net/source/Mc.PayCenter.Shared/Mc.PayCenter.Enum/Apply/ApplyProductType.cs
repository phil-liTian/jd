using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.Apply
{
    /// <summary>
    /// 商户产品类型
    /// </summary>
    public enum ApplyProductType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WX = 1,
        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("微信小程序")]
        WX_XCX = 2,
        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        ALIPAY = 3,
        /// <summary>
        /// 银联
        /// </summary>
        [Description("银联")]
        UNIONPAY = 4,
        /// <summary>
        /// 白条
        /// </summary>
        [Description("白条")]
        JIOU = 5,
    }
}
