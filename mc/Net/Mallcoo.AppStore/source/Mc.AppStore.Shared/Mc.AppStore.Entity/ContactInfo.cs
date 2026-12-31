using System;
using MongoDB.Bson;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.AppStore.Enum;

namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 联系人信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ContactInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
