using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购营销记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanMarketRecord :IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 用户购买记录
        /// </summary>
        public List<PurchaseRecord> TuanList { get; set; }
    }
    /// <summary>
    /// 用户购买记录
    /// </summary>
    public class PurchaseRecord
    {
        /// <summary>
        /// 
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
    }
}
