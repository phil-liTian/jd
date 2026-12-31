using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 合并补差退回状态
    /// </summary>
    public enum SubsidyReturnCombineStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 补差回退中
        /// </summary>
        [Description("补差回退中")]
        Processing = 1,

        /// <summary>
        /// 补差回退失败
        /// </summary>
        [Description("补差回退失败")]
        Fail = 2,

        /// <summary>
        /// 补差回退重试
        /// </summary>
        [Description("补差回退重试")]
        Retry = 3,

        /// <summary>
        /// 补差回退成功
        /// </summary>
        [Description("补差回退成功")]
        Success = 4


    }
}
