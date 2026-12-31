using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class WxAccessTokenRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class WxAccessTokenResponse : ResponseModel<string>
    {

    }
}
