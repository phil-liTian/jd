using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.PushMessageCallBackTacticCenter
{
    public abstract class PushMessageCallBackTacticSuper
    {
        public abstract Task<ResponseModel> Handling(Mc.ClientUser.Entity.Task.EventBusTask ebTask);
    }
}
