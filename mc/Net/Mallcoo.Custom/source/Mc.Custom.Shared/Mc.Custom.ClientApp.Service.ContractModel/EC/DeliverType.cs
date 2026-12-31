using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    /// <summary>
    /// 发货方式
    /// </summary>
    [Flags]
    public enum DeliverType : int
    {
        /// <summary>
        /// 自提|1
        /// </summary>
        [Description("自提")]
        StorePickup = 1,

        /// <summary>
        /// 物流|2
        /// </summary>
        [Description("物流")]
        Logistics = 2,

        /// <summary>
        /// 卡券|4
        /// </summary>
        [Description("卡券")]
        Coupon = 4,
    }
}
