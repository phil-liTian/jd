using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkVer1Controller : BaseApiController
    {
        protected static ParkVer1Service parkVer1Service = new ParkVer1Service();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvokeMethodResponse> InvokeMethod(InvokeMethodRequest request)
        {
            InvokeMethodResponse result = new InvokeMethodResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkVer1Service.InvokeMethod(request.MallID, request.Method, request.RequestParams);
            return result;
        }
    }
}
