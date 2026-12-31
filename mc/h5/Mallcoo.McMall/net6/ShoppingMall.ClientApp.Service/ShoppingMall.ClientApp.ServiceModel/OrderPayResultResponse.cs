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
    public class OrderPayResultResponse
    {

    }

    /// <summary>
    /// 支付结果信息
    /// </summary>
    public class OrderPayResultSModel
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

        /// <summary>
        /// 参团类型（1|团长 2|参团）
        /// </summary>
        public JoinType JoinType { get; set; }

        /// <summary>
        /// 订单类型 
        /// </summary>
        public OrderType OrderType { get; set; }

        /// <summary>
        ///拼团订单信息
        /// </summary>
        public GroupOrderSModel GroupOrderDetail { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public OrderPayResultProductSModel GProductDetail { get; set; }

    }

    /// <summary>
    /// 支付结果页商品信息
    /// </summary>
    public class OrderPayResultProductSModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品划线价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 商品单销售价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品单销售积分
        /// </summary>
        public decimal Point { get; set; }

        /// <summary>
        /// 邀请划线价
        /// </summary>
        public decimal InviteMarketPrice { get; set; }

        /// <summary>
        /// 邀请价格
        /// </summary>
        public decimal InvitePrice { get; set; }

        /// <summary>
        /// 邀请积分
        /// </summary>
        public decimal InvitePoint { get; set; }

        /// <summary>
        /// 邀请需要的商户ID
        /// </summary>
        public decimal InviteShopID { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }
    }
}
