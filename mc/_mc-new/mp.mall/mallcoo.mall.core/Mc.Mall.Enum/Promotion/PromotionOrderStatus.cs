using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum PromotionOrderStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None=0,

        /// <summary>
        /// 待支付|10
        /// </summary>
        [Description("待支付")]
        Unpay=10,

        /// <summary>
        /// 已支付|20
        /// </summary>
        [Description("已支付")]
        Payed = 20,

        /// <summary>
        /// 已过期（订单关闭）|30
        /// </summary>
        [Description("订单关闭")]
        Expired = 30,

        /// <summary>
        /// 交易成功|40
        /// </summary>
        [Description("交易成功")]
        AuditSuccess = 40,

        /// <summary>
        /// 交易失败|50
        /// </summary>
        [Description("交易失败")]
        AuditFaile = 50,

        /// <summary>
        /// 提交成功|60
        /// </summary>
        [Description("提交成功")]
        SubmitSuccess =60,

    }
}
