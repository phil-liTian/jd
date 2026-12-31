using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 设备类型
    /// </summary>
    public enum DeviceTypeEnum
    {
        /// <summary>
        /// 税控服务器
        /// </summary>
        [Description("税控服务器")]
        TaxControlServer = 0,
        /// <summary>
        /// 税控盘
        /// </summary>
        [Description("税控盘")]
        TaxControlPanel = 1,
        /// <summary>
        /// 凯盈盒子
        /// </summary>
        [Description("凯盈盒子")]
        KaiyingBox = 3,
        /// <summary>
        /// 税务ukey
        /// </summary>
        [Description("税务ukey")]
        Taxukey = 5
    }
}
