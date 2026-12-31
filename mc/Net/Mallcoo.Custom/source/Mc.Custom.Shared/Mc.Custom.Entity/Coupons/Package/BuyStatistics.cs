using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Package
{
    /// <summary>
    /// 购买统计
    /// </summary>
    public class BuyStatistics: IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 大礼包ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 渠道 1:购买大礼包
        /// </summary>
        public int Channel { get; set; } = 1;

        /// <summary>
        /// 已购买数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 最后一次购买时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
