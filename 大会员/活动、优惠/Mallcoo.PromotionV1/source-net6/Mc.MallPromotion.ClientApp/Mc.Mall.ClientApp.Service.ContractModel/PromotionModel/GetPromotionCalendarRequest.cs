using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 优惠日历入参
    /// </summary>
    public class GetPromotionCalendarRequest : RequestModel
    {
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 是否使用入参时间【0;否；1:是;】
        /// </summary>
        public int IsUseParamDate { get; set; } = 0;

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 是否查询用户已领取
        /// </summary>
        public bool IsSearchUserReceive { get; set; } = false;
    }
    /// <summary>
    /// 优惠返回
    /// </summary>
    public class GetPromotionResponse: ResponseModel<GetPromotionModel>{}
    /// <summary>
    /// 返回数据
    /// </summary>
    public class GetPromotionModel
    {
        /// <summary>
        /// 返回集合
        /// </summary>
        public List<GetPromotionItem> Items { get; set; }
    }
    /// <summary>
    /// 返回详细
    /// </summary>
    public class GetPromotionItem
    {
        /// 日期天数【】
        /// </summary>
        public long TimeLong { get; set; }
        /// <summary>
        /// 展示日期
        /// </summary>
        public DateTime ShowDate { get; set; }
        /// <summary>
        /// 是否有优惠
        /// </summary>
        public bool IsHasPromotion { get; set; }
        /// <summary>
        /// 是否已领取
        /// </summary>
        public bool IsReceive { get; set; }
    }
}
