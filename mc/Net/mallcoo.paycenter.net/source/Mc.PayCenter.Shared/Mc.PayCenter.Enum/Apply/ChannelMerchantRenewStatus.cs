using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 渠道商户更新状态
    /// </summary>
    public enum ChannelMerchantRenewStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("空")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        ExecuteIn = 2,

        /// <summary>
        /// 更新成功
        /// </summary>
        [Description("更新成功")]
        Success = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 4,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Expired = 5,
    }
}
