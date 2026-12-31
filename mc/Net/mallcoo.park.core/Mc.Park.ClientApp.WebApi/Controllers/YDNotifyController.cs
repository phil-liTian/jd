using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Controllers;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 中国移动通知
    /// </summary>
    [Route("api/changyouPoint")]
    public class YDNotifyController : BaseApiController
    {
        static YDBonusService ydBonusService = new YDBonusService();

        /// <summary>
        /// 通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("sendCoupon")]
        [YDParamCheck]
        [HttpPost]
        public async Task<YiDongResponseModel> SendCoupon(YDBonusNotifyResquest request)
        {
            YiDongResponseModel result = new YiDongResponseModel();
            result = await ydBonusService.SendCoupon(request);
            return result;
        }
    }
}
