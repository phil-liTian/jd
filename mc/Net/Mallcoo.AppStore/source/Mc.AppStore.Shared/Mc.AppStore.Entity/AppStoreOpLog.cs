using System;
using MongoDB.Bson;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.AppStore.Enum;

namespace Mc.AppStore.Entity
{
    [BsonIgnoreExtraElements]
    public class AppStoreOpLog : IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        public AppStoreOperatorModule Module { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 字段名称注释
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 字段名称
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 原值(修改前)
        /// </summary>
        public string OldValue { get; set; }

        /// <summary>
        /// 新值(修改后)
        /// </summary>
        public string NewValue { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
    }
}
