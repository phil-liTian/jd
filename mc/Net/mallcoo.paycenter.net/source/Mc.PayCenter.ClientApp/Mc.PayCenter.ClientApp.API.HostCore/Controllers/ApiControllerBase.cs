using Mc.Mobile.API.Util.Controllers;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ApiControllerBase : BasicApiController
    {
        public static ResponseModel<T> transform<T>(PayResponse<T> request)
        {
            if (request.Code != 1)
            {
                return new ResponseModel<T>
                {
                    Code = request.Code,
                    Message = request.Message,
                };
            }
            return new ResponseModel<T>
            {
                Code = request.Code,
                Data = request.Data,
                Message = request.Message,
            };
        }
    }
}
