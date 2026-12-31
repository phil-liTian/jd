using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Promotion
{
    public class GetPromotionBatchByIDRequest : RequestModel
    {
        /// <summary>
        /// 活动ID列表
        /// </summary>
        public List<long> PromotionIDList { get; set; }
        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? GroupID { get; set; }
    }
}
