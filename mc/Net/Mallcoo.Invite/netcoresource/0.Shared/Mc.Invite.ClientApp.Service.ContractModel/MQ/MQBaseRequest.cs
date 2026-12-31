using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.MQ
{
    public interface IMQRequestWithMallID
    {
        long GetMallID();
    }
}
