using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.ClientApp.WebSite.Areas.API.Controllers
{
    [ApiController]
    [Route("API/[controller]/[action]")]
    public class ApiControllerBase: BasicApiController
    {

        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static Mc.Mobile.API.Util.Models.ResponseModel Error(Exception ex = null)
        {
            Mc.Mobile.API.Util.Models.ResponseModel result = new Mc.Mobile.API.Util.Models.ResponseModel();
            result.Code = -1;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }

    }
}
