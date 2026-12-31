using System;
using MongoDB.Bson;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.AppStore.Enum;

namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 申请信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ApplyInfo : IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string Contactor { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
    }
}
