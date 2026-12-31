using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class ShopCateringConfigModel
    {
        public bool HasQueue { get; set; }
        public bool HasBook { get; set; }
        public bool HasOrderDishes { get; set; }
    }

    public class GetShopCateringConfigRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
    }

    public class GetShopCateringConfigResponse : ResponseModel<ShopCateringConfigModel>
    {

    }
}
