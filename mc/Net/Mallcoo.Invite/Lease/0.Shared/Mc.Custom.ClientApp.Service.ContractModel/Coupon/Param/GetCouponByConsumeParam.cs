using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    /// <summary>  
    /// /// 通过消费信息查券接口[入参]  
    /// /// </summary> 
    public class GetCouponByConsumeParam : BaseParam_Page
    {
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 本次消费总金额
        /// </summary>
        public double Amount { get; set; }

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
    }
}
