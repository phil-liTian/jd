using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 运动云签到
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckIn : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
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
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 签到积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 签到时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CheckInTime { get; set; }

        /// <summary>
        /// 时间戳(用于比较)
        /// </summary>
        public long Timestamp { get; set; }

        /// <summary>
        /// 签到楼层
        /// </summary>
        public int Floor { get; set; }
        public CheckIn()
        {
            CheckInTime = DateTime.Now;
        }
    }
}
