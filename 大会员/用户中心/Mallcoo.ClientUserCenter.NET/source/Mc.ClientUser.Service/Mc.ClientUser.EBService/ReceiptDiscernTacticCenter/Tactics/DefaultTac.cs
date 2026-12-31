using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.Tactics
{
    public class DefaultTac : ReceiptDiscernTacticSuper
    {
        public override async Task<ResponseModel> Handling()
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
    }
}
