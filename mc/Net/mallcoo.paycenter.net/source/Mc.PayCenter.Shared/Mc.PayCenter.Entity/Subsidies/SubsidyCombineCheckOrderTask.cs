using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Subsidies
{
    /// <summary>
    /// 补差聚合检查任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyCombineCheckOrderTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 合并订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 补差订单号
        /// </summary>
        public string SubsidyOrderId { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        public override string GetSerchKey()
        {
            return SubsidyOrderId;
        }
    }
}
