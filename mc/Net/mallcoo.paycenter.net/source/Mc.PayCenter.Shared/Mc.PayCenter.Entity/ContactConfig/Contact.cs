using System.Collections.Generic;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.ContactConfig
{
    /// <summary>
    /// 联系人（用于接收MC=>商场 的通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Contact:IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 微信openid (艾逛公众号下)
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 是否接收消息
        /// </summary>
        public bool Enabled { get; set; }
        /// <summary>
        /// 接收通知事件
        /// </summary>
        public List<NotifyEvent> NotifyEvents { get; set; }
        /// <summary>
        /// 商场集合
        /// </summary>
        public List<long> MallIDList { get; set; }

        public Contact()
        {
            //Enabled = true;
        }
    }
}
