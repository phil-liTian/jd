
using Mc.Invite.Enum;
using MongoDB.Bson;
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
    /// 邀请 授权记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvitingAuthApplyID : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }

        /// <summary>
        /// 订阅授权的Id
        /// </summary>
        public string AuthApplyId { get; set; }

        /// <summary>
        /// 最后一次操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

}
