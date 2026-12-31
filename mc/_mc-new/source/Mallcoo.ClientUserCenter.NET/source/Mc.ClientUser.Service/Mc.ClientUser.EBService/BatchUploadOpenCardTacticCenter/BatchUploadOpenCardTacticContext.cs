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

namespace Mc.ClientUser.EBService.BatchUploadOpenCardTacticCenter
{
    public class BatchUploadOpenCardTacticContext
    {
        BatchUploadOpenCardTacticSuper super;

        public BatchUploadOpenCardTacticContext(long mallID)
        {
            super = BatchUploadOpenCardTacticFactory.HandlerFactory(mallID);
        }

        public async Task<ResponseModel> BatchUploadOpenCardTactic()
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
