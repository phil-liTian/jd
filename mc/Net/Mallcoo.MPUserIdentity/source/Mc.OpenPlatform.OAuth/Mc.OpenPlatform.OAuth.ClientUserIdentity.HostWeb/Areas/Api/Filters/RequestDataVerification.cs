using Mc.MPUserIdentity.Business.OAuth;
using Mc.OpenPlatform.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Exceptions;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Models;
using Mc.Shared.Tools.DataConvertHandler;
using Mc.Shared.Tools.String;
using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Collections.Generic;
using Raven.Serializer;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Filters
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
        public Result<string> result;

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
            result = new Result<string>();
            wab = new WebApplicationBiz();
        }

        private static IDataSerializer iSerializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);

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
                if (wa != null)
                {
                    //actionContext.ActionArguments.Add("result", EncryptAndDecryption.DesEncrypt(iSerializer.Serialize(result), wa.PrivateKey));
                    actionContext.ActionArguments.Add("result", EncryptAndDecryption.DesEncrypt2(Newtonsoft.Json.JsonConvert.SerializeObject(result), wa.PrivateKey));
                }
                else
                {
                    //这里不加密的原因是AppId都没有拿到，就没有办法查询出私钥从而无法加密
                    actionContext.ActionArguments.Add("result", result);
                }

                throw new APICustomException();
            }
        }

        #endregion

        #region 验证传入数据是否正确

        /// <summary>
        /// 验证传入数据是否正确
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        public bool IsAuthAfferentData(HttpActionContext actionContext)
        {
            //AppId
            string AppId = string.Empty;

            //try
            //{
            //    //取得AppId
            //    //AppId = string.Join("", actionContext.Request.Headers.GetValues("AppId"));
            //}
            //catch (Exception)
            //{
            //    result.SetCodeAndMessge(OAuthCodeEnum.AppIdError);
            //    return true;
            //}

            //取得AppId
            AppId = actionContext.Request.RequestUri.ParseQueryString().Get("AppId");
            if (string.IsNullOrWhiteSpace(AppId))
            {
                result.SetCodeAndMessge(OAuthCodeEnum.AppIdError);
                return true;
            }

            //通过AppId查询Web应用信息
            wa = wab.GetByAppId(AppId, 2);

            //判断Web应用是否存在
            if (wa == null || string.IsNullOrEmpty(wa.PrivateKey))
            {
                result.SetCodeAndMessge(OAuthCodeEnum.AppIdError);
                return true;
            }

            //获取对方传入的二进制数据流
            //var data = actionContext.Request.Content.ReadAsByteArrayAsync().Result;
            var data = actionContext.Request.Content.ReadAsStringAsync().Result;
            try
            {
                //解密传入的数据
                //data = EncryptAndDecryption.DesDecrypt(data, wa.PrivateKey);
                data = EncryptAndDecryption.DesDecrypt2(data, wa.PrivateKey);
            }
            catch (Exception)
            {
                result.SetCodeAndMessge(OAuthCodeEnum.DecryptError);
                return true;
            }

            //把Web应用实体存入HttpContext
            System.Web.HttpContext.Current.Items.Add("__WA", wa);
            //把解密后的数据存入HttpContext
            System.Web.HttpContext.Current.Items.Add("__Data", data);

            return false;
        }

        #endregion
    }

    #endregion
}