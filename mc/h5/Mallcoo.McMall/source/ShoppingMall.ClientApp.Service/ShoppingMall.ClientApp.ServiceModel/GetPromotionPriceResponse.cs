using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{

    public class GetPromotionPriceRequest : RequestModel
    {
        public string ExtendIn { get; set; }

        public List<string> VCodes { get; set; }

        public string DiscountList { get; set; }

        /// <summary>
        /// 用户选择的收货地址ID
        /// </summary>
        public long? addrId { get; set; }

    }
}
