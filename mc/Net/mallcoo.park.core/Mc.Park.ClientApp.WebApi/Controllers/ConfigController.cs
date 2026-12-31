using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ConfigController : BaseApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOpenIdResponse> GetOpenId(GetOpenIdRequest request)
        {
            GetOpenIdResponse result = new GetOpenIdResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.Code))
            {
                result.Data = "";
                result.Code = -1;
                return result;
            }
            var res = await parkOpenService.GetMCOpenId(request.Code);
            result.Data = res.Item2;
            result.Code = res.Item1;
            return result;
        }


    }
}
