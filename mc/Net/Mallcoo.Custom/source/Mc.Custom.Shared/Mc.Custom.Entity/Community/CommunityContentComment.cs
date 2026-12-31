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
    /// 新天地-评论
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityContentComment:LBaseMPEntity
    {
        /// <summary>
        /// uid
        /// </summary>
        public long  UID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 评论内容ID
        /// </summary>
        public long CommunityContentID { get; set; }
        /// <summary>
        /// 评论
        /// </summary>
        public string Comment { get; set; }
        /// <summary>
        /// 回复
        /// </summary>
        public List<CommentItem> Comments { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public long LikeCount { get; set; }
        #region 2022-06-13 渝北定制添加审核  接口通用后台不通用
        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditStatus AuditStatus { get; set; } = AuditStatus.AuditYes;
        /// <summary>
        /// 审核内容
        /// </summary>
        public OperatorLog AuditInfo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public CommunityContentStatus Status { get; set; } = CommunityContentStatus.Show;
        /// <summary>
        /// 日志
        /// </summary>
        public List<OperatorLog> Logs { get; set; }
        #endregion
    }
    /// <summary>
    /// 评论内容
    /// </summary>
    public class CommentItem
    {
        /// <summary>
        /// Id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }
        /// <summary>
        /// 评论内容
        /// </summary>
        public string Comment { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
