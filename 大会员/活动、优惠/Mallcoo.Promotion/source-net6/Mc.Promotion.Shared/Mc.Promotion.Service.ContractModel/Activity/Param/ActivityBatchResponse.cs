using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Activity
{
    public class ActivityBatchResponse : ResponseModel<List<ActivityModel>>
    {
    }

    /// <summary>
    /// 活动/优惠
    /// </summary>
    public class PromotionBatchDZResponse:ResponseModel<List<PromotionBatchModel>>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class PromotionBatchModel
    {
        /// <summary>
        /// 活动/优惠ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 活动/优惠 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 活动/优惠记录状态【-1、删除；0、冻结；1正常；】
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 活动/优惠所属阶段【1、即将开始；2、进行中；3、已结束】
        /// </summary>
        public int Stage { get; set; }

    }

}
