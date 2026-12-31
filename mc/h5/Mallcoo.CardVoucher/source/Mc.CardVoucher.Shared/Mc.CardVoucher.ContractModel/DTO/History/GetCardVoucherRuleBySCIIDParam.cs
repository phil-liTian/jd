using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 通过发券ID查询券模板信息参数
    /// </summary>
    public class GetCardVoucherRuleBySCIIDParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string SCIID { get; set; }

        /// <summary>
        /// 发券渠道 1：猫管家 2：小票二维码
        /// </summary>
        public int Type { get; set; }
    }
}
