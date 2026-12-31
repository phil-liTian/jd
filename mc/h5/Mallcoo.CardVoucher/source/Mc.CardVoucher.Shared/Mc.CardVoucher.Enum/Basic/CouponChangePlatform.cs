using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券变更平台
    /// </summary>
    [Description("券变更平台")]
    //[Obsolete("暂时不能使用", true)]
    public enum CouponChangePlatform :int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// C端|1
        /// </summary>
        [Description("C端")]
        Lapp = 1,

        /// <summary>
        /// 后台|2
        /// </summary>
        [Description("后台")]
        MP = 2,

        /// <summary>
        /// 系统|3
        /// </summary>
        [Description("系统")]
        System = 3,

        /// <summary>
        /// 其它|4
        /// </summary>
        [Description("其它")]
        Other = 4,
    }
}
