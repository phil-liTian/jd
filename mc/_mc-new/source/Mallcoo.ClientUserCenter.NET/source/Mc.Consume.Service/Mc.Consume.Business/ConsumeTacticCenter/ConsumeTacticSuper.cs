
using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Business.ConsumeTacticCenter
{
    public abstract class ConsumeTacticSuper
    {
        public abstract Task<ResponseModel> Handling(Mc.ClientUser.Entity.Consumes.Consume consume,ConsumeRequest request);
    }
}
