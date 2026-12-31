using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderTradeReport
    {
        /// <summary>
        /// 日期 
        /// </summary>
        public List<string> Dates { get; set; }

        /// <summary>
        /// 下单笔数
        /// </summary>
        public List<int> Orders { get; set; }

        /// <summary>
        /// 支付笔数
        /// </summary>
        public List<int> PayOrders { get; set; }

        /// <summary>
        /// 百分比
        /// </summary>
        public List<double> Percents { get; set; }

        /// <summary>
        /// 付款金额
        /// </summary>
        public List<decimal> Amounts { get; set; }

        /// <summary>
        /// 下单金额 所有状态的
        /// </summary>
        public List<decimal> OrderAmounts { get; set; }

        public OrderTradeReport()
        {
            this.Dates = new List<string>();
            this.Orders = new List<int>();
            this.PayOrders = new List<int>();
            this.Percents = new List<double>();
            this.Amounts = new List<decimal>();
            this.OrderAmounts = new List<decimal>();
        }
    }
}
