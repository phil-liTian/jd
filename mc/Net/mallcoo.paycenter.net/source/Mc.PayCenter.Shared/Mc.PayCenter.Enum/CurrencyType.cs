using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 币种
    /// </summary>
    public enum CurrencyType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///人民币
        /// </summary>
        [Description("人民币")]
        CNY =1,
        /// <summary>
        /// 美元
        /// </summary>
        [Description("美元")]
        USD = 2,

        /// <summary>
        /// 港币
        /// </summary>
        [Description("港币")]
        HKD = 3,
        /// <summary>
        ///欧元
        /// </summary>
        [Description("欧元")]
        EUR = 4,
        /// <summary>
        /// 英镑
        /// </summary>
        [Description("英镑")]
        GBP = 5,

        /// <summary>
        /// 加元
        /// </summary>
        [Description("加元")]
        CAD = 6,
        /// <summary>
        /// 澳元
        /// </summary>
        [Description("澳元")]
        AUD = 7,

        /// <summary>
        /// 新加坡元
        /// </summary>
        [Description("新加坡元")]
        SGD = 8,
        /// <summary>
        /// 日元
        /// </summary>
        [Description("日元")]
        JPY = 9,
    }
}
