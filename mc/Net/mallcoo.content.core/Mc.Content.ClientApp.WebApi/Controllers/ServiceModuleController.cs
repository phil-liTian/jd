using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 服务
    /// </summary>
    public class ServiceModuleController : BaseApiController
    {
        private static ServiceModuleService serviceModuleService = new ServiceModuleService();
        /// <summary>
        /// 服务模块列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ServiceModuleListResponse> GetList(ServiceModuleListRequest request)
        {
            //ServiceModuleListRequest request = new ServiceModuleListRequest();
            //request.MallID = mallID;
            var result = new ServiceModuleListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await serviceModuleService.GetList(request);
            return result;
        }

        /// <summary>
        /// 服务模块详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ServiceModuleDetailResponse> GetDetail(ServiceModuleDetailRequest request)
        {
            //ServiceModuleDetailRequest request = new ServiceModuleDetailRequest();
            //request.ID = id;
            var result = new ServiceModuleDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await serviceModuleService.GetDetail(request);
            return result;
        }

        /// <summary>
        /// 根据ID列表查询服务模块
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ServiceModuleListResponse> GetModuleList(GetModuleListRequest request)
        {
            var result = new ServiceModuleListResponse();
            if (request == null || request.IdList == null || !request.IdList.Any())
         {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await serviceModuleService.GetModuleList(request);
            return result;
        }

        /// <summary>
        /// 查询服务模块位置配置数据（按商场ID、楼层ID、公共设施标识、位置标题匹配）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<GetLocationByFacilityResponse> GetLocationByFacility(GetLocationByFacilityRequest request)
        {
            var result = new GetLocationByFacilityResponse();
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await serviceModuleService.GetLocationByFacility(request);
            return result;
        }

    }
}
