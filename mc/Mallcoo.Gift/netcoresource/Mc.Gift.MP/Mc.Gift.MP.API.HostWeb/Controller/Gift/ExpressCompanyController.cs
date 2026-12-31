using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.ExpressCompany;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.Gift.MP.Service.Gift;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class ExpressCompanyController : BaseController
    {
        ExpressCompanyService expressCompanyService;
        public ExpressCompanyController(ExpressCompanyService _expressCompanyService) 
        {
            expressCompanyService = _expressCompanyService;
        }


        [HttpPost]
        public async Task<BaseResponse<List<ExpressCompanyModel>>> GetExpressCompanys()
        {
            return await expressCompanyService.GetExpressCompanys();
        }
    }
}
