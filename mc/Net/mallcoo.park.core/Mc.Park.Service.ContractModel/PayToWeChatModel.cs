using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class PayToWeChatModel
    {
        public string PayUrl { get; set; }
    }

    public class GetPayToWeChatRequest : RequestModel, ISearchKey
    {
        public long OrderID { get; set; }

        public string NotifyUrl { get; set; }

        public string PageUrl { get; set; }

        public string GetSearchKey()
        {
            return $"{OrderID}";
        }
    }

    public class GetPayToWeChatResponse : ResponseModel<PayToWeChatModel>
    {

    }
}
