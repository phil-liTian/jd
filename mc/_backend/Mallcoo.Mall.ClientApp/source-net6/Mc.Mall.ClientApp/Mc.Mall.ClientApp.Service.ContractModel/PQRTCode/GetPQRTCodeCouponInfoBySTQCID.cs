using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询小票二维码发券信息入参
    /// </summary>
    public class GetPQRTCodeCouponInfoBySTQCID : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string STQCID { get; set; }
    }
}
