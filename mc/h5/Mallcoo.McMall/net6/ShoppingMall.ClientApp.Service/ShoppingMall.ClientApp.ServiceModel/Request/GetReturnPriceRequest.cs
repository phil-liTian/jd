using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取
    /// </summary>
    public class GetReturnPriceRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }    

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; } 

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQty { get; set; }
           
    }
}
