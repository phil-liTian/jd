using Mc.Custom.Enum.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 社群研发配置
    /// </summary>
    public class CommunityExtentionConfig : LBaseMPEntity
    {
        /// <summary>
        /// 是否显示贴纸
        /// </summary>
        public bool IsShowWatermark { get; set; }
        /// <summary>
        /// 是否展示发布按钮
        /// </summary>
        public bool IsShowPublishBtnPhoto { get; set; }
        /// <summary>
        /// 是否展示热门话题
        /// </summary>
        public bool IsShowHotTopic { get; set; }
        /// <summary>
        /// 是否有话题
        /// </summary>
        public bool HasTopic { get; set; } = true;
        /// <summary>
        /// 是否有标题
        /// </summary>
        public bool HasTitle { get; set; } = false;

        /// <summary>
        /// 是否内容含有多图
        /// </summary>
        public bool HasMultiplePictures { get; set; } = false;
        /// <summary>
        ///检验文字供应商
        /// </summary>
        public CheckGreenSupplier CheckGreenTextSupplier { get; set; }
        /// <summary>
        /// 检测图片供应商
        /// </summary>
        public CheckGreenSupplier CheckGreenImageSupplier { get; set; }
        /// <summary>
        /// 奖励备注
        /// </summary>
        public string RewardRemarks { get; set; }
        /// <summary>
        /// 是否审核
        /// </summary>
        public bool IsNeedAudit { get; set; }
        /// <summary>
        /// 是否支持奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }
        /// <summary>
        /// 是否支持奖励抽奖机会
        /// </summary>
        public bool IsRewardGame { get; set; }
        /// <summary>
        /// 是否展示我的赞
        /// </summary>
        public bool IsShowUserLike { get; set; } = false;
    }
}
