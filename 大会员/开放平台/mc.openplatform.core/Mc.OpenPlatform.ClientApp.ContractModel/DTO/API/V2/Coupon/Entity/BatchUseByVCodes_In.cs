using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Coupon
{
    /// <summary>
    /// 批量核销卡券 入参
    /// </summary>
    public class BatchUseByVCodes_In
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
}
