using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过券码获取该券的详细信息
    /// </summary>
    public class GetByVCodeParam : BaseParam
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }
    }
}
