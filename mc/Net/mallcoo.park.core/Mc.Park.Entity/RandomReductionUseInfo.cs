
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
    /// 随机立减用户记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RandomReductionUseInfo : IAutoIncr<string>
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
        /// 随机区间
        /// </summary>
        public string RandomItemID { get; set; }

        /// <summary>
        /// 本次随机金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }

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
        /// 是否业务发放
        /// </summary>
        public bool isByOther { get; set; }

        #region 业务发放限制

        /// <summary>
        /// 业务发放开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OtherStartTime { get; set; }

        /// <summary>
        /// 业务发放结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OtherEndTime { get; set; }

        /// <summary>
        /// 有效期类型 1|长期优惠, 2|定期优惠，3|周期优惠
        /// </summary>
        public DateValidityType DateValidityType { get; set; }

        /// <summary>
        /// 周期规则 （周期优惠时需要设置）1|法定节假日，2|工作日
        /// </summary>
        public ConvertTimeType ConvertTimeType { get; set; }

        /// <summary>
        /// 星期配置 （周期规则=指定星期时需要设置） DayOfWeek 0-7|星期1-星期7（星期天）
        /// </summary>
        public List<int> Days { get; set; }

        #endregion
    }
}
