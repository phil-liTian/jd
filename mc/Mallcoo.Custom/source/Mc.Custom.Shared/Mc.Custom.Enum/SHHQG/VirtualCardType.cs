using System.ComponentModel;

namespace Mc.Custom.Enum.SHHQG
{
    /// <summary>
    /// 
    /// </summary>
    public enum VirtualCardType
    {
        /// <summary>
        /// 环球通卡
        /// </summary>
        [Description("环球通卡")]
        GlobeLink = 1,
        /// <summary>
        /// 控股卡
        /// </summary>
        [Description("控股卡")]
        Holding = 2
    }
}
