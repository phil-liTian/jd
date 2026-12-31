using Mc.PayCenter.Enum;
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
    /// 分账基础订单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitBaseOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 支付中心分账单号主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 支付中心合单订单号
        /// </summary>
        public string CombineOrderId { get; set; }
        /// <summary>
        /// 支付中心订单
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public SharingActionType ShareActionType { get; set; }
        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 分账收款方
        /// </summary>
        public string MchName { get; set; }
        /// <summary>
        /// 收款方商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 分账金额，分为单位
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 业务归属商户Id
        /// </summary>
        public long BelongMchId { get; set; }
        /// <summary>
        /// 分账描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
