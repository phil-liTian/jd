using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 订单查询请求参数
    /// </summary>
    public class OrderQueryRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? SearcStartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? SearchEndTime { get; set; }
        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime? PayStartTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? PayEndTime { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevelopShopId { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PosId { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public int Statues { get; set; }
        /// <summary>
        /// 最小ID
        /// </summary>
        public string MinId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayMethod { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return PosId;
        }
    }
    /// <summary>
    /// 订单查询响应
    /// </summary>
    public class OrderQueryResponse
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 订单数据
        /// </summary>
        public List<OrderInfo> Data { get; set; }
    }
    /// <summary>
    /// 订单信息
    /// </summary>
    public class OrderInfo
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatTime { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        /// 总优惠金额 
        /// </summary>
        public int TotalDiscount { get; set; }
        /// <summary>
        /// 优惠券信息
        /// </summary>
        public List<Coupon> Coupons { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevelopShopId { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PostId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public int PayableAmount { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public int Statues { get; set; }
        /// <summary>
        /// 外部订单号
        /// </summary>
        public string PosOrderId { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public int PaymentAmount { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayMethod { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 收银员
        /// </summary>
        public string CashierId { get; set; }
    }
}
