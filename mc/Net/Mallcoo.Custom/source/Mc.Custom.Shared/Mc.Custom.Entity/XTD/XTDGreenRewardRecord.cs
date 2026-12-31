using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    public class XTDGreenCouponUseRecord: IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 发券时间
        /// </summary>
        ///   [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// MQ原始数据
        /// </summary>

        public string Data { get; set; }
    }
}
