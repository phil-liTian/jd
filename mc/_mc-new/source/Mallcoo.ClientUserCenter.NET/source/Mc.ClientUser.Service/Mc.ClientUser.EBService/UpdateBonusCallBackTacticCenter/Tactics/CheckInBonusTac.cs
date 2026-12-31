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

namespace Mc.ClientUser.EBService.UpdateBonusCallBackTacticCenter.Tactics
{
    public class CheckInBonusTac:UpdateBonusCallBackTacticSuper
    {
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        
        private static CheckinRecordRepo checkinRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRecordRepo>();
            }
        }
        public override async Task<ResponseModel> Handling(string refId)
        {
            ResponseModel res = new ResponseModel();
            long ckeckinID;
            long.TryParse(refId, out ckeckinID);
            await checkinRecordRepo.FindOneAndUpdateAsync(t=>t.CheckInID== ckeckinID, CheckinRecordRepo.Update.Set(t=>t.GiveStatus,1).Set(t=>t.GiveFailMsg,""));
            return res;
        }
    }
}
