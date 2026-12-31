using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.Client
{
    /// <summary>
    /// 接口路径
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 测试
        /// </summary>
        internal const string Test = "test/f5";
        /// <summary>
        /// 活动优惠分类列表
        /// </summary>
        internal const string GetCategoryList = "PromotionCategory/GetList";
        /// <summary>
        /// 活动优惠列表
        /// </summary>
        internal const string GetList = "Promotion/GetList";
        /// <summary>
        /// 活动优惠列表
        /// </summary>
        internal const string GetListWithTotal = "Promotion/GetListWithTotal";
        /// <summary>
        /// 活动优惠详情
        /// </summary>
        internal const string Get = "Promotion/Get";

        /// <summary>
        /// 活动优惠列表
        /// </summary>
        internal const string GetActList = "Promotion/GetActList";

        /// <summary>
        /// 活动ID批量查询接口
        /// </summary>
        internal const string GetActivityBatchByIDList = "Activity/GetActivityBatchByIDList";
        /// <summary>
        /// 优惠ID批量查询接口
        /// </summary>
        internal const string GetPromotionBatchByIDList = "Promotion/GetPromotionBatchByIDList";

        /// <summary>
        /// 查询订单详情
        /// </summary>
        internal const string GetOrderByOrderNo = "Activity/GetOrderByOrderNo";
    }
}
