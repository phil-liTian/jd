using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝交易查询接口同步返回
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliOrderQueryResult : AliResponse, IPayNotify
    {
        public AliOrderQueryResult()
        {
            ResponseName = "alipay_trade_query_response";
        }

        /// <summary>
        /// 支付宝单号
        /// </summary>
        [HttpParam("trade_no")]
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
        /// <summary>
        /// 商家单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 购买者登录ID
        /// </summary>
        [HttpParam("buyer_logon_id")]
        [JsonProperty("buyer_logon_id")]
        public string BuyerLogoId { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        [HttpParam("trade_status")]
        [JsonProperty("trade_status")]
        public string TradeStatus { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total_amount")]
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        [HttpParam("receipt_amount")]
        [JsonProperty("receipt_amount")]
        public decimal ReceiptAmount { get; set; }
        /// <summary>
        /// 买家支付金额
        /// </summary>
        [HttpParam("buyer_pay_amount")]
        [JsonProperty("buyer_pay_amount")]
        public decimal BuyerPayAmount { get; set; }
        /// <summary>
        /// 积分支付金额
        /// </summary>
        [HttpParam("point_amount")]
        [JsonProperty("point_amount")]
        public decimal PointAmount { get; set; }
        /// <summary>
        /// 可开发票金额
        /// </summary>
        [HttpParam("invoice_amount")]
        [JsonProperty("invoice_amount")]
        public decimal InvoiceAmount { get; set; }
        /// <summary>
        /// 打款给卖家的时间
        /// </summary>
        [HttpParam("send_pay_date")]
        [JsonProperty("send_pay_date")]
        public DateTime SendPayDate { get; set; }
        /// <summary>
        /// 支付宝店铺编号
        /// </summary>
        [HttpParam("alipay_store_id")]
        [JsonProperty("alipay_store_id")]
        public string AlipayStoreId { get; set; }
        /// <summary>
        /// 商户门店编号
        /// </summary>
        [HttpParam("store_id")]
        [JsonProperty("store_id")]
        public string StoreId { get; set; }
        /// <summary>
        /// 交易使用的资金渠道
        /// </summary>
        [HttpParam("fund_bill_list")]
        [JsonProperty("fund_bill_list")]
        public List<AliFundInfo> FundBillList { get; set; }
        /// <summary>
        /// 商户店铺名称
        /// </summary>
        [HttpParam("store_name")]
        [JsonProperty("store_name")]
        public string StoreName { get; set; }
        /// <summary>
        /// 买家在支付宝的用户ID
        /// </summary>
        [HttpParam("buyer_user_id")]
        [JsonProperty("buyer_user_id")]
        public string BuyerUserId { get; set; }
        /// <summary>
        /// 本次交易使用的单品券优惠信息
        /// </summary>
        [HttpParam("discount_goods_detail")]
        [JsonProperty("discount_goods_detail")]
        public string DiscountGoodsDetais { get; set; }
        /// <summary>
        /// 行业特殊信息（例如在医保卡支付业务中，向用户返回医疗信息）
        /// </summary>
        [HttpParam("industry_sepc_detail")]
        [JsonProperty("industry_sepc_detail")]
        public string IndustrSepcDetail { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                Buyer = BuyerLogoId,
                Channel = channel,
                OutTradeNo = OutTradeNo,
                TimeEnd = SendPayDate,
                TradeState = TradeStatus,
                TransactionId = TradeNo,
                BuyerUid = BuyerUserId,
            };
        }

        public int GetAccountVersion()
        {
            throw new NotImplementedException();
        }

        public string GetOutTradeNo()
        {
            throw new NotImplementedException();
        }

        public decimal GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
