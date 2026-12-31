using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 活动列表返回实体
    /// </summary>
    public class GetActivityListModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType PromotionSessionType { get; set; }
        /// <summary>
        /// 商户审核状态
        /// </summary>
        public MerchantReviewStatus MerchantReviewStatus { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 活动状态
        /// </summary>
        public int ActivityStatus { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; } = false;
        /// <summary>
        /// 审核驳货原因
        /// </summary>
        public string RejectRemark { get; set; }

    }
}
