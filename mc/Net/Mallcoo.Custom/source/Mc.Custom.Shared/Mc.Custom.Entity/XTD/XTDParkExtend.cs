using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地车场配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XTDParkExtend: LBaseMPEntity
    {
        /// <summary>
        /// 外部编号
        /// </summary>
        public string  ParkCode { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string ParkName { get; set; }
        /// <summary>
        /// 收费规则
        /// </summary>
        public string PaymentRule { get; set; }
        /// <summary>
        /// 收费说明
        /// </summary>
        public string PaymentDes { get; set; }
        /// <summary>
        /// 车场地址
        /// </summary>
        public string ParkAddress { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; } = 0;
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }
    }
}
