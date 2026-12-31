using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 查询获取详细入参
    /// </summary>
    public class GetActInfoRequest : RequestModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
    }
}
