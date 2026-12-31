using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    /// <summary>
    /// 订单计算帮助类
    /// </summary>
    public class OrderCalculateHelper
    {
        /// <summary>
        /// 获取分销金额
        /// </summary>
        /// <param name="totalPrice"></param>
        /// <param name="scale"></param>
        public static decimal GetShareAmount(double totalPrice, double scale)
        {
            decimal amount = ((decimal)totalPrice * (decimal)scale) / 100;
            if (amount < 0)
            {
                amount = 0;
            }

            return amount;
        }
    }
}
