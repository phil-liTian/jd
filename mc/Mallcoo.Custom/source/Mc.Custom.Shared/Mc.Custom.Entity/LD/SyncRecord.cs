using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using Mc.Custom.Enum.LD;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD
{
    /// <summary>
    /// 同步记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SyncRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        public SyncModule Module { get; set; }

        /// <summary>
        /// 最后一次同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastSyncTime { get; set; }

        [BsonIgnore]
        public DateTime EndTime { get; set; }
    }
}
