using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团订单汇总，用于商品详情页面
    /// </summary>
    public class GroupOrderSummaryResponse
    {
        /// <summary>
        /// 总拼单人数
        /// </summary>
        public long TotalJoined { get; set; }

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 拼团阶梯列表
        /// </summary>
        public List<GroupLadderSModel> GroupLadderList { get; set; }
    }
}
