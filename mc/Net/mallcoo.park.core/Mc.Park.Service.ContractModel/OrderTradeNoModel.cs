using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class OrderTradeNoModel
    {
    }

    public class OrderTradeNoRequest : RequestModel, ISearchKey
    {
        public string OrderTradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"{OrderTradeNo}";
        }
    }

    public class OrderTradeNoResponse : ResponseModel
    {

    }
}
