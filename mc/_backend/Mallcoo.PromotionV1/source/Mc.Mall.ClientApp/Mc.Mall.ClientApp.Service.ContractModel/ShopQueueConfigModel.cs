using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class ShopQueueConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    public class GetShopQueueConfigRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
    }

    public class GetShopQueueConfigResponse : ResponseModel<ShopQueueConfigModel>
    {

    }
}
