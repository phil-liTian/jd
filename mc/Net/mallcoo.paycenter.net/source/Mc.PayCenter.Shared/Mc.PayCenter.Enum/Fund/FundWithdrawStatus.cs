using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 二级商户提现状态
    /// </summary>
    [Description("导出状态")]
    public enum FundWithdrawStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 受理成功
        /// </summary>
        [Description("受理成功")]
        CREATE_SUCCESS,

        /// <summary>
        /// 提现成功
        /// </summary>
        [Description("提现成功")]
        SUCCESS,

        /// <summary>
        /// 提现失败
        /// </summary>
        [Description("提现失败")]
        FAIL,

        /// <summary>
        /// 提现退票
        /// </summary>
        [Description("提现退票")]
        REFUND,

        /// <summary>
        /// 关单
        /// </summary>
        [Description("关单")]
        CLOSE
    }
}
