using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.GoodsTag
{

    /// <summary>
    /// GoodsTag享受优惠回滚任务
    /// </summary>
    public class GoodsTagEnjoyFavorRollbackTask : TaskBase, IEntity<string>
    {
        /// <summary>
        /// 分账订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }

        /// <summary>
        ///GoodsTag回滚类型
        /// </summary>
        public GoodsTagRollbackType Type { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }

        public int Channel { get; set; }

        /// <summary>
        /// 优惠配置Id
        /// </summary>
        public long GoodsTagConfigId { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }


        public override string GetSerchKey()
        {
            return PaymentOrderId;
        }
    }
}
