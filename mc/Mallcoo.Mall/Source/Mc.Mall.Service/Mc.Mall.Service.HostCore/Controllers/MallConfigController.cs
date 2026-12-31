using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class MallConfigController : BaseApiController
    {
        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        [HttpPost]
        public Task<GetMallConfigResponse> GetMallConfig(GetMallConfigRequest request)
        {
            return MallConfigService.GetMallConfig(request);
        }

        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetInterMobileCodeResponse> GetInterMobileCode(GetInterMobileCodeRequest request)
        {
            return MallConfigService.GetInterMobileCode(request);
        }
    }
}
