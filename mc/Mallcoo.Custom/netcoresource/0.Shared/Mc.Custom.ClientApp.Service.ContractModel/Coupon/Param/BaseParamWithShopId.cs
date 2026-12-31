using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class BaseParamWithShopId : BaseParamWithVirfy
    {
        /// <summary>  
        /// /// 猫酷核销商户ID【选填】 【商户核销三选一】   
        /// /// </summary>    
        public long McShopID { get; set; }
        /// <summary> 
        /// /// CRM商户编号【选填】 【商户核销三选一】    
        /// /// </summary>   
        public string CrmShopID { get; set; }
        /// <summary> 
        /// /// 开发者商户编号【选填】 【商户核销三选一】  
        /// /// </summary>  
        public string DevShopID { get; set; }

        /// <summary>
        /// 参数验证
        /// </summary>
        public override bool Verify()
        {
            if (base.Verify() == true)
            {
                if (McShopID == 0 && string.IsNullOrWhiteSpace(CrmShopID) && string.IsNullOrWhiteSpace(DevShopID))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
    }
}
