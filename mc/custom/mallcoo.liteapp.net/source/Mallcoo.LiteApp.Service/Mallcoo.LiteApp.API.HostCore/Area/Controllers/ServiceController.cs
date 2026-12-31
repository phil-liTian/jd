using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    /// <summary>
    /// 对外提供一些简单服务
    /// </summary>
    [Route("[controller]/[action]")]
    public class ServiceController : ApiControllerBase
    {
        private static CommonService commonService = new CommonService();

        /// <summary>
        /// 解密一些文件接口数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<DecryptWeChatDataResponse>> DecryptWeChatData(DecryptWeChatDataRequest request)
        {
            return await commonService.DecryptWeChatData(request);
        }
    }
}
