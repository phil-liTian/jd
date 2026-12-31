using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MemberPro.Entity.Taskz
{
    /// <summary>
    /// 付费会员相关变更延迟通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusNotifyDelayTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 付费会员ID（MemberPlus.ID）
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NotifyTime { get; set; }

        /// <summary>
        /// 付费会员相关变更通知任务 实体
        /// </summary>
        public MemberPlusNotifyTask NotifyTask { get; set; }

        /// <summary>
        /// 是否处理成功（true：处理成功，false：处理失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
