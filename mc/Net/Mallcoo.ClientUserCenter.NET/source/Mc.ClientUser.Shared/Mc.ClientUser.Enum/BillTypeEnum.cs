using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 小票类型枚举
    /// </summary>
    public enum BillTypeEnum
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 支付渠道账单
        /// </summary>
        [Description("支付渠道账单")]
        Receipt = 1,
        /// <summary>
        /// 点菜单
        /// </summary>
        [Description("点菜单")]
        FoodMenu = 2,
        /// <summary>
        /// 发票
        /// </summary>
        [Description("发票")]
        Invoice = 3,
        /// <summary>
        /// 非票据
        /// </summary>
        [Description("非票据")]
        NotBill = 4,
        /// <summary>
        /// 结账单
        /// </summary>
        [Description("结账单")]
        Statement = 5,

        /// <summary>
        /// 客用单
        /// </summary>
        [Description("客用单")]
        CustomerOrder = 6,
        /// <summary>
        /// 签购单
        /// </summary>
        [Description("签购单")]
        Salesslip = 7,
        /// <summary>
        /// 消费清单
        /// </summary>
        [Description("消费清单")]
        ConsumptionList = 8,
        /// <summary>
        /// 预结单
        /// </summary>
        [Description("预结单")]
        Prestatement = 9,
        /// <summary>
        /// 手写收据
        /// </summary>
        [Description("手写收据")]
        HandWriting = 10,
        /// <summary>
        /// 结账单
        /// </summary>
        [Description("其他")]
        Other = 20,
    }
}
