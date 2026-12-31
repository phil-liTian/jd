using Mc.Custom.Enum.XC;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 无车牌入场出场记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class NoPlateNoRecord : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }


        public long MallID { get; set; }

        /// <summary>
        /// openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 微信昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 供应商
        /// </summary>
        public string Supplier { get; set; }

        /// <summary>
        /// 车场Code
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public NoCarStatus NoCarStatus { get; set; }

        /// <summary>
        /// 出场状态
        /// </summary>
        public NoCarOutStatus NoCarOutStatus { get; set; } = NoCarOutStatus.UnKnow;

        /// <summary>
        /// 进场
        /// </summary>
        public VirtualCar VirtualCar { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceId { get; set; }
    }

    public class VirtualCar
    {
        /// <summary>
        /// 虚拟车牌
        /// </summary>
        public string Plate { get; set; }

        /// <summary>
        /// 进出场记录 id
        /// </summary>
        public long RecordID { get; set; }

        /// <summary>
        /// 进出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RecordTime { get; set; }

        /// <summary>
        /// 无需计费 add 2019年7月8日
        /// </summary>
        public double amount { get; set; } = 0;

        /// <summary>
        /// 车牌类型 2：无牌车 1：有牌车
        /// </summary>
        public int licenseType { get; set; } = 2;

        /// <summary>
        /// 关联 id
        /// </summary>
        public string RefID { get; set; }
    }
}
