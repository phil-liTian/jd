using Mc.Consume.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Business.ConsumeTacticCenter
{
    public class ConsumeTacticContext
    {
        ConsumeTacticSuper super;
        public ConsumeTacticContext(int Channel)
        {
            super = ConsumeTacticFactary.HandlerFactory(Channel);
        }
        public async Task<ResponseModel> ConsumeTactic(Mc.ClientUser.Entity.Consumes.Consume consume, ConsumeRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.Handling(consume, request);
            }
            return res;
        }
    }
}
