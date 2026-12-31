using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 券订单明细状态
    /// </summary>
    public enum CODetailStatus
    {
        /// <summary>
        /// 待发放
        /// </summary>
        [Description("待发放")]
        None=0,

        /// <summary>
        /// 发券成功
        /// </summary>
        [Description("待核销")]
        Sent = 1,

        /// <summary>
        /// 发券失败
        /// </summary>
        [Description("发券失败")]
        SendFail = 2,

        /// <summary>
        /// 已退款
        /// </summary>
        [Description("已退款")]
        Returned = 3,

        /// <summary>
        /// 已冻结
        /// </summary>
        [Description("已冻结")]
        Freezed =4,

        /// <summary>
        /// 已核销
        /// </summary>
        [Description("已核销")]
        Used =5,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 6
    }
}
