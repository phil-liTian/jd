using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 退单列表分页查询 接口回参
    /// </summary>
    public class GetRefundPageModel
    {
        /// <summary>
        /// 退单列表
        /// </summary>
        public List<OrderRefundModel> OrderRefundList { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 是否开启退款审核（true：开启，false：关闭）
        /// </summary>
        public bool IsRefundAudit { get; set; }
    }
}
