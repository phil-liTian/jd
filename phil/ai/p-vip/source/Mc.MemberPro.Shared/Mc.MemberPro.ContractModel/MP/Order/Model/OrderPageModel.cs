using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Order
{
    /// <summary>
    /// 订单列表分页Model 接口回参
    /// </summary>
    public class OrderPageModel
    {
        /// <summary>
        /// 订单集合
        /// </summary>
        public List<OrderModel> OrderList { get; set; }


        /// <summary>
        /// 订单总数量
        /// </summary>
        public long TotalCount { get; set; }
    }
}
