using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    ///员工代下单 校验用户身份
    /// </summary>
    public class CheckStaffIdentityRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 分销侧，代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }

        /// <summary>
        /// 分销码
        /// </summary>
        public string DistributCode { get; set; }
    }
}
