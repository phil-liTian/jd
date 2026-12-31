using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 退积分状态
    /// </summary>
    public  enum ReturnStatus
    {
        /// <summary>
        /// 未处理
        /// </summary>
        [Description("--")]
        None =0,
        /// <summary>
        /// 退还中
        /// </summary>
        [Description("退还中")]
        Returning =1,
        /// <summary>
        /// 已退还
        /// </summary>
        [Description("已退还")]
        Returned = 3,
        /// <summary>
        /// 退还失败
        /// </summary>
        [Description("退还失败")]
        ReturnedFail = 6,
        /// <summary>
        /// 无需退还
        /// </summary>
        [Description("无需退还")]
        NoReturn =9,
        /// <summary>
        /// 创建退款单
        /// </summary>
        [Description("创建退款单")]
        CreateRefundOrder =11,
        /// <summary>
        /// 创建退款单
        /// </summary>
        [Description("创建退款单失败")]
        CreateRefundOrderFail = 13,
    }
}
