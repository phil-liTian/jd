using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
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

        // 3 为自提+物流方式

        /// <summary>
        /// 卡券|4
        /// </summary>
        [Description("卡券")]
        Coupon = 4,


        /// <summary>
        /// 虚拟商品|5
        /// </summary>
        [Description("虚拟商品")]
        Virtual = 5,


        #region 餐饮专享-仅前端区分，order表中不保存 统一保存自提订单

        /// <summary>
        /// 堂食
        /// </summary>
        [Description("堂食")]
        DineIn = 10,

        /// <summary>
        /// 及时送
        /// </summary>
        [Description("及时送")]
        JustInTime = 11,

        #endregion
    }
}
