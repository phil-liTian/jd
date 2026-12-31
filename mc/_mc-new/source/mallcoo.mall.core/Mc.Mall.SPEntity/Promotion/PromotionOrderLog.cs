using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 订单log
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionOrderLog : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayCenterOrderID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public PromotionOrderStatus OrderStatusOld { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public PromotionOrderStatus OrderStatusNew { get; set; }

        /// <summary>
        /// 支付
        /// </summary>
        public PromotionPayState PayStateOld { get; set; }

        /// <summary>
        /// 支付
        /// </summary>
        public PromotionPayState PayStateNew { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatusOld { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatusNew { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string OperateDesc { get; set; }             

        /// <summary>
        /// 构造函数
        /// </summary>
        public PromotionOrderLog()
        {
            CreateTime = DateTime.Now;
        }

    }
}
