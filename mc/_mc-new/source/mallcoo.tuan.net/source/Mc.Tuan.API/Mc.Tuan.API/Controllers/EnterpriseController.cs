using Mc.Mobile.API.Util.Filters;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 企业配置
    /// </summary>
    public class EnterpriseController : BaseApiController
    {

        IEnterpriseService enterpriseService = GlobalAppContext.ServiceProvider.GetRequiredService<IEnterpriseService>();

        /// <summary>
        /// 查询企微配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<QueryEnterpriseConfigResponse>> QueryEnterpriseConfig(QueryEnterpriseConfigRequest request)
        {
            return await enterpriseService.QueryEnterpriseConfig(request); 
        }
    }
}
