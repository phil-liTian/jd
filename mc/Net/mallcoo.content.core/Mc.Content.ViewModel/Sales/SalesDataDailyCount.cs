using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ViewModel.Sales
{
    public class SalesDataDailyCount
    {
        /// <summary>
        /// （收入）上报日期,唯一索引控制
        /// </summary>
        public DateTime IncomeDate { get; set; }

        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public double IncomeAmount { get; set; }

        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }

        /// <summary>
        /// 商家
        /// </summary>
        public int ReportShopCount { get; set; }
    }
}
