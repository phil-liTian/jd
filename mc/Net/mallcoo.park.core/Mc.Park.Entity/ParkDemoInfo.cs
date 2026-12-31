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
    /// 演示车场信息配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkDemoInfo : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车时长（分钟）
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 停车费用（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 优惠时长对应金额（分/分钟）
        /// </summary>
        public double TimeConvertMoney { get; set; }

        /// <summary>
        /// 是否通知车场成功（true|成功  false|失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
}
