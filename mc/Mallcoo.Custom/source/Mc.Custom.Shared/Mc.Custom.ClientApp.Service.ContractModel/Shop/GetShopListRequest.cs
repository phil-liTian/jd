using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    public class GetShopListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Keyword { get; set; }
        public int Count { get; set; } = 5;
    }
}
