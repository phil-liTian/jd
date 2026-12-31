using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 线下汇款状态
    /// </summary>
    public enum RemitStatusEnum
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None=0,

        /// <summary>
        /// 待打款
        /// </summary>
        [Description("待打款")]
        UpPay=1,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        UnAudit =100,

        /// <summary>
        /// 确认打款 -汇款完成
        /// </summary>
        [Description("确认打款")]
        Completed =110
    }
}
