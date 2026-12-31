using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 支付通知应用系统任务模型
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserPayMessageTaskModel : TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key 支付单号
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PaymentId { get; set; }
     
        /// <summary>
        /// 应用类型
        /// </summary>
        public string AppType { get; set; }

        /// <summary>
        /// 支付内容
        /// </summary>
        public string PaymentContent { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }

        public long MallId { get; set; }

        public long UserId { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PaymentTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 下次通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextRemindTime { get; set; }
        /// <summary>
        /// 通知状态
        /// </summary>
        public NotifyState State { get; set; }
        /// <summary>
        /// 订单详情页地址
        /// </summary>
        public string OrderUrl { get; set; }

        /// <summary>
        /// 下次基础间隔秒数
        /// </summary>
        public int Interval { get; set; }
        public override string GetSerchKey()
        {
            return PaymentId;
        }
    }
}
