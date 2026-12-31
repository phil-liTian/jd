using Mc.Custom.Enum.HT;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Custom.Entity.HT
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HTRechargeLogs : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 充值金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 充值时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }
        /// <summary>
        /// 充值订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 充值订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        public Mc.Mall.Enum.PayType PayChannel { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public HTRechargeStatus Status { get; set; }
        /// <summary>
        /// 操作日志
        /// </summary>
        public List<OrderLogs> Logs { get; set; }
    }
    public class OrderLogs
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
    }
}
