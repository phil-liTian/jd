using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 修改微信审核状态接口参数
    /// </summary>
    public class UpdateWXCheckStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 微信CardID
        /// </summary>
        public string wxCardID { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public CheckState wxCheckState { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
    }
}
