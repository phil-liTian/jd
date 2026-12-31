using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 累计核销统计实体
    /// </summary>
    [Obsolete("即将废弃，改为TotalVerifyStatisticsV2表")]
    public class TotalVerifyStatistics : IEntity<string>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public long Count { get; set; }
    }
}
