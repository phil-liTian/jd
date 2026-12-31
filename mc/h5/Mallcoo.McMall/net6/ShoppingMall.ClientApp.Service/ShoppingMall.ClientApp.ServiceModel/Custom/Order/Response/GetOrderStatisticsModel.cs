using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order.Response
{
    /// <summary>
    /// 个人中心订单统计数据
    /// </summary>
    public class GetOrderStatisticsModel
    {
        /// <summary>
        /// 待支付
        /// </summary>
        public int UnPay { get; set; }

        /// <summary>
        /// 待发货
        /// </summary>
        public int UnSend { get; set; }

        /// <summary>
        /// 待收货
        /// </summary>
        public int UnReceipt { get; set; }

        /// <summary>
        /// 售后
        /// </summary>
        public int SaleAfter { get; set; }

        /// <summary>
        /// 寄存单数
        /// </summary>
        public int Deposit { get; set; }
    }
}
