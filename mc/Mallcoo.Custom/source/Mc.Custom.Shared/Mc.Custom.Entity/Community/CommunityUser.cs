using Mc.Custom.Enum.Community;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 社群用户
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityUser : LBaseMPEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        ///加入的圈子
        /// </summary>
        public List<JoinProject> JoinCircles { get; set; }
        /// <summary>
        /// 参加的话题
        /// </summary>
        public List<JoinProject> JoinTopics { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public UserStatus? Status { get; set; }
        /// <summary>
        /// 话题id
        /// </summary>
        [BsonIgnore]
        public long  TopicId { get; set; }
        /// <summary>
        /// 圈子d
        /// </summary>
        [BsonIgnore]
        public long CircleId { get; set; }

        /// <summary>
        /// 发布类型
        /// 猫管家-PGC发布的时候
        /// uid等于shopid
        /// nickName等于shopName
        /// userAvatar等于shopLogo
        /// </summary>
        public CommunityContentType Type { get; set; } = CommunityContentType.UGC;
        /// <summary>
        /// 点赞数量
        /// </summary>

        public long LikeCount { get; set; } =0;
    }
    /// <summary>
    /// 参加的话题和圈子
    /// </summary>
    public class JoinProject
    {
        /// <summary>
        /// 话题或者圈子ID
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 话题或者圈子名称
        /// </summary>
        public string Name { get; set; }
    }
}
