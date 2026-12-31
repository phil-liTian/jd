using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel.CustomPage;
using Mc.Custom.ClientApp.Service.CustomPage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class CustomPageController : BaseApiController
    {
        Lazy<CustomPageService> customPageService => new Lazy<CustomPageService>();

        [HttpPost]
        public async Task<CustomPageDataResponse> GetDataByPageName(CustomPageDataRequest request)
        {
            var entity = await customPageService.Value.GetAsync(request.MallId, request.Name);
            if (entity == null)
            {
                return new CustomPageDataResponse() { Code = 0, Message = "未配置" };
            }
            else
            {
                return new CustomPageDataResponse() { Data = JsonConvert.DeserializeObject(entity.Data) };
            }
        }

        [HttpPost]
        public async Task<CustomPageDataResponse> CSHJParkFusionPage(CSHJParkFusionPageRequest request)
        {
            var entity = await customPageService.Value.GetAsync(request.MallId, request.Name);
            if (entity == null)
            {
                return new CustomPageDataResponse() { Code = 0, Message = "未配置" };
            }
            else
            {
                return new CustomPageDataResponse() { Data = JsonConvert.DeserializeObject(entity.Data) };
            }
        }
    }
}