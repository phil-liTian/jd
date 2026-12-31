using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 订单补聚合状态，后续的查询都是依赖于这个
    /// </summary>
    public enum SubsidyCombineStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 补差中 
        // 非补差失败和补差成功的所有的状态都是补差中
        /// </summary>
        [Description("补差中")]
        Subsiding = 1,

        /// <summary>
        /// 补差失败
        /// 结算中心状态是 6,7
        /// ||
        /// 支付渠道状态是 2,3
        /// </summary>
        [Description("补差失败")]
        SubsidyFail = 2,

        /// <summary>
        /// 补差成功
        /// 支付渠道状态是 1
        /// &&
        /// 结算中心状态是 4
        /// </summary>
        [Description("补差成功")]
        SubsidySucces = 3,

        /// <summary>
        /// 通联状态：待补差
        /// </summary>
        [Description("待补差")]
        SubsidyWait = 4,
    }
}
