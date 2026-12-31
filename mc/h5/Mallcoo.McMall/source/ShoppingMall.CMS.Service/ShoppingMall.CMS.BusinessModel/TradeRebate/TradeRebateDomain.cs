using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{

    /// <summary>
    /// 订单分佣返回值 - 需要聚合该订单下所有订单明细的分佣信息
    /// </summary>
    public class OrderRebateDomain
    {
        /// <summary>
        /// 分佣明细
        /// </summary>
        public List<RebateDetail> RebateDetailList { get; set; }
    }

    public class RebateDetail
    {
        /// <summary>
        /// 分佣方账号
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 分佣方ID
        /// </summary>
        public string AccountID { get; set; }
        
        /// <summary>
        /// 分佣方金额
        /// </summary>
        public decimal AccountAmount { get; set; }
        
    }
}
