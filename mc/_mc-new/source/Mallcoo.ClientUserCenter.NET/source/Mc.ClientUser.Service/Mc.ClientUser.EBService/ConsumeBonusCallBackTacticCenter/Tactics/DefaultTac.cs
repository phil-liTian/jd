using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.EBService.Tactics
{
    public class DefaultTac : ConsumeBonusCallBackTacticSuper
    {
        public override async Task<ResponseModel> Handling(GetConsumeBonusResponse consBonusRes, Mc.ClientUser.Entity.Consumes.Consume consume, bool isover)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
        public override async Task<ResponseModel> PreHandling(Entity.Consumes.Consume consume)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
    }
}
