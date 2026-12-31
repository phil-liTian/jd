using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Community
{
    public class CommunityContentModel
    {
        /// <summary>
        /// id
        /// </summary>
        [SubDisplayName("内容id", 1)]
        public long  ID { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        [SubDisplayName("内容详情",2)]
        public string Content { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        [SubDisplayName("发布人昵称", 3)]
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("发布人手机号", 4)]
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [SubDisplayName("会员卡号", 5)]
        public string CardNo { get; set; }
        /// <summary>
        ///评论数
        /// </summary>
        [SubDisplayName("评论量", 6)]
        public long CommentCount { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        [SubDisplayName("点赞量", 7)]
        public long LikeCount { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        [SubDisplayName("所属圈子",8)]
        public string CircleName { get; set; }
        /// <summary>
        /// 话题名称
        /// </summary>
        [SubDisplayName("所属话题",9)]
        public string TopicName { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        [SubDisplayName("展示序号", 10)]
        public long Rank { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [SubDisplayName("发布时间", 11)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        [SubDisplayName("状态", 12)]
        public string Status { get; set; }
    }
}