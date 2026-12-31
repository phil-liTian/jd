using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过手机号码查询可以使用的券接口[入参]
    /// </summary>
    public class GetCanUseByMobileParam : BaseParam_Page
    {
        /// <summary>
        /// 国际电话区号【选填】
        /// </summary>
        public string InternationalMobileCode { get; set; }
        /// <summary>
        /// 手机号码【必填】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 券类型【选填】 
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 猫酷核销商户ID【选填】 【商户核销三选一】
        /// </summary>
        public long McShopID { get; set; }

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
