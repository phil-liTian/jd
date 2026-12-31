using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel
{
    #region 下拉列表
    /// <summary>
    /// 根据活动ID查询
    /// </summary>
    public class GetDropDownActivityListResponse : ResponseModel<List<GetDropDownActivityListModel>> { }

    /// <summary>
    /// 活动下拉列表返回
    /// </summary>
    public class GetDropDownActivityListModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
    }
    #endregion

    #region 详情
    /// <summary>
    /// 详情返回
    /// </summary>
    public class GetHYActivityByIDResponse : ResponseModel<GetHYActivityByIDModel> { }
    /// <summary>
    /// 详情数据
    /// </summary>
    public class GetHYActivityByIDModel
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 二级分类名称
        /// </summary>

        public string SubCategoryName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 报名开始时间
        /// </summary>
        public string SignStartTime { get; set; }
        /// <summary>
        /// 报名结束时间
        /// </summary>
        public string SignEndTime { get; set; }
    }
    #endregion



}
