using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 修改发券领取状态
    /// </summary>
    public class UpdateSendCouponReceiveStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string ID { get; set; }
    }
}
