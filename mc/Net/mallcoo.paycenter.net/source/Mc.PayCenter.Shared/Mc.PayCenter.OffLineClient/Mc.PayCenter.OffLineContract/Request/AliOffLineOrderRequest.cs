using System;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.Request
{
    /// <summary>
    /// 口碑线下交易通知
    /// </summary>
    public class AliOffLineOrderRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 口碑用户ID
        /// </summary>
        public string BuyerUserId { get; set; }
        /// <summary>
        /// 口碑门店ID
        /// </summary>
        public string ShopId { get; set; }
        /// <summary>
        /// 口碑商圈ID
        /// </summary>
        public string AliMallId { get; set; }
        /// <summary>
        /// 口碑门店名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string CardTemplateId { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 商户提交的会员卡ID
        /// </summary>
        public string ExternalCardNo { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 用户支付金额
        /// </summary>
        public decimal BuyerPayAmount { get; set; }
        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime GmtPayment { get; set; }
        /// <summary>
        ///外部商户订单号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 退款外部请求号
        /// </summary>
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 用户退款金额
        /// </summary>
        public decimal BuyerRefundAmount { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime GmtRefund { get; set; }

        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return TradeNo;
        }
    }
}
