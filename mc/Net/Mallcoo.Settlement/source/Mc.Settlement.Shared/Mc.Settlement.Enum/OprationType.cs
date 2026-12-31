using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Settlement.Enum
{
    public enum OprationType
    {
        /// <summary>
        /// 占用
        /// </summary>
        [Description("占用")]
        Occupy = 1,
        /// <summary>
        /// 返还
        /// </summary>
        [Description("返还")]
        Return = 2,
       
    }
}
