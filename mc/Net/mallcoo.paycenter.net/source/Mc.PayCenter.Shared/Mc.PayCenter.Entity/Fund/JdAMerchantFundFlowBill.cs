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
    /// 聚合商户资金账单
    /// </summary>
    public class JdAMerchantFundFlowBill : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// ﻿订单完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CompleteTime { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public string PayType { get; set; }

        /// <summary>
        /// 资金流水单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNum { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderNum { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 订单金额(元)
        /// </summary>
        public string OrderAmount { get; set; }

        /// <summary>
        /// 平台补贴金额
        /// </summary>
        public string PlatformSubsidyAmount { get; set; }

        /// <summary>
        /// 商户优惠金额
        /// </summary>
        public string MerchantDiscountAmount { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public string RefundAmount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// 交易手续费
        /// </summary>
        public string TradeFee { get; set; }

        /// <summary>
        /// 可结算金额
        /// </summary>
        public string SettleableAmount { get; set; }
        /// <summary>
        /// 收银员
        /// </summary>
        public string Cashier { get; set; }

        /// <summary>
        /// 台牌
        /// </summary>
        public string Taipai { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 付款备注
        /// </summary>
        public string PaymentRemarks { get; set; }

        /// <summary>
        /// 收款备注
        /// </summary>
        public string CollectionRemarks { get; set; }

        /// <summary>
        /// 分账类型
        /// </summary>
        public string ShareType { get; set; }

        /// <summary>
        /// 分账总金额
        /// </summary>
        public string ShareTotalAmount { get; set; }
        /// <summary>
        /// 分账参与方和金额
        /// </summary>
        public string ShareDetail { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public string ShareStatus { get; set; }

        /// <summary>
        /// 结算手续费收取方
        /// </summary>
        public string SettlementFeeCollector { get; set; }

        /// <summary>
        /// 分账退款参与方和金额
        /// </summary>
        public string ShareRefundDetail { get; set; }

        /// <summary>
        /// 代金券类型
        /// </summary>
        public string CouponType { get; set; }
        /// <summary>
        /// 代金券金额
        /// </summary>
        public string CouponAmount { get; set; }
        /// <summary>
        /// 优惠详情
        /// </summary>
        public string DiscountDetail { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        public string RequestNum { get; set; }
        /// <summary>
        /// 白条分期数
        /// </summary>
        public string WhiteBillStages { get; set; }
        /// <summary>
        /// 白条息费
        /// </summary>
        public string WhiteBillFee { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

    }
}
