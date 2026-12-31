using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class GetCouponListByMarketingProductIDParam : BaseParam_Index_Page
    {
        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        /// <summary>
        /// 营销产品ID集合
        /// </summary>
        public List<string> MarketingProductIDs { get; set; }


        /// <summary> 
        ///  核销商户主数据编号数组
        /// </summary>  
        public List<string> MainShopIDs { get; set; }
    }
}
