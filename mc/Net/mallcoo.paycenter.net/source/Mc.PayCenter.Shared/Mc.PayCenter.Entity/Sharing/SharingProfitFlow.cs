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
    /// 分账流水表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitFlow : IEntity<String>
    {
        /// <summary>
        /// 支付中心分账流水单号主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 分账单号
        /// </summary>
        public string ShareOrderId { get; set; }
        /// <summary>
        /// 支付中心订单
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 分账金额，分为单位
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 分账接收方商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账接收方商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 分账出资商户号
        /// </summary>
        public string FinancedMchNo { get; set; }

        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 分账结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 分账完成时间
        /// </summary>
        public DateTime FinishTime { get; set; }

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

        /// <summary>
        /// 分账明细单号
        /// </summary>
        public string DetailId { get; set; }

    }
}
