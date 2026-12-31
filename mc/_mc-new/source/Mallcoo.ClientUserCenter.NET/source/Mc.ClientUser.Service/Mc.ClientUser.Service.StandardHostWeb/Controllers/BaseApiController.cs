using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        //[DataMember(Name = "PT")]
        public long ProjectType { get; set; }

        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel UserTokenError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.UserTokenError.GetValue();
            result.Message = CodeEnum.UserTokenError.GetDesc();

            return result;
        }
        /// <summary>
        /// 商场熔断升级钟
        /// </summary>
        /// <returns></returns>
        public static ResponseModel BlowMallError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.BlowMallError.GetValue();
            result.Message = CodeEnum.BlowMallError.GetDesc();

            return result;
        }

        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = (int)CodeEnum.Error;
            result.Message = ex != null ? ex.Message + ex.StackTrace + (ex.InnerException != null ? ex.InnerException.StackTrace : "") : "未知异常";
            return result;
        }
        #endregion


    }
}

