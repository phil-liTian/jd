using Mc.Invite.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Entity.Invite
{
    /// <summary>
    /// 邀请日志(辅助记录)
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvitingLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long? ActivityID { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 邀请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InviteTime { get; set; }


        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string InviteMobile { get; set; }

        /// <summary>
        /// 被邀请人ID
        /// </summary>
        public long BeInviteUID { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string BeInviteMobile { get; set; }

        /// <summary>
        /// 日志
        /// </summary>
        public string Msg { get; set; }
    }
}
