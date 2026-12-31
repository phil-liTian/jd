using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券使用状态
    /// </summary>
    [Description("券使用状态")]
    public enum UseCouponState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 已使用|1
        /// </summary>
        [Description("已使用")]
        Used = 1,

        /// <summary>
        /// 已过期|2
        /// </summary>
        [Description("已过期")]
        Expire = 2,

        /// <summary>
        /// 未使用|3
        /// </summary>
        [Description("未使用")]
        Normal = 3,

        /// <summary>
        /// 转赠|4
        /// </summary>
        [Description("转赠")]
        Donation = 4,

        /// <summary>
        /// 领取撤销（券作废）|5
        /// </summary>
        [Description("已作废")]
        GroupbuyCancel = 5,

        /// <summary>
        /// 废弃|6(发券时选择必须全部成功才能成功，但是有部分失败。成功的那部分状态就变为废弃啦)
        /// </summary>
        [Description("废弃")]
        Abandoned = 6,
    }
}
