using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 每日发放数量记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class EDSendCountRecord : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券规则表ID（CatSendCoupon.ID）
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 发放数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 当前日期，格式：20240828
        /// </summary>
        public long DailyInt { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
