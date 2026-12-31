using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.YouFang
{
    /// <summary>
    /// 
    /// </summary>
    public enum ActivityModelEnum
    {
        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部")]
        AnyWhen = 0,
        /// <summary>
        /// 每周
        /// </summary>
        [Description("每周")]
        Weekly = 1,
        /// <summary>
        /// 每月
        /// </summary>
        [Description("每月")]
        Monthly = 2,
    }
}
