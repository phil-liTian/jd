using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 商圈相关能力
    /// </summary>
    [Route("[controller]/[action]")]
    public class BusinessCircleController : ApiControllerBase
    {
        /// <summary>
        /// offlineService
        /// </summary>
        private IBusinessCircleService businessCircleService;

        public BusinessCircleController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            businessCircleService = ObjectFactory.GetInstance<IBusinessCircleService>(_services);
        }



        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request)
        {
            return await businessCircleService.Entrance(request);
        }
    }
}
