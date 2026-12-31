using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel;
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ApiRouteControllerBase : BasicApiController
    {

        /// <summary>
        /// 模型装换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        protected ResponseModel<T> ModelConvert<T>(APIResponse<T> response)
        {
            if (response == null)
            {
                return null;
            }

            ResponseModel<T> result = new ResponseModel<T>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }
    }
}
