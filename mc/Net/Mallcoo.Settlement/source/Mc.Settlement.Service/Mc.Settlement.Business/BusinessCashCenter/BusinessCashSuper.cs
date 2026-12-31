using Mc.Settlement.Entity;
using Mc.Settlement.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business.BusinessCashCenter
{
    public abstract class BusinessCashSuper
    {
        public abstract Task<PreUseResponse> Pre(PreUseRequest request);
        public abstract Task<ResponseModel> Ensure(EnsureUseRequest request);
        public abstract Task<ResponseModel> CheckTransactionStatus(Occupy_ONS onsmodel);
        public abstract Task MallSettlementEnsure(Occupy_ONS onsmodel);
    }
}
