using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.Custom;
using Mc.OpenPlatform.Service.OAuth;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.Service.WebApi.Controllers
{
    [Route("Custom")]
    public class CustomController: BaseController
    {
        [HttpPost]
        [Route("CouponPutIn")]
        public async Task<ResponseModel<CouponPutResponse>> CouponPutIn(CouponPutInParam request)
        {
            if (request == null || request.MallID <= 0  || string.IsNullOrWhiteSpace(request.APPID) || string.IsNullOrWhiteSpace(request.OperatingName))
            {
                return new ResponseModel<CouponPutResponse>
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
           return await CustomService.GetInstance.CouponPutIn(request);

        }
    }
}
