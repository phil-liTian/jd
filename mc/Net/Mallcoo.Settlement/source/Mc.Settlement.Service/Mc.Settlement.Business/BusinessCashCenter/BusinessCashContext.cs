using Mc.Settlement.Code;
using Mc.Settlement.Entity;
using Mc.Settlement.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business.BusinessCashCenter
{
    public class BusinessCashContext
    {
        private BusinessCashFactary _businessCashFactary;
        public BusinessCashContext(BusinessCashFactary businessCashFactary)
        {
            _businessCashFactary = businessCashFactary;
        }
        public async Task<PreUseResponse> PreTactic(PreUseRequest request)
        {
            var super = _businessCashFactary.HandlerFactory(request.PreType);
            if (super == null)
            {
                return new PreUseResponse
                {
                    Code = SettlementCode.ParamsError.GetValue(),
                    Message = SettlementCode.ParamsError.GetDesc()
                };
            }
            return await super.Pre(request);
        }

        public async Task<ResponseModel> EnsureTactic(EnsureUseRequest request)
        {
            var super = _businessCashFactary.HandlerFactory(request.PreType);
            return await super.Ensure(request);
        }
        public async Task<ResponseModel> CheckTransactionStatus(Occupy_ONS onsmodel)
        {
            var super = _businessCashFactary.HandlerFactory(onsmodel.PreType);
            return await super.CheckTransactionStatus(onsmodel);
        }
        public async Task MallSettlementEnsure(Occupy_ONS onsmodel)
        {
            var super = _businessCashFactary.HandlerFactory(onsmodel.PreType);
            await super.MallSettlementEnsure(onsmodel);
        }
    }
}
