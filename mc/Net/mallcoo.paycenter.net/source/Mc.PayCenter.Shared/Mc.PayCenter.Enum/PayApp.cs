using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付应用
    /// </summary>
    public enum PayApp
    {
        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        Tuan = 1,
        /// <summary>
        /// 团购预发布
        /// </summary>
        [Description("团购预发布")]
        Tuan_preprd = 2,
    }
}
