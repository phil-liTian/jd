using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 手动退款单处理结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ManualResult:IAutoIncr<long>
    {
        /// <summary>
        /// Key 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 手动退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 是否处理完成 （否即取消）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 第三方流水单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 退款账号
        /// </summary>
        public string AccountNo { get; set; }
        /// <summary>
        /// 退款渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ProcessTime { get; set; }
        /// <summary>
        /// 处理后结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 任务ID 对应 ManualRefundProcessTask主键
        /// </summary>
        public long TaskId { get; set; }
        /// <summary>
        /// 接收退款账号
        /// </summary>
        public string ReciveAccount { get; set; }
    }
}
