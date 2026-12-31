using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 撤销核销原因的类型
    /// </summary>
    [Description("撤销核销原因的类型")]
    public enum CancelType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Orther =1,

        /// <summary>
        /// 由于服务人员失误，多核销了一张
        /// </summary>
        [Description("由于服务人员失误，多核销了一张")]
        MoreThanOne = 2,

        /// <summary>
        /// 核销错了，应该核销其他的券
        /// </summary>
        [Description("核销错了，应该核销其他的券")]
        Fault = 3

    }
}
