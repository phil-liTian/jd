using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 确定跑道协议
    /// </summary>
    public class ConfirmRunwayAgreementRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long AgreementID { get; set; }
    }
}
