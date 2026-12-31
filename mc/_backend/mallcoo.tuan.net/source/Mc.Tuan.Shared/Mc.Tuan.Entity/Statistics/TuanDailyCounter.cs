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
    /// 团购每日计数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TuanDailyCounter : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Day { get; set; }
        /// <summary>
        /// 售出数量
        /// </summary>
        public int Saled { get; set; }
        /// <summary>
        /// 售得金额
        /// </summary>
        public double Earned { get; set; }
        /// <summary>
        /// 买家数
        /// </summary>
        public int Buyer { get; set; }
        /// <summary>
        /// 核销数
        /// </summary>
        public int Verification { get; set; }
        /// <summary>
        /// 核销人数
        /// </summary>
        public int VerificationUser { get; set; }
    }
}
