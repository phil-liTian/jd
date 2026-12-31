using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// 小程序C端页面调用API
    /// </summary>
    public class LappController : ApiRouteControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetHomePage(GetPageJsonRequest request)
        {
            var jsonResult = await Mc.Mall.Client.APIClient.GetInstance.GetPageJsonAsync(request);
            return jsonResult;
        }



        /// <summary>
        /// 提供带主题的页面内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetPageThemeJson(GetMallThemeRequest request)
        {
            var jsonResult = await Mc.Mall.Client.APIClient.GetInstance.GetPageThemeJsonAsync(request);
            return jsonResult;
        }
    }
}