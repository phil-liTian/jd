using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService
{
    public abstract class ConsumeBonusCallBackTacticSuper
    {
        public abstract Task<ResponseModel> Handling(GetConsumeBonusResponse consBonusRes, Mc.ClientUser.Entity.Consumes.Consume consume, bool isover);

        public abstract Task<ResponseModel> PreHandling(Mc.ClientUser.Entity.Consumes.Consume consume);
    }
}
