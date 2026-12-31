using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 下载中心业务类型枚举
    /// </summary>
    public enum DownloadBusinessType
    {
        /// <summary>
        /// 无意义，防止序列化问题，不应使用
        /// </summary>
        [Description("其他")]
        None = 0,
        /// <summary>
        /// 兴业太古汇车场报表
        /// </summary>
        [Description("兴业太古汇车场报表")]
        XYTGHParkingReport = 1,
    }
}
