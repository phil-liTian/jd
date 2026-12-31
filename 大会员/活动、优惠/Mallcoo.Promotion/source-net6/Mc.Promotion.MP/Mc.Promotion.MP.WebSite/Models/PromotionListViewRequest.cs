using Mc.Mall.Enum;
using Mc.PromotionMPl.ViewModel;

namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 活动优惠列表入参
    /// </summary>
    public class PromotionListViewRequest: RequestModel
    {
        /// <summary>
        /// 类型【1、活动；2、优惠】
        /// </summary>
       public PromotionUsedForType UsedForType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
       public long MallID { get; set; }
        /// <summary>
        /// 状态【0、禁用；1、启用】
        /// </summary>
        public Mc.Mall.Enum.Status? Status { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime{get;set;} 
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name{get;set;} 
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long? ID{get;set;} 
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID{get;set;} 
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID{get;set;} 
        /// <summary>
        /// 是否不在列表显示
        /// </summary>
        public bool? NotShowInList{get;set;}
        /// <summary>
        /// 优惠阶段【0、即将开始；1、进行中；2、已结束；】
        /// </summary>
        public int? Plane{get;set;} 
        /// <summary>
        /// 场次类型【1、单场次；2、多场次；3、周期循环】
        /// </summary>
        public int? SessionType{get;set;}
        /// <summary>
        /// 第几页，默认第一页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
