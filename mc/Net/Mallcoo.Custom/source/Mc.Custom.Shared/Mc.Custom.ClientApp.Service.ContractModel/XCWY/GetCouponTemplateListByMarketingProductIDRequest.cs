using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY
{
    public class GetCouponTemplateListByMarketingProductIDRequest : RequestModel,ISearchKey
    {
        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        /// <summary>
        /// 营销产品ID数组
        /// </summary>
        public List<string> MarketingProductIDs { get; set; }

        public string GetSearchKey()
        {
            return $"{MainPrjID}";
        }
    }

    public class GetMarketingProductBindListByMainPrjIDRequest : PageRequestModel, ISearchKey
    {
        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        public string GetSearchKey()
        {
            return $"{MainPrjID}";
        }
    }

}
