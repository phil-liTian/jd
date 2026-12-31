using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分账记录明细类型
    /// </summary>
    public enum RebateRecordType
    {
        /// <summary>
        /// 分账|1
        /// </summary>
        [Description("分账")]
        Rebate = 1,
        /// <summary>
        /// 分账退回|2
        /// </summary>
        [Description("分账退回")]
        RebateReturn = 2,
        
    }

    public enum TRReturnStatus
    {
        /// <summary>
        /// 申请|1
        /// </summary>
        [Description("申请")]
        Apply = 1,

        /// <summary>
        /// 退还成功|2
        /// </summary>
        [Description("退还成功")]
        Returned = 2,

        /// <summary>
        /// 退还失败|3
        /// </summary>
        [Description("退还失败")]
        ReturnFailed = 3,

    }
}
