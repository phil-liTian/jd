using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.DataSync
{
    /// <summary>
    /// 同步结果
    /// </summary>
    public enum DataSyncStatus
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 1,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 2
    }
}
