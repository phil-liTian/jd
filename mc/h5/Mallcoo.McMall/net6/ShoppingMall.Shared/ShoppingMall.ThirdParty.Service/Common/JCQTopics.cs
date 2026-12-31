using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Common
{
    public static class JCQTopics
    {
        /// <summary>
        /// 云交易商品信息变更
        /// </summary>
        public const string ct_sku_change = "open_message_ct_sku_change_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易商品价格变更	
        /// </summary>
        public const string ct_sku_price_change = "open_message_ct_sku_price_change_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单创建成功
        /// </summary>
        public const string ct_order_create = "open_message_ct_order_create_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单支付成功
        /// </summary>
        public const string ct_order_pay = "open_message_ct_order_pay_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单取消成功
        /// </summary>
        public const string ct_order_cancel = "open_message_ct_order_cancel_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单出库成功
        /// </summary>
        public const string ct_order_stockout= "open_message_ct_order_stockout_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单妥投
        /// </summary>
        public const string ct_order_delivered = "open_message_ct_order_delivered_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单完成
        /// </summary>
        public const string ct_order_finish = "open_message_ct_order_finish_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 售后服务单创建成功	
        /// </summary>
        public const string ct_afs_create = "open_message_ct_afs_create_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 云交易订单退款成功	
        /// </summary>
        public const string ct_order_refund = "open_message_ct_order_refund_21a9812bf280919a7711d6d5e77a08af";

        /// <summary>
        /// 售后服务单全流程	
        /// </summary>
        public const string ct_afs_step_result = "open_message_ct_afs_step_result_21a9812bf280919a7711d6d5e77a08af";
    }
}
