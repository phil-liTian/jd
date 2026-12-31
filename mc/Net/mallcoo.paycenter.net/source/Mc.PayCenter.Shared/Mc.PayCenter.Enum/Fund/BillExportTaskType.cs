using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 账单导出任务类型
    /// </summary>
    public enum BillExportTaskType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 交易账单导出
        /// </summary>
        [Description("交易账单")]
        TradeBill = 1,
        /// <summary>
        /// 商户资金账单
        /// </summary>
        [Description("商户资金账单")]
        MerchantFundFlowBill = 2,
        /// <summary>
        /// 资金账单
        /// </summary>
        [Description("资金账单")]
        FundFlowBill = 3,
        /// <summary>
        ///微信商圈手续费
        /// </summary>
        [Description("手续费")]
        WbcCharge = 4,
        /// <summary>
        ///资金出境账单
        /// </summary>
        [Description("资金出境账单")]
        FundOverSeaBill = 5,
    }
}
