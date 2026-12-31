using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 线下同步状态
    /// </summary>
    public enum OffLineSyncStatus : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 待同步
        /// </summary>
        [Description("待同步")]
        WaitSync = 1,
        /// <summary>
        /// 同步成功
        /// </summary>
        [Description("同步成功")]
        Success = 2,
        /// <summary>
        /// 同步失败
        /// </summary>
        [Description("同步失败")]
        Failed = 3,
    }
}
