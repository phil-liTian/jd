using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.Entity
{
    /// <summary>
    /// 车牌号修改记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CarNoCorrectRecord : BaseParkInfo, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 位置
        /// </summary>
        public ParkingLotPlace Place { get; set; }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CorTime { get; set; }

        /// <summary>
        /// 停车类型
        /// </summary>
        public ParkingType ParkingType { get; set; }

        /// <summary>
        /// 修改原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Editor { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
