using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 微信修改领取状态
    /// </summary>
    public class WXUpdateReceiveStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// VCode
        /// </summary>
        public string vcode { get; set; }
        /// <summary>
        /// 微信card_id
        /// </summary>
        public string wxCardID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
    }
}
