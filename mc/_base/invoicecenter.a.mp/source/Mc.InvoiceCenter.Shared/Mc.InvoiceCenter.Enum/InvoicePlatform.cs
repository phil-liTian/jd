using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 开票平台
    /// </summary>
    public enum InvoicePlatform
    {
        /// <summary>
        /// 中税
        /// </summary>
        [Description("中税")]
        ZS = 1,
        /// <summary>
        /// 票通
        /// </summary>
        [Description("票通")]
        PT = 2,
        /// <summary>
        /// 百旺（沪友）
        /// </summary>
        [Description("百旺（沪友）")]
        BW = 3,
        /// <summary>
        /// 诺诺（通用版）
        /// </summary>
        [Description("诺诺（通用版）")]
        HX = 4,
        /// <summary>
        /// 百旺（上海）
        /// </summary>
        [Description("百旺（上海）")]
        BWSH = 5,
        /// <summary>
        /// 百旺（江苏）
        /// </summary>
        [Description("百旺（江苏）")]
        BWJS = 6,
        /// <summary>
        /// 百望云平台（3.0版）
        /// </summary>
        [Description("百望云平台(3.0版)")]
        BWCloud = 7,
        /// <summary>
        /// 中税UKEY
        /// </summary>
        [Description("中税UKEY")]
        ZSUKEY = 8,
        /// <summary>
        /// 航信（上海）
        /// </summary>
        [Description("航信（上海）")]
        HXSH = 9,
        /// <summary>
        /// 卓越（O+）
        /// </summary>
        [Description("卓越（O+）")]
        O_ZY = 10,
        /// <summary>
        /// 百望云（本地销项）
        /// </summary>
        [Description("百望云（本地销项）")]
        BWCloud_Local = 11,

        /// <summary>
        /// 诺诺（开放平台）
        /// </summary>
        [Description("诺诺（开放平台）")]
        NN_Open = 12,

        /// <summary>
        /// 航信（湖北）
        /// </summary>
        [Description("航信（湖北）")]
        HX_HB = 13,

        /// <summary>
        /// 百旺（新城）
        /// </summary>
        [Description("百旺（新城）")]
        BW_XC = 14,

        /// <summary>
        /// 百旺（北京）
        /// </summary>
        [Description("百旺（北京）")]
        BWBJ = 15,

        /// <summary>
        /// 航信（51发票）
        /// </summary>
        [Description("航信（51发票）")]
        HX51FP = 16,

        /// <summary>
        /// 招商E税云
        /// </summary>
        [Description("招商E税云")]
        ZSESY = 17,

        /// <summary>
        /// 百望云平台（6.0版）
        /// </summary>
        [Description("百望云平台(6.0版)")]
        BWCloudV6 = 18,

        /// <summary>
        /// 百旺（上海）全电票
        /// </summary>
        [Description("百旺（上海）全电票")]
        BWSHAEI = 19,

        /// <summary>
        /// 金蝶云（星瀚）
        /// </summary>
        [Description("金蝶云（星瀚）")]
        JDY_XH = 20,

        /// <summary>
        /// 税航电子发票
        /// </summary>
        [Description("税航全电票")]
        SH_GZ = 21,
        /// <summary>
        /// 诺诺（开放平台）全电票
        /// </summary>
        [Description("诺诺（开放平台）全电票")]
        NN_OpenAEI = 22,
        /// <summary>
        /// 票通全电票
        /// </summary>
        [Description("票通全电票")]
        PTAEI = 23,

        /// <summary>
        /// 诺税通全电票
        /// </summary>
        [Description("诺税通全电票")]
        NSTAEI = 24,

        /// <summary>
        /// 票易通全电票
        /// </summary>
        [Description("票易通全电票")]
        PYTAEI = 25,

        /// <summary>
        /// 上港集团全电票
        /// </summary>
        [Description("上港集团全电票")]
        SGJTAEI = 26,

        /// <summary>
        /// 乐企辅助(薪王)全电票
        /// </summary>
        [Description("乐企辅助(薪王)全电票")]
        LQFZAEI = 27,

        /// <summary>
        /// 新天地全电票
        /// </summary>
        [Description("新天地全电票")]
        XTDAEI = 28,

        /// <summary>
        /// 高灯云开放平台
        /// </summary>
        [Description("高灯云全电票")]
        GDY = 29,
    }
    /// <summary>
    /// 百旺（上海）税控类型
    /// </summary>
    public enum BWSHTaxControlType
    {
        /// <summary>
        /// 税控服务器托管
        /// </summary>
        [Description("税控服务器托管")]
        SkfwqTg = 1,
        /// <summary>
        /// 税控盘托管
        /// </summary>
        [Description("税控盘托管")]
        SkpTg = 2,
        /// <summary>
        /// 税控盘企业本地部署
        /// </summary>
        [Description("税控盘企业本地部署")]
        SkpBdBs = 3,
    }
}
