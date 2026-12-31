using EmitMapper;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.ExpressCompany;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public  class ExpressCompanyService:BaseService
    {
        private ExpressCompanyRepo expressCompanyRepo;

        public ExpressCompanyService(ExpressCompanyRepo _expressCompanyRepo) {
            expressCompanyRepo = _expressCompanyRepo;
        }
        public async Task<BaseResponse<List<ExpressCompanyModel>>> GetExpressCompanys() {
            var list= await expressCompanyRepo.GetListAsync();
            return new BaseResponse<List<ExpressCompanyModel>>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<ExpressCompany>, List<ExpressCompanyModel>>().Map(list),
            };
        }
    }
}
