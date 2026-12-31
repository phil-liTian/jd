using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Ads
{
    /// <summary>
    /// 浮标广告日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AdsBuoyLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 浮标广告配置ID
        /// </summary>
        public long AdsBuoyID { get; set; }
        /// <summary>
        /// 修改前配置
        /// </summary>
        public string AdsBuoyJson { get; set; }
        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
