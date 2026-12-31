using Mc.Custom.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 昆明顺城停车券发放记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SCParkCouponRecord : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 消费ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double? Amount { get; set; }

        /// <summary>
        /// 奖励时长
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public string CardLevel { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 奖励渠道
        /// </summary>
        public RewardChannel Channel { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 日期转化值(用于判断)
        /// </summary>
        public long Timestap { get; set; }
    }
}
