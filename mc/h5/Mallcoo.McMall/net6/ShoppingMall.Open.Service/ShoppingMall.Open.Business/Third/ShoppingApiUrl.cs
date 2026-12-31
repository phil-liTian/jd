using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Third
{
    /// <summary>
    /// 电商接口地址
    /// </summary>
    public class ShoppingApiUrl
    {

        /// <summary>
        /// 抖音小程序商品审核通知接口
        /// </summary>
        internal const string TiktokApplet_ProductNotify = "TiktokApplet/ProductNotify";

        /// <summary>
        /// 抖音小程序预下单节点
        /// </summary>
        internal const string TiktokApplet_PreCreateOrder = "TiktokApplet/PreCreateOrder";

        /// <summary>
        /// 抖音小程序退款扩展点
        /// </summary>
        internal const string TiktokApplet_RefundCallback = "TiktokApplet/RefundCallback";


        /// <summary>
        /// 抖音小程序支付通知
        /// </summary>
        internal const string TiktokApplet_PayNotify = "TiktokApplet/PayNotify";

        /// <summary>
        /// 抖音小程序退款通知
        /// </summary>
        internal const string TiktokApplet_RefundNotify = "TiktokApplet/RefundNotify";

        /// <summary>
        /// 核销通知
        /// </summary>
        internal const string TiktokApplet_VerifyNotify = "TiktokApplet/VerifyNotify";

        /// <summary>
        /// 撤销核销通知
        /// </summary>
        internal const string TiktokApplet_VerifyCancelNotify = "TiktokApplet/VerifyCancelNotify";
    }
}
