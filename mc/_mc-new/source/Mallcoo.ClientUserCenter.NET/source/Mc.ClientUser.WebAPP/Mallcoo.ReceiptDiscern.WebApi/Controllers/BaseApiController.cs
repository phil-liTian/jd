using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class BaseApiController : Mc.Mobile.API.Util.Controllers.BasicApiController
    {

        protected Mc.ClientUser.Service.ContractModel.ResponseModel<T> Success<T>(T data,int Code=1, string msg="请求成功!")
        {
            Mc.ClientUser.Service.ContractModel.ResponseModel<T> response = new Mc.ClientUser.Service.ContractModel.ResponseModel<T>();
            response.Code = Code;
            response.Message = msg;
            response.Data = data;
            return response;
        }
        protected Mc.ClientUser.Service.ContractModel.ResponseModel<T> Errors<T>(string msg,T data, int Code = -1)
        {
            Mc.ClientUser.Service.ContractModel.ResponseModel<T> response = new Mc.ClientUser.Service.ContractModel.ResponseModel<T>();
            response.Code = Code;
            response.Message = msg;
            response.Data = data;
            return response;
        }
        protected Mc.ClientUser.Service.ContractModel.ResponseModel Errors(string msg, int Code = -1)
        {
            Mc.ClientUser.Service.ContractModel.ResponseModel response = new Mc.ClientUser.Service.ContractModel.ResponseModel();
            response.Code = Code;
            response.Message = msg;
            return response;
        }
       
    }
}