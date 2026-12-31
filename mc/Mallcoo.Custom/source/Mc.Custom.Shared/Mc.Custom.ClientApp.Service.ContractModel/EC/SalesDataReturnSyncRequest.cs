using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    public class SalesDataReturnSyncRequest : MQ.MQBaseRequest<PostReturnSaleToMQTaskModel>, ISearchKey
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }
}
