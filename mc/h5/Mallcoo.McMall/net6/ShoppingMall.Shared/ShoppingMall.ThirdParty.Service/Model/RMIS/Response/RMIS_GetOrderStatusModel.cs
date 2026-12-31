using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response
{

    /// <summary>
    /// 获取订单状态
    /// </summary>
    public class RMIS_GetOrderStatusModel
    {
        /// <summary>
        /// 单据类型 订单&&退单
        /// </summary>
        public string billType { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 单据状态  参数[网上订单处理状态对应关系 ] 0：未处理 1：已确认 2：已出库 3：已签收 4：已取消 5：已拒收 6：备货中 7：已至自提点
        /// </summary>
        public string cStatus { get; set; }
    }
}
