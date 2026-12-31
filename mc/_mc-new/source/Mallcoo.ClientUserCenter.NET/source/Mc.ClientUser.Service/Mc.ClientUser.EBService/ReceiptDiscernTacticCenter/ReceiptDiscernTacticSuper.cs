using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter
{
    public abstract class ReceiptDiscernTacticSuper
    {
        public abstract Task<ResponseModel> Handling();
    }
}
