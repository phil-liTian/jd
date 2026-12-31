using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 员工代下单-定制单提交
    /// </summary>
    public class StaffSubmitRequest:DistributeRequest
    {
        /// <summary>
        /// 订货定制单号
        /// </summary>
        public string CustomNbr { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 分销用户Code(YOD系统)
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 电商交易订单ID
        /// </summary>
        public long TradeID { get; set; }
    }
}
