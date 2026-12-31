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
    /// 商户资金账单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MerchantFundFlowBill : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// ﻿记账时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 支付业务单号
        /// </summary>
        public string PaymentNumber { get; set; }

        /// <summary>
        /// 资金流水单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string BusinessName { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; }

        /// <summary>
        /// 收支类型
        /// </summary>
        public string InoutType { get; set; }

        /// <summary>
        /// 收支金额(元)
        /// </summary>
        public decimal InoutFee { get; set; }
        /// <summary>
        /// 账户结余(元)
        /// </summary>
        public decimal BalanceFee { get; set; }

        /// <summary>
        /// 资金变更提交申请人
        /// </summary>
        public string Applicant { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 业务凭证号
        /// </summary>
        public string VoucherNumber { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 账户类型
        /// </summary>
        public string AccountType { get; set; }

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
        /// 资金收支类型
        /// </summary>
        public FundInoutType FundInoutType { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}
