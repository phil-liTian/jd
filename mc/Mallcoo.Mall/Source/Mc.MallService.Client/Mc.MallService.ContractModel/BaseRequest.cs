using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel
{
    public class BaseRequest: Raven.Rpc.IContractModel.RequestModel
    {
        public BaseRequest()
        {
            Header = new Raven.Rpc.IContractModel.Header();
        }
    }
}
