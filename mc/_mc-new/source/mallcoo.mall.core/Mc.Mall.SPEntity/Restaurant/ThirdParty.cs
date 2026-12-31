using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 第三方
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdParty : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 平台APPkey
        /// </summary>
        public string AppKey { get; set; }
        /// <summary>
        /// 平台密钥
        /// </summary>
        public string Secret { get; set; }
        /// <summary>
        /// 排号平台
        /// </summary>
        public QueuePlatForm QueuePlatForm { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ThirdParty()
        {
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            Status = Enum.Status.Normal;
        }
    }
}
