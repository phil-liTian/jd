using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ClientApp.ContractModel.DTO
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
