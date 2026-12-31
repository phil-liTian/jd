using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 配送方式
    /// </summary>
    public enum TransportFormType
    {
        /// <summary>
        /// 电子券兑换
        /// </summary>
        Coupon = -1,

        ///// <summary>
        ///// 上门取货
        ///// </summary>
        //StorePickup = 0,

        /// 1：快递， 
        /// 2：EMS， 
        /// 3：平邮， 

        /// <summary>
        /// 快递|1
        /// </summary>
        [Description("快递")]
        Express = 1,

        /// <summary>
        /// EMS|2
        /// </summary>
        [Description("EMS")]
        EMS = 2,

        /// <summary>
        /// 平邮|3
        /// </summary>
        [Description("平邮")]
        General = 3,

        /// <summary>
        /// 京东速配|4
        /// </summary>
        [Description("京东速配")]
        JDSend=4,

        /// <summary>
        /// 京东自营|5 ， 包含京东江湖商品 和京东开普勒商品
        /// </summary>
        [Description("京东自营")]
        JDProduct = 5,


        #region 餐饮专享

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
