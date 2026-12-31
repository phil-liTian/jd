using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.Mall.Code;
using Mc.MultiMedia.Upload.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class GlobalExceptionAttribute : ActionFilterAttribute, IActionFilter
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                if (context.Exception is FormatException)
                {
                    context.Result = new OkObjectResult(CustomResponse(-1, context.Exception.Message));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }
                else if (context.Exception is UserRiskControlException)
                {
                    UserRiskControlException exception = (UserRiskControlException)context.Exception;

                    context.Result = new OkObjectResult(UserRiskControlResponse(exception.InterceptCode, exception.ServiceMobile,exception.OpenID,exception.SignID));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }
                else if (context.Exception is TDIdentifyException)
                {
                    TDIdentifyException exception = (TDIdentifyException)context.Exception;

                    context.Result = new OkObjectResult(TDIdentifyResponse(exception.Score, exception.Result, exception.OpenID, exception.SignID));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }
                else if (context.Exception is EncryptException)
                {
                    EncryptException exception = (EncryptException)context.Exception;

                    context.Result = new OkObjectResult(CustomResponse(-1,exception.Msg));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }
                else if (context.Exception is RiskCenterException)
                {
                    RiskCenterException exception = (RiskCenterException)context.Exception;

                    context.Result = new OkObjectResult(CustomRiskCenterResponse(exception));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }

            }
            base.OnActionExecuted(context);
        }

        public static ResponseModel CustomResponse(int code, string message)
        {
            ResponseModel result = new ResponseModel();
            result.Code = code;
            result.Message = string.IsNullOrEmpty(message)?"系统异常":message;

            return result;
        }

        public static ResponseModel<UserResikControlCModel> UserRiskControlResponse(int interceptCode, string serviceMobile, string openId, string signid)
        {
            ResponseModel<UserResikControlCModel> result = new ResponseModel<UserResikControlCModel>();
            result.Code = -1;
            result.Message = "您使用的手机号存在风险,请前往客服台寻找工作人员处理";
            if (interceptCode == 20 || interceptCode == 30)
            {
                if (string.IsNullOrEmpty(serviceMobile) == false)
                {
                    result.Message = "您使用的手机号存在风险, 请前往客服台寻找工作人员处理（客服电话：" + serviceMobile + "）";
                }
                else 
                {
                    result.Message = "您使用的手机号存在风险,请前往客服台寻找工作人员处理";
                }
            }
            else if (interceptCode == 31)
            {
                if (string.IsNullOrEmpty(serviceMobile) == false)
                {
                    result.Message = "您使用的手机号存在风险, 请从小程序中登录并使用（客服电话：" + serviceMobile + "）";
                }
                else
                {
                    result.Message = "您使用的手机号存在风险,请前往客服台寻找工作人员处理";
                }
            }

            UserResikControlCModel cModel = new UserResikControlCModel();
            cModel.InterceptCode = interceptCode;
            cModel.ServiceMobile = serviceMobile;
            cModel.OpenID = openId;
            cModel.SignID = signid;

            result.Data = cModel;
            return result;
        }

        public static ResponseModel<TDIdentifyCModel> TDIdentifyResponse(int score, string result, string openId, string signid)
        {
            ResponseModel<TDIdentifyCModel> response = new ResponseModel<TDIdentifyCModel>();
            response.Code = -1;
            response.Message = "账号存在风险，请前往客服台寻求帮助";
            

            TDIdentifyCModel cModel = new TDIdentifyCModel();
            cModel.Score = score;
            cModel.Result = result;
            cModel.OpenID = openId;
            cModel.SignID = signid;

            response.Data = cModel;
            return response;
        }

        public static ResponseModel<RiskCheckDto> CustomRiskCenterResponse(RiskCenterException exception)
        {
            ResponseModel<RiskCheckDto> result = new ResponseModel<RiskCheckDto>();
            result.Code = exception.Code;
            result.Message = exception.Message;
            result.Data = exception.RiskCheckDto;

            return result;
        }
    }

    public class UserResikControlCModel
    {
        public int InterceptCode { get; set; }

        public string ServiceMobile { get; set; }

        public string OpenID { get; set; }

        public string SignID { get; set; }
    }

    public class TDIdentifyCModel
    {
        public int Score { get; set; }

        public string Result { get; set; }

        public string OpenID { get; set; }

        public string SignID { get; set; }
    }

}