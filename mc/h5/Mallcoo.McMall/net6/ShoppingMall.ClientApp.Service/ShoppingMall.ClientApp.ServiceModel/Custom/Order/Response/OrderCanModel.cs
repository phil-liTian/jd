using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// 订单可支持能力Model
    /// </summary>
    public class OrderCanModel
    {
        /// <summary>
        /// 订单可取消
        /// </summary>
        public bool CanCancel { get; set; }

        /// <summary>
        /// 订单可支付
        /// </summary>
        public bool CanPay { get; set; }

        /// <summary>
        /// 订单可再来一单
        /// </summary>
        public bool CanAgainOrder { get; set; }

        /// <summary>
        /// 订单可申请退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 订单可申请售后
        /// </summary>
        public bool CanSaleAfter { get; set; }

        /// <summary>
        /// 订单可确认收货
        /// </summary>
        public bool CanConfirmSend { get; set; }

        /// <summary>
        /// 是否可以评论
        /// </summary>
        public bool CanComment { get; set; }

        /// <summary>
        /// 是否已经评论
        /// </summary>
        public bool IsComment { get; set; }


        /// <summary>
        /// 是否可线下转账
        /// </summary>
        public bool CanRemitPay { get; set; }

    }
}
