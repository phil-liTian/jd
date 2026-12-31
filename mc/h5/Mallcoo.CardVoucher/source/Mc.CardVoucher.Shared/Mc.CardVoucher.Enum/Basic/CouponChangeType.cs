using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券变更类型
    /// </summary>
    [Description("券变更类型")]
    public enum CouponChangeType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 领取|1
        /// </summary>
        [Description("领取")]
        Receive = 1,

        /// <summary>
        /// 核销|2
        /// </summary>
        [Description("核销")]
        Use = 2,

        /// <summary>
        /// 过期|3
        /// </summary>
        [Description("过期")]
        Expire = 3,

        /// <summary>
        /// 撤销核销|4
        /// </summary>
        [Description("撤销核销")]
        CancelVerification = 4,

        /// <summary>
        /// 退券（领取撤销）|5
        /// </summary>
        [Description("退券（领取撤销）")]
        ReturnCoupon = 5,

        /// <summary>
        /// 冻结|6
        /// </summary>
        [Description("冻结")]
        Freezed = 6,

        /// <summary>
        /// 删除|7
        /// </summary>
        [Description("删除")]
        Deleted = 7,

        /// <summary>
        /// 转赠|8
        /// </summary>
        [Description("转赠")]
        Donation = 8,

        /// <summary>
        /// 恢复|9
        /// </summary>
        [Description("恢复")]
        Restore = 9,

        /// <summary>
        /// 合并|10
        /// </summary>
        [Description("合并")]
        Merge = 10,
    }
}
