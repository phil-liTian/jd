using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using Mc.ClientUser.Code;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using MongoDB.Bson;

namespace Mc.ClientUser.EBService.PushMessageCallBackTacticCenter.Tactics
{
    public class DefaultTac: PushMessageCallBackTacticSuper
    {
        public override async Task<ResponseModel> Handling(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
    }
}
