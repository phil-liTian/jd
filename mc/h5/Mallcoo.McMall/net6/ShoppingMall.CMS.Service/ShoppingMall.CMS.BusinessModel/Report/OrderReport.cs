using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单统计概况
    /// </summary>
    public class OrderReport
    {
        /// <summary>
        /// 下单比数
        /// </summary>
        public int OrderCount { get; set; }

        /// <summary>
        /// 下单人数
        /// </summary>
        public int OrderUIDCount { get; set; }


        /// <summary>
        /// 下单人数
        /// </summary>
        public decimal OrderTotalPrice { get; set; }


        /// <summary>
        /// 付款比数
        /// </summary>
        public int OrderPayCount { get; set; }

        /// <summary>
        /// 付款人数
        /// </summary>
        public int OrderPayUIDCount { get; set; }


        /// <summary>
        /// 付款人数
        /// </summary>
        public decimal OrderPayTotalPrice { get; set; }


        public double Percent
        {
            get
            {
                return Math.Round(((float)OrderPayCount / (float)OrderCount) * 100, 2);
            }
        }
    }
}
