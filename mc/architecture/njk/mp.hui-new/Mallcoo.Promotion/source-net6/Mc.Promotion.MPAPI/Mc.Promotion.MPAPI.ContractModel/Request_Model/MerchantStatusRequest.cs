using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 状态修改
    /// </summary>
    public class MerchantStatusRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

    }
}
