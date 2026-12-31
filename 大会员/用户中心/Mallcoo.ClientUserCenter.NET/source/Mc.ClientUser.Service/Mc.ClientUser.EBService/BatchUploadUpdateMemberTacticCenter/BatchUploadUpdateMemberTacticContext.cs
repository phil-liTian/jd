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

namespace Mc.ClientUser.EBService.BatchUploadUpdateMemberTacticCenter
{
    public class BatchUploadUpdateMemberTacticContext
    {
        BatchUploadUpdateMemberTacticSuper super;

        public BatchUploadUpdateMemberTacticContext(long mallID)
        {
            super = BatchUploadUpdateMemberTacticFactory.HandlerFactory(mallID);
        }

        public async Task<ResponseModel> BatchUploadUpdateMemberTactic()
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
