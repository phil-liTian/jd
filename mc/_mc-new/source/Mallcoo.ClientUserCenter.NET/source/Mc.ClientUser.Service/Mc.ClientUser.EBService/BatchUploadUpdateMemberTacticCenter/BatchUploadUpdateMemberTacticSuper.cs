using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadUpdateMemberTacticCenter
{
    public abstract class BatchUploadUpdateMemberTacticSuper
    {
        public abstract Task<ResponseModel> Handling();
    }
}
