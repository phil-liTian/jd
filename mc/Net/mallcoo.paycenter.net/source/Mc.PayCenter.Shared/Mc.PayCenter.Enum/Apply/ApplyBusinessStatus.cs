using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 进件业务状态
    /// </summary>
    public enum ApplyBusinessStatus
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,
        /// <summary>
        /// 待激活
        /// </summary>
        [Description("待激活")]
        WaitActive = 2,
    }
}
