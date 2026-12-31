using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum PayBusinessStatus
    {
        /// <summary>
        /// 待激活
        /// </summary>
        [Description("待激活")]
        WaitActive = 0,
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 业务停止
        /// </summary>
        [Description("业务停止")]
        Stoped = 2
    }
}
