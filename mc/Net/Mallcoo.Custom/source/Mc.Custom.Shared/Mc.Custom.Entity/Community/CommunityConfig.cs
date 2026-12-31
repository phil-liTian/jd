using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 新天地-社群配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityConfig : LBaseMPEntity
    {
        /// <summary>
        /// banner
        /// </summary>
        public List<Banner> BannerList { get; set; }
        /// <summary>
        ///话题
        /// </summary>
        public List<long> TopicIDList { get; set; }
        /// <summary>
        /// 发布按钮名称
        /// </summary>
        public string PublishBtnPhoto { get; set; }
        /// <summary>
        /// 是否展示发布按钮
        /// </summary>
        public bool IsShowPublishBtn { get; set; } = true;
        #region 发布内容奖励
        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }
        /// <summary>
        /// 奖励积分
        /// </summary>
        public long RewardBonus { get; set; }
        /// <summary>
        /// 针对单人每天发送奖励限制 
        /// </summary>
        public long? RewardLimit { get; set; }
        #region  奖励券
        /// <summary>
        /// 被邀请人奖励-是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; } = false;

        /// <summary>
        /// 被邀请人奖励-奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }
        #endregion

        #region 奖励游戏机会

        /// <summary>
        /// 被邀请人奖励-奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; } = false;

        /// <summary>
        /// 被邀请人奖励-游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }
        #endregion
        #endregion
        /// <summary>
        /// 贴纸设置
        /// </summary>
        public List<Watermark> Watermarks { get; set; }
        /// <summary>
        /// 编辑类型  1:全局配置   2.广场首页配置   3.奖励规则设置   4.贴纸设置
        /// </summary>
        [BsonIgnore]
        public int UpdateType { get; set; }
        /// <summary>
        /// 分享内容  暂时只是首页分享
        /// </summary>
        public ShareContent ShareContent { get; set; }
        /// <summary>
        /// 是否展示热门话题
        /// </summary>
        public bool IsShowHotTopic { get; set; } = false;
        /// <summary>
        /// 热门话题内容
        /// </summary>
        public HotTopic HotTopic { get; set; }
        #region  2022-6-10新增内容 渝北定制（做成通用功能）  审核
        /// <summary>
        /// 文章是否需要人工审核
        /// </summary>
        public bool IsNeedAuditContent { get; set; } = false;
        /// <summary>
        /// 评论是否需要人工审核
        /// </summary>
        public bool IsNeedAuditComment { get; set; } = false;
        #endregion
        #region  2022-6-10新增内容 渝北吾悦定制奖励(接口通用，后台只有渝北)
        /// <summary>
        /// 奖励
        /// </summary>
        public RewardRule RewardRule { get; set; }
        /// <summary>
        /// 社群所有积分奖励上线
        /// </summary>
        public long? RewardAllBonusLimit { get; set; }
        #endregion
        #region 渝北定制
        /// <summary>
        /// 社群介绍
        /// </summary>
        public string Introduction { get; set; }
        #endregion
    }
    /// <summary>
    /// 贴纸设置
    /// </summary>
    public class Watermark
    {
        /// <summary>
        /// id=》guid
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 显示的图片
        /// </summary>
        public string DisplayPhoto { get; set; }
        /// <summary>
        /// 水印
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 水印名称
        /// </summary>
        public string Title { get; set; }
    }
    /// <summary>
    /// 分享信息
    /// </summary>
    public class ShareContent
    {
        /// <summary>
        /// 转发图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title { get; set; }
    }

    /// <summary>
    /// 热门话题
    /// </summary>
    public class HotTopic
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public List<Banner> Content { get; set; }

    }

    /// <summary>
    /// 渝北定制奖励
    /// </summary>
    public class RewardRule
    {

        /// <summary>
        /// 加入圈子是否发奖励
        /// </summary>
        public bool IsRewardByJoinCircle { get; set; } = false;
        /// <summary>
        ///加入圈子的奖励
        /// </summary>
        public RewardInfo RewardByJoinCircle { get; set; }
        /// <summary>
        /// 加入话题是否发奖励
        /// </summary>
        public bool IsRewardByJoinTopic { get; set; } = false;
        /// <summary>
        ///加入话题的奖励
        /// </summary>
        public RewardInfo RewardByJoinTopic { get; set; }
        /// <summary>
        /// 评论内容是否发奖励（同一篇文章同一个人评论多次，算一次）
        /// </summary>

        public bool IsRewardByComment { get; set; }
        /// <summary>
        ///评论内容奖励（同一篇文章同一个人评论多次，算一次）
        /// </summary>
        public RewardInfo RewardByComment { get; set; }
        /// <summary>
        /// 被评论是否发奖励（同一篇文章同一个人评论多次，算一次）
        /// </summary>

        public bool IsRewardByCommented { get; set; }
        /// <summary>
        ///被评论奖励（同一篇文章同一个人评论多次，算一次）
        /// </summary>
        public CumulativeRewardInfo RewardByCommented { get; set; }
        /// <summary>
        /// 被喜欢奖励（同一篇文章重复操作点赞取消点赞只算一次）
        /// </summary>
        public bool IsRewardByLiked { get; set; }
        /// <summary>
        /// 被喜欢奖励（同一篇文章重复操作点赞取消点赞只算一次）
        /// </summary>
        public CumulativeRewardInfo RewardByLiked { get; set; }

    }
    /// <summary>
    /// 奖励详情
    /// </summary>
    public class RewardInfo 
    {
        /// <summary>
        /// 加入圈子是否发
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        ///奖励积分
        /// </summary>
        public long RewardBonus { get; set; }
        /// <summary>
        /// 0和null默认不限
        /// </summary>
        public long? RewardLimit { get; set; }
    }
    /// <summary>
    /// 累计奖励类型
    /// </summary>
    public class CumulativeRewardInfo : RewardInfo
    {
        /// <summary>
        /// 累计次数
        /// </summary>
        public long CumulativeNumber { get; set; }
        /// <summary>
        /// 时间限制
        ///记录单位是秒
        ///0或者null表示为不限
        /// </summary>
        public long? TimeLimit { get; set; }

    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 类型id
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        #region 展示参数

        /// <summary>
        /// 库存
        /// </summary>
        [BsonIgnore]
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        [BsonIgnore]
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 修改的投放量
        /// </summary>
        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        [BsonIgnore]
        public string  TypeName { get; set; }

        /// <summary>
        ///是否删除
        /// </summary>
        [BsonIgnore]
        public bool IsDel { get; set; }
        #endregion
        /**
         * 券投放ID
         */
        public long PutID { get; set; }
        /**
         * 券编码
         */
        public long RuleID { get; set; }
        /**
         * 投放量
         */
        public int PutInCount { get; set; }
        /**
         * 派发数量
         * 单次派发数量
         */
        public int RewardCount { get; set; }
        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }
        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }
    }
    /// <summary>
    /// 游戏
    /// </summary>
    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 类型id
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
    }


}
