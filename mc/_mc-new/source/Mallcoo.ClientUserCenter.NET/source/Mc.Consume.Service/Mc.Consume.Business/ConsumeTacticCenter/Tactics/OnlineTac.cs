using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Code;
using Mc.ClientUser.Repository;
using MongoDB.Repository;

namespace Mc.Consume.Business.ConsumeTacticCenter
{
    public class OnlineTac : ConsumeTacticSuper
    {
        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        public override async Task<ResponseModel> Handling(Mc.ClientUser.Entity.Consumes.Consume consume, ConsumeRequest request)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
    }
}
