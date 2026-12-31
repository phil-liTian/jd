using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 待处理类型[废弃]
    /// </summary>
    public enum TodoType:int
    {
        /// <summary>
        /// 待审核团购退单
        /// </summary>
        WaitAuditTuan=1,

        /// <summary>
        /// 待审核活动报名
        /// </summary>
        WaitAuditActivitySign = 2,

        /// <summary>
        /// 待审核拍照积分
        /// </summary>
        WaitAuditPhotograph = 3,

        /// <summary>
        /// 新增意见反馈
        /// </summary>
        AddOpinionFeedback = 4,

        /// <summary>
        /// 新增商户评论
        /// </summary>
        AddShopComment = 5,


    }
}
