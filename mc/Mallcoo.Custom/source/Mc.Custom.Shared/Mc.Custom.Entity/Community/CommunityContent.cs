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
    /// 新天地-圈子内容
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityContent : LBaseMPEntity
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string ContentNo { get; set; }
        #region 发布人信息
        /// <summary>
        /// 发布ID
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
        #endregion
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        public string CircleName { get; set; }
        /// <summary>
        /// 话题ID
        /// </summary>
        public long TopicID { get; set; }
        /// <summary>
        /// 话题名称
        /// </summary>
        public string TopicName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }
        /// <summary>
        /// 商户图片
        /// </summary>
        public string ShopPhoto { get; set; }
        /// <summary>
        /// 原图
        /// </summary>
        public string OriginalPhoto { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public long LikeCount { get; set; }
        /// <summary>
        /// 点赞数基数（用于放大基数）
        /// </summary>
        public long BaseLikeCount { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public CommunityContentStatus Status { get; set; }
        /// <summary>
        /// 发布类型
        /// </summary>
        public CommunityContentType Type { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// logo颜色
        /// </summary>
        public LogoColor logoColor { get; set; }
        /// <summary>
        ///评论数
        /// </summary>
        public long CommentCount { get; set; }
        #region   2020-10-10   水印贴纸相关迭代
        /// <summary>
        /// 带水印的图
        /// </summary>
        public string WatermarkPhoto { get; set; }

        #endregion

        #region  2021-03-22  多图
        /// <summary>
        /// 图片list
        /// </summary>
        public List<string> Pictures { get; set; }
        #endregion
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
        /// 首次上架时间，用于计算奖励
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? FirstLaunchTime { get; set; }
        /// <summary>
        /// 日志
        /// </summary>
        public List<OperatorLog> Logs { get; set; }
        #endregion
        #region
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        #endregion

        #region
        /// <summary>
        /// 未审核的评论数
        /// </summary>
        [BsonIgnore]
        public long NotAuditCommentCount { get; set; }
        #endregion
    }
    /// <summary>
    /// 审核信息
    /// </summary>
    public class OperatorLog
    {
        /**
       * 操作人ID
       */

        public long OperatorID { get; set; }
        /**
         * 操作人名称
         */
        public string OperatorName { get; set; }
        /**
         * 操作时间
         */
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }
        /**
         * 备注
         */
        public string Remarks { get; set; }
    }
}
