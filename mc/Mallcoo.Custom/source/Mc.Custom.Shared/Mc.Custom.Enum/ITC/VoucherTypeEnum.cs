using System.ComponentModel;

namespace Mc.Custom.Enum.ITC
{
    /// <summary>
    /// 凭证类型
    /// </summary>
    public enum VoucherTypeEnum
    {
        /// <summary>
        /// 发票
        /// </summary>
        [Description("发票")]
        Invoice = 1,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 2
    }
}
