using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Activity
{
    public class GetActivityBatchByIDRequest : RequestModel
    {
        /// <summary>
        /// 活动ID列表
        /// </summary>
        public List<long> ActivityIDList { get; set; }
        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? GroupID { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GetBatchByIDListRequest:RequestModel
    {
        /// <summary>
        /// 活动优惠列表
        /// </summary>
        public List<long> PromotionIDList { get; set; }
        /// <summary>
        /// 查询类型【1、活动；2、优惠；】
        /// </summary>
        public PromotionUsedForType? UsedForType { get; set; } = PromotionUsedForType.Promotion;

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? GroupID { get; set; }
    }
}
