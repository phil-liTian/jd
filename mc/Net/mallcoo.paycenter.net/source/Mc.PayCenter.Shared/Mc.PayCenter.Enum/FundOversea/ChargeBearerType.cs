using System.ComponentModel;

namespace Mc.PayCenter.Enum.FundOversea
{
    /// <summary>
    /// 手续费承担方类型
    /// </summary>
    public enum ChargeBearerType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("None")]
        None = 0,


        /// <summary>
        ///本商户号
        /// </summary>
        [Description("本商户号")]
        Shop = 1,
        /// <summary>
        /// 服务商
        /// </summary>
        [Description("服务商")]
        Service = 2,
    }
}
