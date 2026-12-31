using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 券信息
    /// </summary>
    public class CouponCardVoucherRuleSearchParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

       
        /// <summary>
        /// 参与商家ID集合（核销商户）
        /// </summary>
        public List<long> JoinShopIDList { get; set; }
    }
}
