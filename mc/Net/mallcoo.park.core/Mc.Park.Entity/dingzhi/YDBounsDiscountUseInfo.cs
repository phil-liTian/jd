using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    ///  定制优惠(移动积分)使用记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class YDBounsDiscountUseInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 猫酷订单号
        /// </summary>
        public string MCTradeNo { get; set; }

        /// <summary>
        /// 畅由流水号
        /// </summary>
        public string CYNo { get; set; }

        /// <summary>
        /// 畅由订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// CY手机号
        /// </summary>
        public string CYMobile { get; set; }

        /// <summary>
        /// 移动积分数
        /// </summary>
        public int CYBonus { get; set; }

        /// <summary>
        /// 抵扣金额（分）
        /// 优惠金额通过畅由通知过来的point字段每120移动积分1元
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 状态（1|待使用，2|已使用，3|已回滚待使用
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExchangeTime { get; set; }

        /// <summary>
        /// 兑换结果 (畅由接口通知的交易状态)
        /// 订单状态
        ///  01：积分扣减成功
        ///  02：积分扣减失败
        /// </summary>
        public string ExchangeResult { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 合并订单号
        /// </summary>
        public string CombineNo { get; set; }

        /// <summary>
        /// 核销车场订单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 请求戳
        /// </summary>
        public string ReqUnix { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UsedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YDBounsDiscountUseInfo()
        {
            CreateTime = DateTime.Now;
        }
    }
}
