using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService
{
    public class ConsumeBonusCallBackTacticContext
    {
        ConsumeBonusCallBackTacticSuper super;

        public ConsumeBonusCallBackTacticContext(long mallID, ConsBonusOrigin origin)
        {
            super = ConsumeBonusCallBackTacticFactory.HandlerFactory(mallID, origin);
        }

        public async Task<ResponseModel> CallBackTactic(GetConsumeBonusResponse request, Mc.ClientUser.Entity.Consumes.Consume consume, bool isover)
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.Handling(request, consume, isover);
            }
            return res;
        }
        public async Task<ResponseModel> PreTactic(Mc.ClientUser.Entity.Consumes.Consume consume)
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.PreHandling(consume);
            }
            return res;
        }
    }
}
