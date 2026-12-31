using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 分期查询结果
    /// </summary>
    public class WithHoldingPlanCalculateResponse
    {
        /// <summary>
        /// 分期内容
        /// </summary>
        public List<PlanBillInfo> PlanBillInfo { get; set; }
    }

    /// <summary>
    /// 分期信息
    /// </summary>
    public class PlanBillInfo
    {
        /// <summary>
        /// 几期
        /// </summary>
        public int PlanNum { get; set; }

        /// <summary>
        /// 费率
        /// </summary>
        public string Rate { get; set; }

        /// <summary>
        /// 总手续费费
        /// </summary>
        public decimal TotalFee { get; set; }

        /// <summary>
        /// 每期手续费
        /// </summary>
        public decimal PlanFee { get; set; }

        /// <summary>
        /// 付款总额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 每期还款
        /// </summary>
        public decimal PerPay { get; set; }

        /// <summary>
        /// 当前期是否可以使用
        /// </summary>
        public bool IsUseOrder { get; set; }
    }
}
