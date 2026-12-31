using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销 订货单 记录明细
    /// </summary>
    public enum PurchaseOrderRecordStatusEnum
    {
        /// <summary>
        /// 已扣除
        /// </summary>
        [Description("已扣除")]
        Deducted=10,

        /// <summary>
        /// 部分已退回
        /// </summary>
        [Description("部分已退回")]
        PartRecovery = 15,

        /// <summary>
        /// 已退回
        /// </summary>
        [Description("已退回")]
        Recovery =20,
    }
}
