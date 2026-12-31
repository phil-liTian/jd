using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 补差回退状态
    /// </summary>
    public enum SubsidyReturnStatus
    {
        /// <summary>
        /// 尚未开始补差退回
        /// </summary>
        [Description("准备开始补差退回")]
        None = 1,

        /// <summary>
        /// 补差退回成功
        /// </summary>
        [Description("补差退回成功")]
        Success = 2,

        /// <summary>
        /// 补差退回失败
        /// </summary>
        [Description("补差退回失败")]
        Fail = 3,

        /// <summary>
        /// 补差回退中
        /// </summary>
        [Description("补差回退中")]
        Processing = 4,

        /// <summary>
        /// 补差失败，重试中
        /// </summary>
        [Description("补差失败，重试中")]
        Retry = 5,
    }
}
