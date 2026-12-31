using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    public class CheckOrderForReturnRequest: RequestModel
    {

        public long OrderId { get; set; }

        public long OrderDetailId { get; set; }
    }
}
