using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 手动退款单处理任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ManualRefundProcessTask: TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// Key 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 处理状态
        /// </summary>
        public ManualRefundState State { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者用户ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ProcessTime { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMsg { get; set; }
        public override string GetSerchKey()
        {
            return ID.ToString();
        }
    }
}
