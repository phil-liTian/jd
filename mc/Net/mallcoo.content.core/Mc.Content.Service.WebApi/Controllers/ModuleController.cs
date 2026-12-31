using System.Threading.Tasks;
using Mc.Content.Service.ContractModel.Module.Params;
using Mc.Content.Service.Module;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.Service.HostWeb.Controllers
{
    public class ModuleController : BaseController
    {
        private static ServiceModuleService serviceModuleService = new ServiceModuleService();

        /// <summary>
        /// 获取服务模块列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetModuleListResponse> GetModuleList(GetModuleListRequest request)
        {
            GetModuleListResponse result = new GetModuleListResponse();
            if (request == null)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }

            return await serviceModuleService.GetModuleList(request);
        }
    }
}