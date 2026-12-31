using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 首页展示
    /// </summary>
    public class PromotionIndexModel
    {
        /// <summary>
        /// 最高分类ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 显示类型（true：图文模式，false：大图模式）
        /// </summary>
        public bool IsSmallType { get; set; }

        /// <summary>
        /// 一级分类是否有ICon
        /// </summary>
        public bool IsHasIcon { get; set; }

        /// <summary>
        /// 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）
        /// </summary>
        public bool IsLookBackShow { get; set; }

        /// <summary>
        /// 日历背景图片【小程序使用】
        /// </summary>
        public string CalendarBgImg { get; set; }

        /// <summary>
        /// 一级分类列表
        /// </summary>
        public List<PromotionCategoryModel> FirstCategoryList { get; set; }

        /// <summary>
        /// (活动、优惠)列表
        /// </summary>
        public List<PromotionModel> PromotionModelList { get; set; }
    }

    public class PromotionIndexListModel
    {
        /// <summary>
        /// 查询分类 显示类型（true：图文模式，false：大图模式)
        /// </summary>
        public PromotionDisplayStyle PromotionDisplayStyle { get; set; }

        /// <summary>
        /// 日历背景图片【小程序使用】
        /// </summary>
        public string CalendarBgImg { get; set; }

        /// <summary>
        /// (活动、优惠)列表
        /// </summary>
        public List<PromotionLModel> PromotionModelList { get; set; }
    }

    #region 分类返回实体
    public class CategoryListModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
    }
    /// <summary>
    /// 返回数据
    /// </summary>
    public class CategoryListResponse : ResponseModel<List<CategoryListModel>> { }

    #endregion

    #region 返回分类数据 hardy 20190116

    public class ActivityCategoryListResponse : ResponseModel<ActivityCategoryModel> { }
   

    public class ActivityCategoryModel
    {
        /// <summary>
        /// 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）（以根节点为准）
        /// </summary>
        public bool IsLookBackShow { get; set; }

        /// <summary>
        /// 分类数据列表
        /// </summary>
        public List<CategoryListModel> CategoryList { get; set; }

    }
    #endregion


    public class PromotionIndexResponse : ResponseModel<PromotionIndexModel> { }

    /// <summary>
    /// 首页活动优惠列表
    /// </summary>
    public class PromotionIndexListResponse : ResponseModel<PromotionIndexListModel> { }

    /// <summary>香港置地首页活动列表及当前用户可用的筛选标签。</summary>
    public class XgzdPromotionIndexListModel : PromotionListModel
    {
        /// <summary>查询「全部」时返回的可选标签。</summary>
        public List<string> ActSelLabelOptions { get; set; }
    }

    public class XgzdPromotionIndexListResponse : ResponseModel<XgzdPromotionIndexListModel> { }

    /// <summary>
    /// 一级、二级分类
    /// </summary>
    public class PromotionCategoryModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父分类ID
        /// 根节点的ParentID=-1
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// Icon
        /// </summary>
        public string TypeIcon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）（以根节点为准）
        /// </summary>
        public bool IsLookBackShow { get; set; }

    }

    #region 获取分类的参数
    /// <summary>
    /// 获取分类的参数
    /// </summary>
    public class GetCategoryRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int CategoryType { get; set; }

        /// <summary>
        /// 自定义分类ID
        /// </summary>
        public long? CategoryID { get; set; }
    }
    #endregion 

    /// <summary>
    /// 查询首页（分类、(活动、优惠）)
    /// </summary>
    public class GetPromotionRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动用途
        /// </summary>
        public PromotionUsedForType Type { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }


        public int pageIndex = 1;

        public int pageSize = 10;
        /// <summary>
        /// 排序(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;6：按照权重倒序展示;7：按照发布时间倒序展示)
        /// </summary>
        public int? orderField { get; set; }

        /// <summary>
        /// 活动时间：0：全部时间，1：今天 2：明天 3：后台 4：本周六 5：本周日 6：时间段
        /// </summary>
        public int timeType { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool? isNeedSign { get; set; }

        /// <summary>
        /// 加载数据类型： 1往期数据  0正常数据
        /// </summary>
        public int dataType { get; set; }
        /// <summary>
        /// 关键字查询
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// 活动筛选标签，精确匹配 ActFilterList.Title；不传或空白时不限制标签。
        /// 调用 Promotion/GetxgzdList 时表示选中的用户身份 Tab（公寓、办公），按活动的用户身份配置查询
        /// </summary>
        public string ActSelLabel { get; set; }
    }

    /// <summary>
    /// 活动报名
    /// </summary>
    public class PromotionSignUpResponse : ResponseModel<bool> { }
}
