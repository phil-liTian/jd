using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取订单商品预览接口入参
    /// </summary>
    public class GetOrderPreDataRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 酒窖单ID
        /// </summary>
        public long CellarID { get; set; }
    }
}
