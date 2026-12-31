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
    /// 每人每日领取记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserEDGetCouponRecord : IEntity<string>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 领取数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 领取日期
        /// </summary>
        public long GetTimeCount { get; set; }
    }
}
