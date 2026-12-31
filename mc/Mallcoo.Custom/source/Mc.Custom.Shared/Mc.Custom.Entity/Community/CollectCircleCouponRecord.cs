using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 领取券
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class CollectCircleCouponRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 券的追踪ID
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }
        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CollectTime { get; set; }
    }
}
