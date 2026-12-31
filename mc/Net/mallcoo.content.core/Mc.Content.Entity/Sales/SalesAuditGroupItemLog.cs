using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 审核分组历史
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesAuditGroupItemLog : IAutoIncr<long>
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
        /// 分组ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 更改前分组数据
        /// </summary>
        public string GoupJson { get;set; }
        /// <summary>
        /// 创建人ID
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
