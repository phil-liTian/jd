using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 支付单响应数据
    /// </summary>
    public class PayOrderResponse
    {
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayOrderState { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayOrderAmount { get; set; }
        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 可退余额
        /// </summary>
        public decimal RefundableAmonut { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 订单描述
        /// </summary>
        public string OrderDes { get; set; }
        /// <summary>
        /// 交易发起人
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付完成时跳转页面
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 支付完成时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 扩展字段，比如停车的时长等信息序列化后的字符串
        /// </summary>
        public string ExtendStr { get; set; }
        /// <summary>
        /// 折扣信息 
        /// </summary>
        public Dictionary<string, decimal> DiscountList { get; set; }

    }
    /// <summary>
    /// 支付单状态响应参数
    /// </summary>
    public class PayOrderStatus
    {
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayOrderState { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayOrderAmount { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付完成时间
        /// </summary>
        public DateTime PaymentTime { get; set; }

        /// <summary>
        /// 支付人ID
        /// </summary>
        public string Buyer { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 下单错误结果信息
        /// </summary>
        public string PlaceOrderErrorMsg { get; set; }
        /// <summary>
        /// 组件错误结果信息
        /// </summary>
        public string ComponentErrorMsg { get; set; }

        /// <summary>
        /// 下单状态
        /// </summary>
        public PlaceOrderStatus PlaceOrderStatus { get; set; }

        /// <summary>
        /// 组件支付状态
        /// </summary>
        public ComponentPayStatus ComponentPayStatus { get; set; }
    }
}
