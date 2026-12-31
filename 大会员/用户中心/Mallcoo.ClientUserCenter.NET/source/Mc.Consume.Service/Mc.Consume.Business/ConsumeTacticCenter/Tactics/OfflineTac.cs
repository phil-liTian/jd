using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Consume.Service.ContractModel;

namespace Mc.Consume.Business.ConsumeTacticCenter
{
    public class OfflineTac : ConsumeTacticSuper
    {
        public override Task<ResponseModel> Handling(Mc.ClientUser.Entity.Consumes.Consume consume, ConsumeRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
