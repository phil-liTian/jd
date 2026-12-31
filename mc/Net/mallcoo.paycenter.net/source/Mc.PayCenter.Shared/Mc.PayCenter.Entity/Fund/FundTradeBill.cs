using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 资金交易账单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundTradeBill : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 公众号ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 特约商户号
        /// </summary>
        public string SubMchid { get; set; }

        /// <summary>
        /// 设备号
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// 微信订单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        public string OutTradNo { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 交易类型
        /// </summary>
        public string TradeType { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeState { get; set; }

        /// <summary>
        /// 付款银行
        /// </summary>
        public string BankType { get; set; }

        /// <summary>
        /// 货币种类
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 应结订单金额
        /// </summary>
        public decimal SettlementTotalFee { get; set; }

        /// <summary>
        /// 代金券金额
        /// </summary>
        public decimal CouponFee { get; set; }
        /// <summary>
        /// 微信退款单号
        /// </summary>
        public string RefundId{ get; set; }

        /// <summary>
        /// 商户退款单号
        /// </summary>
        public string OutRefundNo { get; set; }


        /// <summary>
        /// 退款金额,退款金额=申请退款金额-非充值代金券退款金额，退款金额小于等于申请退款金额
        /// </summary>
        public decimal SettlementRefundFee { get; set; }

        /// <summary>
        /// 充值券退款金额
        /// </summary>
        public decimal CouponRefundFee { get; set; }

        /// <summary>
        /// 退款类型
        /// </summary>
        public string RefundType { get; set; }

        /// <summary>
        /// 退款状态（SUCCES：退款成功，FAIL：退款失败，PROCESSING：退款处理中
        /// </summary>
        public string RefundStatus { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 商户数据包
        /// </summary>
        public string Attach { get; set; }

        /// <summary>
        /// 手续费
        /// </summary>
        public decimal Fee { get; set; }


        /// <summary>
        /// 费率
        /// </summary>
        public string Rate { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 申请退款金额
        /// </summary>
        public decimal ApplyRefundFee { get; set; }

        /// <summary>
        /// 费率备注
        /// </summary>
        public string RateNote { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}
