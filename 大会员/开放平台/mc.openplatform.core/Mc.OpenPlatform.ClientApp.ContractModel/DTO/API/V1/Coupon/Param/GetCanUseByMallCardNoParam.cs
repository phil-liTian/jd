using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过猫酷会员卡号查询可以使用的券接口[入参]
    /// </summary>
    public class GetCanUseByMallCardNoParam : BaseParam_Page
    {
        /// <summary>
        /// 猫酷会员卡号【必填】
        /// </summary>
        public string MallCardNo { get; set; }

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
