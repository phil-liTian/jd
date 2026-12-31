using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.ContactConfig
{
    /// <summary>
    /// 当前通知配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CurrentNotifyConfig:IEntity<String>
    {
        /// <summary>
        /// 主键 ，与NotifyConfig的ID相同
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 联系人ID
        /// </summary>
        public long ContactId { get; set; }
        /// <summary>
        /// 通知事件
        /// </summary>
        public NotifyEvent NotifyEvent { get; set; }
        /// <summary>
        /// 下次通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextNotifyTime { get; set; }
        /// <summary>
        /// 当前通知次数
        /// </summary>
        public int NotifyCount { get; set; }
        /// <summary>
        /// 上次通知日期 例：2016-12-08
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastNotifyDate { get; set; }

    }
}
