using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Community
{
    /// <summary>
    /// 业务类型
    /// </summary>
    public enum BusinessType
    {
        /// <summary>
        ///社群内容
        /// </summary>
        [Description("社群内容")]
        CommunityContent =1,

        /// <summary>
        ///社群评论
        /// </summary>
        [Description("社群评论")]
        CommunityComment =2,
    }
    /// <summary>
    /// 奖励类型
    /// </summary>
    public enum RewardBusinessType
    {
        /// <summary>
        ///社群内容
        /// </summary>
        [Description("社群内容")]
        Content = 1,
        /// <summary>
        ///加入圈子
        /// </summary>
        [Description("加入圈子")]
        JoinCircle =2,
        /// <summary>
        ///参与话题
        /// </summary>
        [Description("参与话题")]
        JoinTopic =3,
        /// <summary>
        ///评论
        /// </summary>
        [Description("评论")]
        Comment = 4,
        /// <summary>
        ///被点赞
        /// </summary>
        [Description("被点赞")]
        Liked = 5,
        /// <summary>
        ///被评论
        /// </summary>
        [Description("被评论")]
        Commented = 6,

    }
}
