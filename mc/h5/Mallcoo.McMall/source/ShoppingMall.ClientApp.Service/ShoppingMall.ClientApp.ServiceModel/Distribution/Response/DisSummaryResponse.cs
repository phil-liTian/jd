using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution
{ 
    /// <summary>
    /// 用户端分销员收益汇总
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
    }
}
