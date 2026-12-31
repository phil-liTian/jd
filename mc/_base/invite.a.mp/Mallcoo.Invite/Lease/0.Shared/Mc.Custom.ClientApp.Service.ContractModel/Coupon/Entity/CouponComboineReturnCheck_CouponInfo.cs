using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity
{
    /// <summary>  
    /// 券信息 - 退单退券检查接口[实体]
    /// </summary> 
    public class CouponComboineReturnCheck_CouponInfo
    {
        /// <summary> 
        /// 券ID        
        /// </summary>  
        public long CouponID { get; set; }

        /// <summary>   
        /// 券标题(名称) 
        /// </summary>    
        public string CouponName { get; set; }
        /// <summary>   
        /// 券副标题    
        /// </summary>   
        public string CouponSubtitle { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>  
        /// 卡券类型 
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>   
        /// 券码      
        /// </summary>  
        public string VCode { get; set; }

        /// <summary>  
        /// 核销时间  
        /// </summary> 
        public DateTime OperatorTime { get; set; }

        /// <summary> 
        /// 减免金额【代金券专用】 
        /// </summary>     
        public double ReduceMoney { get; set; }

        /// <summary>   
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】  
        /// </summary>     
        public double Deductible { get; set; }
    }
}
