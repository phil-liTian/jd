using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 封装状态
    /// </summary>
    public enum SubsidiesStatus
    {
        /// <summary>
        /// 尚未开始补差
        /// </summary>
        [Description("尚未开始补差")]
        None = 0,

        /// <summary>
        /// 补差成功 
        /// </summary>
        [Description("补差成功")]
        SUCCESS = 1,

        /// <summary>
        /// 补差失败
        /// </summary>
        [Description("补差失败")]
        FAIL = 2,

        /// <summary>
        /// 已全额回退 
        /// </summary>
        [Description("已全额回退")]
        REFUND = 3,
    }
}
