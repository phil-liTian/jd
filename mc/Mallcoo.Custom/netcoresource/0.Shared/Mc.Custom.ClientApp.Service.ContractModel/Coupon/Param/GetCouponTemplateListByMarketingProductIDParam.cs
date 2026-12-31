using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class GetCouponTemplateListByMarketingProductIDParam: BaseParam
    {
        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        /// <summary>
        /// 营销产品ID集合
        /// </summary>
        public List<string> MarketingProductIDs { get; set; }
    }
}
