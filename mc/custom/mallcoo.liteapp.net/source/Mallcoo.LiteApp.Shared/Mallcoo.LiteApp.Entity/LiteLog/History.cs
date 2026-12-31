using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Enum;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序操作历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class History : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 历史ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppID { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }

        /// <summary>
        /// 事件
        /// </summary>
        public MiniAppEventType EventType { get; set; }

        /// <summary>
        /// 历史的描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作完成前的线上版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 操作完成后的线上版本
        /// </summary>
        public string AfterVersion { get; set; }
    }
}
