using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    /// <summary>
    /// 分销信息总览入参
    /// </summary>
    public class DisSummaryRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID 
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 分销员类型 （1|商场 2|商户 3|用户）
        /// </summary>
        public DistributerType DistributerType { get; set; }
    }

    /// <summary>
    /// 分销信息总览出参
    /// </summary>
    public class DisSummaryResponse
    {
        /// <summary>
        /// 实际收入
        /// </summary>
        public decimal RealIncome { get; set; }

        /// <summary>
        /// 待结算收入
        /// </summary>
        public decimal UnSettledIncome { get; set; }

        /// <summary>
        /// 当月分销订单数
        /// </summary>
        public long MonthDisOrders { get; set; }

        /// <summary>
        /// 今日分销收益
        /// </summary>
        public decimal TodayIncome { get; set; }

        /// <summary>
        /// 今日分销订单数
        /// </summary>
        public long TodayDisOrders { get; set; }

        /// <summary>
        /// 今日分销客户
        /// </summary>
        public long TodayCusmter { get; set; }

        /// <summary>
        /// 分销员码
        /// </summary>
        public string DistributerNo { get; set; }

        public DisSummaryResponse()
        {
        }

    }
}
