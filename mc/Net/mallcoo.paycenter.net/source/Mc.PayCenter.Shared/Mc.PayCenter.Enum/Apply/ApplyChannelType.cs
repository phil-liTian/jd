using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 进件渠道类型
    /// </summary>
    public enum ApplyChannelType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 微信电商收付通
        /// </summary>
        [Description("微信电商收付通")]
        WxPayNew = 1,
        /// <summary>
        /// 聚合进件
        /// </summary>
        [Description("聚合进件")]
        JdAggregate = 2,
        /// <summary>
        /// 聚合白条支付
        /// </summary>
        [Description("聚合白条支付")]
        JdaWhiteBill = 3,
        /// <summary>
        /// 合利宝码付
        /// </summary>
        [Description("合利宝码付")]
        JdaHeLiQrPay = 4,
        /// <summary>
        /// 合利宝Pos支付
        /// </summary>
        [Description("合利宝Pos支付")]
        JdaHeLiPosPay = 5,

        /// <summary>
        /// 微信商圈收付通
        /// </summary>
        [Description("微信商圈收付通")]
        WxBusinessCirclePay = 6,

        /// <summary>
        /// 通联支付（分账相关）
        /// “AllIn”关键字是延用之前已经对接过的“通联支付”直连支付方式。
        /// </summary>
        [Description("通联支付")]
        AllInSharing = 7,
    }
}
