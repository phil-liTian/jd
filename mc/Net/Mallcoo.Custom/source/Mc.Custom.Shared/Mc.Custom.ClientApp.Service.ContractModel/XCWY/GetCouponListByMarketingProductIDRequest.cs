using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY
{
    public class GetCouponListByMarketingProductIDRequest : PageRequestModel
    {
        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        /// <summary>
        /// 营销产品ID数组
        /// </summary>
        public List<string> MarketingProductIDs { get; set; }


        /// <summary> 
        ///  核销商户主数据编号数组
        /// </summary>  
        public List<string> MainShopIDs { get; set; }
    }


    public class MarketingProductEventEndNoticeRequest : RequestModel, ISearchKey
    {
        /// <summary>  
        ///  SAP活动ID
        /// </summary>    
        public List<string> ProductIDs { get; set; }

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
