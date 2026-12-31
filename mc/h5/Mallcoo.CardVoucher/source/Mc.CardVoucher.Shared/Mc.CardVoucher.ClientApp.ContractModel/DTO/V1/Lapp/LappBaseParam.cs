using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp
{
    /// <summary>
    /// 基础参数
    /// </summary>
    public class LappBaseParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }
    }
}
