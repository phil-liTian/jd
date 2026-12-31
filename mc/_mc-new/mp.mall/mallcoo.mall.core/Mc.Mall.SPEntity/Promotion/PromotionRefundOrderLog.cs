using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 退款单日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionRefundOrderLog : IEntity<string>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long RefundOrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 支付中心退单号
        /// </summary>
        public string PayCenterRefundOrderID { get; set; }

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
        /// 退单状态
        /// </summary>
        public PromotionRefundOrderStatus RefundOrderStatusOld { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public PromotionRefundOrderStatus RefundOrderStatusNew { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public PromotionPayState RefundStatusOld { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public PromotionPayState RefundStatusNew { get; set; }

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
        /// 描述
        /// </summary>
        public string OperateDesc { get; set; }

        public PromotionRefundOrderLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
