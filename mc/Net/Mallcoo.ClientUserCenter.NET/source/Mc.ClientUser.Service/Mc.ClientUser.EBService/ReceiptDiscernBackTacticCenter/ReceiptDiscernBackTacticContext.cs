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

namespace Mc.ClientUser.EBService.ReceiptDiscernBackTacticCenter
{
    public class ReceiptDiscernBackTacticContext
    {
        ReceiptDiscernBackTacticSuper super;

        public ReceiptDiscernBackTacticContext(long mallID)
        {
            super = ReceiptDiscernBackTacticFactory.HandlerFactory(mallID);
        }

        public async Task<ResponseModel> ReceiptDiscernBackTactic()
        {
            ResponseModel res = new ResponseModel();
            if (super != null)
            {
                res = await super.Handling();
            }
            return res;
        }
    }
}
