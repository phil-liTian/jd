using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class OrderTradeBModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单流水号（支付用）
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台支付交易号
        /// </summary>
        public string PaymentTradeNo { get; set; }

        /// <summary>
        /// 订单支付状态(会出现Unpay | Payed | RefundAudited | RefundSuccess)
        /// </summary>
        public OrderPayStatus OrderPayStatus { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 销售金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 支付平台返回的支付金额
        /// </summary>
        public decimal PayPrice { get; set; }

        /// <summary>
        /// 支付方式id 
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayDateTime { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
