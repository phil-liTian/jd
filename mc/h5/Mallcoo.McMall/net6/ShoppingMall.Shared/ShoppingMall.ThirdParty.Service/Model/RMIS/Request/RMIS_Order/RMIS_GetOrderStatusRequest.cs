using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Order
{
    /// <summary>
    /// 获取订单状态接口入参
    /// </summary>
    public class RMIS_GetOrderStatusRequest: BaseRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string id { get; set; }
    }

   
}
