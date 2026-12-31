using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 完结分账订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FinishSharingOrder : IAutoIncr<string>
    {
        /// <summary>
        /// Key 自增ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付订单Id
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 平台子商户ID
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 完结分账单号，业务完结分账单号，注意唯一
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 渠道交易流水号
        /// </summary>
        public string TransacationNo { get; set; }

        /// <summary>
        /// 完结接口调用成功事件
        /// </summary>
        public DateTime FinishSharingTime { get; set; }

        /// <summary>
        /// 状态变更时间
        /// </summary>
        public DateTime StatusChangeTime { get; set; }

        /// <summary>
        /// 完结描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 分账完结状态
        /// </summary>
        public SharingStatus SharingStatus { get; set; }

        /// <summary>
        /// 关单原因
        /// </summary>
        public string CloseReason { get; set; }

        /// <summary>
        /// 状态更新时间
        /// </summary>
        public DateTime StatusUpdateDate { get; set; }

        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string SharingNo { get; set; }

        /// <summary>
        /// 完结时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishDate { get; set; }

        /// <summary>
        /// 申请结果
        /// </summary>
        public ChannelFinishSharing ChannelFinishSharing { get; set; }

        /// <summary>
        /// 查询状态
        /// </summary>
        public ChannelFinishSharingQuery ChannelFinishSharingQuery { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ChannelFinishSharing
    {
        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ChannelFinishSharingQuery
    {
        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
