using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取业态与商户信息【C端接口】
    /// </summary>
    public class GetShopAndCommercialType_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long cvrID { get; set; }
       
    }
}
