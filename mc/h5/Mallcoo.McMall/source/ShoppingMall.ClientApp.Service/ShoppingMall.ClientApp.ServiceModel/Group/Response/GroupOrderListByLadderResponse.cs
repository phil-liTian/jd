using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团阶梯订单表
    /// </summary>
    public class GroupOrderListByLadderResponse
    {
        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 拼团阶梯ID
        /// </summary>
        public long GALadderID { get; set; }

        /// <summary>
        /// 总订单数量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 拼团订单列表
        /// </summary>
        public List<GroupOrderSModel> GroupOrders { get; set; }
    }
}
