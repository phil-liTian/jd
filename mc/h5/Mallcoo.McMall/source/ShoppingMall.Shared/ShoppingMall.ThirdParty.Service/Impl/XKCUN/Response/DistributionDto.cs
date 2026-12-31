using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 分销相关信息
    /// </summary>
    public class DistributionDto
    {
        /// <summary>
        /// 供货价格
        /// </summary>
        public decimal supply_price { get; set; }

        /// <summary>
        /// 当前商品是否可以分销1可以分销2不能分销
        /// </summary>
        public int is_distribution_under { get; set; }
    }
}
