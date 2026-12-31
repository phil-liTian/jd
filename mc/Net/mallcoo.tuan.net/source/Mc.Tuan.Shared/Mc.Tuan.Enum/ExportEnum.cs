using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    public enum ExportEnum
    {
        [Description("未知")]
        None =0,
        [Description("团购订单")]
        Order=1,
        [Description("团购退单")]
        RefundOrder =2,
        [Description("拼单")]
        GroupOrder = 3,
        /// <summary>
        /// 企微配置
        /// </summary>
        [Description("企微配置")]
        EnterpriseConfig = 4,
        /// <summary>
        /// 分账明细
        /// </summary>
        [Description("分账明细")]
        TuanShareDetail = 5,
        /// <summary>
        /// 团购列表
        /// </summary>
        [Description("团购列表")]
        TuanList = 6,
        /// <summary>
        /// 团购子订单列表
        /// </summary>
        [Description("团购子订单列表")]
        OrderItem = 7,
    }
}
