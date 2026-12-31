using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券核销检查接口[入参]
    /// </summary>
    public class CheckByVCodeParam : BaseParam
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 猫酷核销商户ID【选填】 【商户核销三选一】
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// CRM商户编号【选填】 【商户核销三选一】
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号【选填】 【商户核销三选一】
        /// </summary>
        public string DevShopID { get; set; }
    }
}
