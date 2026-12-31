using System.Collections.Generic;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 发票平台与接口平台的映射
    /// </summary>
    public class DataDict
    {
        /// <summary>
        /// 发票平台与接口平台的映射
        /// </summary>
        public static Dictionary<InvoicePlatform, long> PlatformMapper = new Dictionary<InvoicePlatform, long> {
            {InvoicePlatform.ZS,700 },
            {InvoicePlatform.PT,701 },
            {InvoicePlatform.BW,702 },
            {InvoicePlatform.BWSH,704 },
            {InvoicePlatform.HX,703 },
            {InvoicePlatform.BWJS,705 },
            {InvoicePlatform.BWCloud,706 },
            {InvoicePlatform.ZSUKEY,707 },
            {InvoicePlatform.HXSH,708 },
            {InvoicePlatform.O_ZY,709 },
            {InvoicePlatform.BWCloud_Local,710 },
            {InvoicePlatform.NN_Open,711 },
            {InvoicePlatform.HX_HB,712 },
            {InvoicePlatform.BW_XC,713 },
            {InvoicePlatform.BWBJ,714 },
            {InvoicePlatform.HX51FP,715 },
            {InvoicePlatform.ZSESY,716 },
            {InvoicePlatform.BWCloudV6,717 },
            {InvoicePlatform.BWSHAEI,718 },
            {InvoicePlatform.JDY_XH,719 },
            {InvoicePlatform.SH_GZ,721 },
            {InvoicePlatform.NN_OpenAEI,722 },
            {InvoicePlatform.PTAEI,723 },
            {InvoicePlatform.NSTAEI,724 },
            {InvoicePlatform.PYTAEI,725 },
            {InvoicePlatform.SGJTAEI,726 },
            {InvoicePlatform.LQFZAEI,727 },
            {InvoicePlatform.XTDAEI,728 },
            {InvoicePlatform.GDY,729 },
        };

        /// <summary>
        /// 邮件发送发送者ID
        /// </summary>
        public static readonly string EmailSenderID = "10";
    }
}
