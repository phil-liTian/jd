using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Parking
{
    public class ParkingReservationStatistics : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 区域ID
        /// </summary>
        public long AreaID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 最后一次预约时间
        /// </summary>
        public DateTime ReservationTime { get; set; }

        /// <summary>
        /// 预约数量
        /// </summary>
        public int Count { get; set; }
    }
}
