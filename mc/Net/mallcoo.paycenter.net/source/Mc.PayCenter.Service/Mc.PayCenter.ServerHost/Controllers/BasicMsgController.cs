using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 基础信息相关请求的controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class BasicMsgController: ApiControllerBase
    {

        readonly IBasicMsgService _basicService;
        public BasicMsgController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _basicService = ObjectFactory.GetInstance<IBasicMsgService>(_services);
        }

        /// <summary>
        /// 获取基础数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> GetBasicMessage(GetBasicMessageRequest request)
        {
            return await _basicService.GetBasicMessage(request);
        }
    }
}
