using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 修改领取状态
    /// </summary>
    public class UpdateReceiveStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// VCode
        /// </summary>
        public string vcode { get; set; }
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long cvrID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
    }
}
