using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadOpenCardTacticCenter
{
    public abstract class BatchUploadOpenCardTacticSuper
    {
        public abstract Task<ResponseModel> Handling();
    }
}
