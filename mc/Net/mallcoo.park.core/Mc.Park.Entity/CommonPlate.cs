
using Mc.Park.Enum;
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
    /// 常用车牌
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CommonPlate : IEntity<string>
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
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///  是否缴费车辆
        /// </summary>
        public bool IsPayed { get; set; }

        /// <summary>
        ///  UUID
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public CommonPlate() { }
        /// <summary>
        /// 
        /// </summary>
        public CommonPlate(long mallID, long parkId, long uid, string openId, string plateNo, string uuid, bool isPayed = false)
        {
            MallID = mallID;
            ParkID = parkId;
            UID = uid;
            OpenId = openId;
            UUID = uuid;
            PlateNo = plateNo;
            IsPayed = isPayed;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
