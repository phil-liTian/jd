using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.ContactConfig
{
    /// <summary>
    /// 通知配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class NotifyConfig:IEntity<String>
    {
        /// <summary>
        /// 主键  mallid_contactid_notifyevent 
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
        /// 通知时段（指定时间范围） 例：9:00-18:00
        /// </summary>
        public string NotifyHour { get; set; }
        /// <summary>
        /// 通知频率 间隔时间，例如：15s 表示15秒，15m,1h
        /// </summary>
        public string NotifyInterval { get; set; }
        /// <summary>
        /// 消息打开链接（接收消息后提示的链接）
        /// </summary>
        public string MessageUrl { get; set; }
        /// <summary>
        /// 每天最大通知次数，设为0表示不限制
        /// </summary>
        public int TotalCount { get; set; }
    }
}
