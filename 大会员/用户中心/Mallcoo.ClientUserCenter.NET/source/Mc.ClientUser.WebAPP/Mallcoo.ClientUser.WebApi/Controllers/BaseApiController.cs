using Mc.ClientUser.API.HostCore.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Route("[controller]/v-sg/[action]")]
    [SanitizeHtmlFilter]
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
        

        ///// <summary>
        ///// 用户Token
        ///// </summary>
        //public string UserToken { get; set; }

        ///// <summary>
        ///// 项目类型
        ///// </summary>
        //public long? ProjectType { get; set; }

        ///// <summary>
        ///// 用户ID
        ///// </summary>
        //public long UID
        //{
        //    get
        //    {
        //        return HttpContextData.GetUID(Request);
        //    }
        //}

        ///// <summary>
        ///// 需要用户登录
        ///// </summary>
        ///// <returns></returns>
        //public static ResponseModel UserTokenError()
        //{
        //    ResponseModel result = new ResponseModel();
        //    result.Code = CodeEnum.UserTokenError.GetValue();
        //    result.Message = CodeEnum.UserTokenError.GetDesc();

        //    return result;
        //}

        //#region 未知异常
        ///// <summary>
        ///// 未知异常
        ///// </summary>
        ///// <returns></returns>
        //public static ResponseModel Error(Exception ex = null)
        //{
        //    ResponseModel result = new ResponseModel();
        //    result.Code = CodeEnum.Error.GetValue();
        //    result.Message = ex != null ? ex.Message : "未知异常";
        //    return result;
        //}
        //#endregion
    }
}