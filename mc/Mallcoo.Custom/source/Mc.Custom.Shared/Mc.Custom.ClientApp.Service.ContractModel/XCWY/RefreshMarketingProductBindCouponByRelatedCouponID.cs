using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY
{
    public class RefreshMarketingProductBindCouponByRelatedCouponIDRequest : PageRequestModel, ISearchKey
    {
        /// <summary>  
        ///  绑定ID
        /// </summary>    
        public long RelatedCouponID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID},{RelatedCouponID}";
        }
    }
}
