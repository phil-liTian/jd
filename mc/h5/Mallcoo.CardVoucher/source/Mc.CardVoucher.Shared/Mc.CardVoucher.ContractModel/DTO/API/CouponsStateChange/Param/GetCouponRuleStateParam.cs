using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// 
    /// </summary>
    public class GetCouponRuleStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

    }
}
