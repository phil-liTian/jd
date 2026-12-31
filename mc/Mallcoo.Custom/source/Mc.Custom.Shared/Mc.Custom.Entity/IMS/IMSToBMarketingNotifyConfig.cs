using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.IMS
{
    /// <summary>
    /// IMS ToB营销推送配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class IMSToBMarketingNotifyConfig : LBaseMPEntity
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// IMS营销规则ID
        /// </summary>
        public long IMSRuleID { get; set; }
        /// <summary>
        /// 需推送的用户列表
        /// </summary>
        public List<NotifyUserEntity> NotifyUsers { get; set; }
        /// <summary>
        /// 是否发送短信
        /// </summary>
        public bool IsSendSMS { get; set; }
        /// <summary>
        /// 是否发送微信模板消息
        /// </summary>
        public bool IsSendWeChat { get; set; }
        /// <summary>
        /// 是否发送邮件
        /// </summary>
        public bool IsSendEmail { get; set; }
        /// <summary>
        /// 邮件模板
        /// </summary>
        public string EmailTemplate { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Enum.BasicStatus Status { get; set; }
        /// <summary>
        /// 用户信息
        /// </summary>
        public class NotifyUserEntity
        {
            /// <summary>
            /// uid
            /// </summary>
            public long UID { get; set; }
            /// <summary>
            /// 姓名
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 邮箱
            /// </summary>
            public string Email { get; set; }
        }
    }
}
