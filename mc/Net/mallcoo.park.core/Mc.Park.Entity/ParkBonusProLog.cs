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
    /// 积分Pro使用日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkBonusProLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///  OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 配置ID
        /// </summary>
        public string ConfigID { get; set; }

        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 本次使用
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        ///  手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ParkBonusProLog()
        { }

        public ParkBonusProLog(long mallID,string orderTradeNo, long parkId, long uid, string openId,string configID ,double bonus)
        {
            MallID = mallID;
            ParkID = parkId;
            OrderTradeNo = orderTradeNo;
            UID = uid;
            OpenId = openId;
            ConfigID = configID;
            Bonus = bonus;
            CreateTime = DateTime.Now;
        }
    }
}
