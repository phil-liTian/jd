using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadMemberTagTacticCenter
{
    public abstract class BatchUploadMemberTagTacticSuper
    {
        public abstract Task<ResponseModel> Handling();
    }
}
