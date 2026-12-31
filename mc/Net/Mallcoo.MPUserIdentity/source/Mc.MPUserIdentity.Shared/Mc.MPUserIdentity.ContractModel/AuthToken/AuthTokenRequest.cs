using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.AuthToken
{
    public class AuthTokenRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public string Ticket
        {
            get; set;
        }
    }
}
