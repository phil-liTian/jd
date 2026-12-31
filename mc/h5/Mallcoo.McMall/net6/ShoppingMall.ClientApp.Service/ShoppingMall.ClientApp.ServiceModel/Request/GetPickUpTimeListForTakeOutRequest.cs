using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    public class GetPickUpTimeListForTakeOutRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 配送方式 仅0|自提  10|堂食 11|及时送
        /// </summary>
        public TransportFormType TransportForm { get; set; } = TransportFormType.JustInTime;
    }
}
