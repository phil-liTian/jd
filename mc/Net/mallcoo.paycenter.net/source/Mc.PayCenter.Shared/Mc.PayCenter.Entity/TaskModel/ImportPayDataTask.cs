using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 导入支付数据任务实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ImportPayDataTask: TaskBase, IEntity<String>
    {
        /// <summary>
        /// key 
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 应用系统枚举CMS
        /// </summary>
        public Mc.Mall.GeneralEntity.Pay.PayTarget PayTarget { get; set; }
        /// <summary>
        /// 应用系统ID（支付中心）
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 处理状态
        /// </summary>
        public ImportDataState State { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ProcessTime { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 创建者用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 创建者用户名称
        /// </summary>
        public string UserName { get; set; }
        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
