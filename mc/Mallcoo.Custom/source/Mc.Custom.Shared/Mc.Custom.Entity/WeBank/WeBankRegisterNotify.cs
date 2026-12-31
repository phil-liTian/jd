using Mc.Custom.Enum;
using Mc.Custom.Enum.MQ;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeBank
{
    /// <summary>
    /// 微众注册激活通知消息
    /// </summary>
    public class WeBankRegisterNotify : LIDEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType UserType { get; set; } = UserType.ViewUser;

        /// <summary>
        /// 发布状态
        /// </summary>
        public PublishStatus PublishStatus { get; set; } = PublishStatus.UnPublish;

        /// <summary>
        /// 通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NotifyTime { get; set; }

        /// <summary>
        /// 发布
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PublishTime { get; set; }
    }
}
