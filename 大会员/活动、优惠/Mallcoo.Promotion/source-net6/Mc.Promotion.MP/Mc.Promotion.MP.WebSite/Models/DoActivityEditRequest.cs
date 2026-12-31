using Mc.Mall.Entity;
using Mc.PromotionMPl.ViewModel;

namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 活动设置
    /// </summary>
    public class DoActivityEditRequest : RequestModel
    {
        /// <summary>
        /// 优惠基本信息设置
        /// </summary>
        public string PostData { get; set; }
        /// <summary>
        /// 优惠券信息设置
        /// </summary>
        public string RewardPlanData { get; set; }
        /// <summary>
        /// 投放数量
        /// </summary>
        public int TotalCount { get; set; } 
        /// <summary>
        /// 优惠详情
        /// </summary>
        public string StrArticle { get; set; }
        /// <summary>
        /// 优惠规则
        /// </summary>
        public string Pact { get; set; }
        /// <summary>
        /// 转发标题
        /// </summary>
        public string WxTitle { get; set; }
        /// <summary>
        /// 转发内容
        /// </summary>
        public string WxContent { get; set; }
        /// <summary>
        /// 是否复制
        /// </summary>
        public bool IsCopy { get; set; }
        /// <summary>
        /// 报名字段
        /// </summary>
        public string SignFieldData { get; set; }
        /// <summary>
        /// 活动场次信息
        /// </summary>
        public string ActSessionData { get; set; }
        /// <summary>
        /// 周期循环
        /// </summary>
        public string CycleSessionItemsStr { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 标签集合
        /// </summary>
        public List<ActLabelItem> LabelItems { get; set; }

        public string FlagId { get; set; }

    }
}
