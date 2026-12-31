using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.DYC
{
    public enum Status
    {   /// <summary>
        /// 在列表中显示|1
        /// </summary>
        [Description("显示")]
        Normal = 1,
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Delete = -1,
        /// <summary>
        /// 在列表中不显示|0
        /// </summary>
        [Description("不显示")]
        Freezed = 0
    }
}
