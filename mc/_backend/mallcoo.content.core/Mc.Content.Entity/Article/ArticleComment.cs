using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Content.Entity
{
    /// <summary>
    /// 文章-评论
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ArticleComment : IAutoIncr<long>
    {
        public ArticleComment()
        {
            CreateTime = DateTime.Now;
            IsSelection = false;
            Status = Status.Normal;
            MallName = "";
            Type = 1;
            IsTopping = false;
        }
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 评论、回复内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 评论图片
        /// </summary>
        public List<string> PhotoList { get; set; }
        /// <summary>
        /// 是否为精选（加精操作）
        /// </summary>
        public bool IsSelection { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }
        /// <summary>
        /// 1:评论；2：回复
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 回复相应的评论ID
        /// </summary>
        public long ParentID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 创建时间（评论、回复时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 文章编号
        /// </summary>
        public long ArticleID { get; set; }

        /// <summary>
        /// 回复给谁
        /// </summary>
        public string ToName { get; set; }
        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsTopping { get; set; } = false;
        /// <summary>
        /// 置顶时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ToppingTime { get; set; }
    }
}
