using System.ComponentModel;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 卡券类型
    /// </summary>
    [Description("卡券类型")]
    public enum CardVoucherType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 代金券
        /// </summary>
        [Description("代金券")]
        Vouchers = 1,
    }
}
