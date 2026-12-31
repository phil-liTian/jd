using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.DataDict;
using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Exceptions;
using Mc.MPUserIdentity.OAuthService.HostWeb.Models;
using System;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Filters
{
    #region 请求数据验证

    /// <summary>
    /// 请求数据验证
    /// </summary>
    public class RequestDataVerification : ActionFilterAttribute
    {
        #region 初始化

        /// <summary>
        /// 返回数据
        /// </summary>
        public Result result;

        /// <summary>
        /// Web应用表业务逻辑层
        /// </summary>
        public WebApplicationBiz wab;

        /// <summary>
        /// Web应用实体
        /// </summary>
        public WebApplication wa;

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public RequestDataVerification()
        {
            result = new Result();
            wab = new WebApplicationBiz();
        }

        #endregion

        #region 传入参数验证

        /// <summary>
        /// 传入参数验证
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            //判断传入数据是否正确
            if (IsAuthAfferentData(actionContext))
            {
                actionContext.ActionArguments.Add("result", result);
                throw new APICustomException();
            }
        }

        #endregion

        #region 验证传入数据是否正确

        /// <summary>
        /// 验证传入数据是否正确
        /// </summary>
        /// <param name="apip"></param>
        /// <returns></returns>
        public bool IsAuthAfferentData(HttpActionContext actionContext)
        {
            //判断入参是否为DTO对象
            if (!actionContext.ActionArguments.ContainsKey("apip"))
            {
                result.Code = Code.OAuthCodeEnum.ParametersError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.ParametersError)];
                return true;
            }

            APIParameters apip = (APIParameters)actionContext.ActionArguments["apip"];
            result.AppId = apip.AppId;

            if (string.IsNullOrEmpty(apip.AppId))
            {
                result.Code = Code.OAuthCodeEnum.AppIdError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.AppIdError)];
                return true;
            }

            //通过AppId查询Web应用信息
            wa = wab.GetByAppId(apip.AppId);

            //判断Web应用是否存在
            if (wa == null || string.IsNullOrEmpty(wa.PrivateKey))
            {
                result.Code = Code.OAuthCodeEnum.AppIdError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.AppIdError)];
                result.GenerateSignature("");
                return true;
            }

            //验证是否传入时间戳
            if (string.IsNullOrEmpty(apip.TimeStamp))
            {
                result.Code = Code.OAuthCodeEnum.TimeStampError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.TimeStampError)];
                result.GenerateSignature(wa.PrivateKey);
                return true;
            }

            //判断签名字符串是否正确
            if (string.IsNullOrEmpty(apip.Signature) || !Mallcoo.Core.Util.Common.StrToMd5(apip.AppId + apip.TimeStamp + wa.PrivateKey).Equals(apip.Signature))
            {
                result.Code = Code.OAuthCodeEnum.SignatureError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.SignatureError)];
                result.GenerateSignature(wa.PrivateKey);
                return true;
            }

            //把Web应用实体加入字典传给对应的方法
            actionContext.ActionArguments.Add("WA", wa);

            return false;
        }

        #endregion
    }

    #endregion
}