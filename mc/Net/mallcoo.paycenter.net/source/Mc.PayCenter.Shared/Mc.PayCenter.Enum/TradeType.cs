using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    public enum TradeType
    {
        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部")]
        All =-1,
        /// <summary>
        /// 收入
        /// </summary>
        [Description("收款")]
        Income = 1,
        /// <summary>
        /// 支出
        /// </summary>
        [Description("退款")]
        Payment = 2,
    }
}
