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

namespace Mc.ClientUser.EBService.PushMessageCallBackTacticCenter
{
    public class PushMessageCallBackTacticContext
    {
        PushMessageCallBackTacticSuper super;

        public PushMessageCallBackTacticContext(long mallID,int messageType)
        {
            super = PushMessageCallBackTacticFactory.HandlerFactory(mallID, messageType);
        }

        public async Task<ResponseModel> CallBackTactic(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.Handling(ebTask);
            }
            return res;
        }
    }
}
