using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 发布状态
    /// </summary>
    public enum PublishStatus
    {
        /// <summary>
        /// 未发布
        /// </summary>
        [Description("未发布")]
        Draft = 0,
        /// <summary>
        /// 已发布
        /// </summary>
        [Description("已发布")]
        Publish = 1,
    }
}
