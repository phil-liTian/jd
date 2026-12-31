using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Catering.ClientApp.Service.ContractModel
{
    public class OpenVipRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"MallID:{MallID},ShopID:{ShopID},Type:{Type}";
        }
    }
}
