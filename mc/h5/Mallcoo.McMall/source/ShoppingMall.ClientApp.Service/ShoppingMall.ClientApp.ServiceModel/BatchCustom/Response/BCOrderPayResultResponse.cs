using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 
    /// </summary>
    public class BCOrderPayResultResponse
    {

    }

    /// <summary>
    /// 支付结果信息
    /// </summary>
    public class BCOrderPayResultSModel
    {
        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }
        /// <summary>
        /// 订单类型描述
        /// </summary>
        public string OrderTypeDesc { get; set; }

        /// <summary>
        /// 订单交易编号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 订单实际支付的总金额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单实际支付的总积分
        /// </summary>
        public decimal TotalPoint { get; set; }

        /// <summary>
        /// 支付状态（1：待支付（支付单生成），2：支付中（已请求过支付参数），3：支付成功，其它：支付失败）
        /// </summary>
        public int PayOrderState { get; set; }

    }

}
