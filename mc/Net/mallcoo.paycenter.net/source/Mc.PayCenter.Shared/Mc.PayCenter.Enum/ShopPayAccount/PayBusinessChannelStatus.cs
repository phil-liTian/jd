using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    /// <summary>
    /// 支付业务渠道状态
    /// </summary>
    public enum PayBusinessChannelStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 待激活
        /// </summary>
        [Description("待激活")]
        WaitActive = 1,
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 2,
        /// <summary>
        /// 业务停止
        /// </summary>
        [Description("业务停止")]
        BusinessStop = 3
    }
}
