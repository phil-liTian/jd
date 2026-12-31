using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 扫码状态
    /// </summary>
    [Description("扫码状态")]
    public enum ScanCodeState
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 已扫描
        /// </summary>
        [Description("已扫描")]
        Scan = 1,

        /// <summary>
        /// 未扫描
        /// </summary>
        [Description("未扫描")]
        NotScan = 2,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 3,
    }
}
