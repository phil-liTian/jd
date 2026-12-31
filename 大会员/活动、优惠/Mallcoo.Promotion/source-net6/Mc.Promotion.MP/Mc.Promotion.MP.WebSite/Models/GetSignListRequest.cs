using Mc.PromotionMPl.ViewModel;

namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 查询活动报名记录列表
    /// </summary>
    public class GetSignListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
       public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long? PromotionID { get; set; }
        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? EndTime { get; set; } 
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime? SessionStartTime { get; set; } 
        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime? SessionEndTime { get; set; } 
        /// <summary>
        /// 是否已签到
        /// </summary>
        public bool? IsConsumed { get; set; } 
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
