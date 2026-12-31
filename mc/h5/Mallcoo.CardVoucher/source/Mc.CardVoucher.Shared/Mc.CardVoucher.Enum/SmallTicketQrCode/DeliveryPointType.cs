using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 投放点类型
    /// </summary>
    [Description("投放点类型")]
    public enum DeliveryPointType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 1,

        /// <summary>
        /// 商场
        /// </summary>
        [Description("项目")]
        Mall = 2,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 3,
    }
}
