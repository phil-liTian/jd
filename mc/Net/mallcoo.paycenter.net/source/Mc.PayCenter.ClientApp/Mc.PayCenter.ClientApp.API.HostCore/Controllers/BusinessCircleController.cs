using Mc.Mobile.API.Util.Filters;
using Mc.PayCenter.Client;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 商圈相关
    /// </summary>
    public class BusinessCircleController : ApiControllerBase
    {
        private readonly PayApplication _app;

        public BusinessCircleController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _app= ObjectFactory.GetInstance<PayApplication>(_services);
        }

        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request)
        {
            request.UserId = UID;
            var result = await BusinessCircleService.Instance.BusinessCircleEntranceAsync(request);
            return transform(result);
        }
    }
}
