using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel
{
    /// <summary>
    /// 查询活动列表入参
    /// </summary>
    public class GetActivityListRequest : PageBaseRequestModel
    {
        /// <summary>
        /// 关键字查询
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 活动类型
        /// </summary>
        public PromotionSessionType? PromotionSessionType { get; set; }
        /// <summary>
        /// 活动类型一
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 活动类型二
        /// </summary>
        public long SubCategoryID { get; set; }
        /// <summary>
        /// 商户审核状态
        /// </summary>
        public MerchantReviewStatus? MerchantReviewStatus { get; set; }

    }
}
