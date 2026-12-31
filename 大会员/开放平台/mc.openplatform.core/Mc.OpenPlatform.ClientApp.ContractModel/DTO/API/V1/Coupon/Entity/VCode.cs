using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 第三方券码
    /// </summary>
    public class VCode
    {
        public string Code { get; set; }
    }

    /// <summary>
    /// 失败的第三方券码
    /// </summary>
    public class FailVCode
    {
        public VCode VCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }
    }
}
