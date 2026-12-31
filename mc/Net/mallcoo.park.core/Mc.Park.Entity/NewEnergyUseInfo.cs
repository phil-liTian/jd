
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新能源用户记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class NewEnergyUseInfo : IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long BusiID { get; set; }

        /// <summary>
        /// 记录状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 优惠类型/ 金额：0；分钟：1
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// 优惠金额/分
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 优惠时长/分钟
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 使用人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 轻用户ID
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车牌类型
        /// </summary>
        public CarType CarType { get; set; }
    }
}
