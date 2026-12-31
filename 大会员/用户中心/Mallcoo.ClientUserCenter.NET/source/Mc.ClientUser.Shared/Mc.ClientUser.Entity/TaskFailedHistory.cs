using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 失败任务历史记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TaskFailedHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 源数据表ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 源数据表名
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// 源数据内容
        /// </summary>
        public string Content { get; set; }
        
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TaskTime { get; set; }
        
        /// <summary>
        /// 创建时间（归档时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}