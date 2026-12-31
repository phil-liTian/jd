using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum.Custom
{
    /// <summary>
    /// 币种
    /// </summary>
    [Description("币种")]
    public enum PayCurrenType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 人名币|1
        /// </summary>
        [Description("人名币")]
        RMB = 1,

        /// <summary>
        /// 港币|2
        /// </summary>
        [Description("港币")]
        HKD = 2,
    }
}
