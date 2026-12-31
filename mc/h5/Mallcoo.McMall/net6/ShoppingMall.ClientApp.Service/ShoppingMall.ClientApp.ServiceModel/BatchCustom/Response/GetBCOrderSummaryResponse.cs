using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.SModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 获取批量定制-定制汇总信息接口 回参
    /// </summary>
    public class GetBCOrderSummaryResponse
    {
        /// <summary>
        /// 批量下单编号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 批量下单总额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 批量下单总数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 订单总数
        /// </summary>
        public int OrderCount { get; set; }

    }
}
