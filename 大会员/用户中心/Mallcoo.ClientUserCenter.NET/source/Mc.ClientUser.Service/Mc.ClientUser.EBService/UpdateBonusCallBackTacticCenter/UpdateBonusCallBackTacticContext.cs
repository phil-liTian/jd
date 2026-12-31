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

namespace Mc.ClientUser.EBService.UpdateBonusCallBackTacticCenter
{
    public class UpdateBonusCallBackTacticContext
    {
        UpdateBonusCallBackTacticSuper super;

        public UpdateBonusCallBackTacticContext(long mallID,int bonusType)
        {
            super = UpdateBonusCallBackTacticFactory.HandlerFactory(mallID, bonusType);
        }

        public async Task<ResponseModel> CallBackTactic(string refId)
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.Handling(refId);
            }
            return res;
        }
    }
}
