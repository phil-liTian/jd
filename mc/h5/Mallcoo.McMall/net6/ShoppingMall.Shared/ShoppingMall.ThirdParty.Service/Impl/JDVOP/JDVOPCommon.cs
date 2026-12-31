using Jd.Api;
using Jd.Api.Request;
using Jd.Api.Response;
using Jd.Api.Util;
using Newtonsoft.Json.Linq;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Repository;
using ShoppingMall.ThirdParty.Service.ThridLog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP
{
    /// <summary>
    /// jd vop 对接工具类
    /// </summary>
    public class JDVOPCommon
    {
        /// <summary>
        /// 第三方账户配置
        /// </summary>
        private static ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();


        private static readonly Stopwatch sw = new Stopwatch();

        private static WebUtils webUtils = new WebUtils();

        private static readonly Lazy<DefaultJdClient> clientInstance = new(() =>
        {
            var _client = new DefaultJdClient(JDVOPConfig.ServerUrl, JDVOPConfig.AppKey, JDVOPConfig.AppSecret);
            _client.SetTimeout(5000);
            return _client;
        });
        private static DefaultJdClient client => clientInstance.Value;

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="searchId"></param>
        /// <param name="openResultName"></param>
        /// <returns></returns>
        public static JDVOPRpcResult<TModel> Execute<T, TModel>(JdRequestBase<T> request, long mallId, string searchId = "", string openResultName = "openRpcResult")
            where T : JdResponse
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.JDVOP, request.ApiName, JDVOPConfig.ServerUrl, searchId);
            log.Request = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            sw.Restart();

            JDVOPRpcResult<TModel> response = null;
            try
            {
                //IJdClient client = new DefaultJdClient(JDVOPConfig.ServerUrl, JDVOPConfig.AppKey, JDVOPConfig.AppSecret);
                T rawResponse = client.Execute<T>(request, thirdSecretKeyRep.GetToken(ThirdApiType.JDVOP), DateTime.Now.ToLocalTime());

                log.Response = Newtonsoft.Json.JsonConvert.SerializeObject(rawResponse);
                log.IsError = rawResponse.IsError;
                log.Code = rawResponse.ErrCode;
                log.Desc = rawResponse.ErrMsg;

                if (rawResponse.IsError)
                {
                    return new JDVOPRpcResult<TModel>() { ResultCode = rawResponse.ErrCode, ResultMessage = rawResponse.ErrMsg };
                }
                //测试记录，先一直接口反序列化报错，需要确认反序列化报错位置
                if (string.IsNullOrWhiteSpace(log.Desc))
                {
                    log.Desc = log.Response;
                }

                //rawResponse.Json 不一定有值（比如“批量查询商品售卖价”接口，很神奇）
                return ((JObject)Newtonsoft.Json.JsonConvert.DeserializeObject(rawResponse.Body)).Children().First().First().SelectToken(openResultName).ToObject<JDVOPRpcResult<TModel>>();
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message;

                response = new JDVOPRpcResult<TModel>() { ResultCode = "-1", ResultMessage = ex.Message };
            }
            finally
            {
                sw.Stop();
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

            return response;
        }


        /// <summary>
        /// 授权执行
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static AccessTokenModel OAuth(string url, string method, string searchId = "")
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.JDVOP, method, url, searchId);
            log.Request = url;
            sw.Restart();

            AccessTokenModel model = null;
            try
            {
                string resultJson = webUtils.DoGet(url, null);
                model = Newtonsoft.Json.JsonConvert.DeserializeObject<AccessTokenModel>(resultJson);

                log.Response = resultJson;
                log.IsError = !model.IsSuccess;
                log.Code = model.Code;
                log.Desc = model.Msg;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message;
            }
            finally
            {
                sw.Stop();
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

            return model;
        }


        #region 生成认证url
        /// <summary>
        /// 登录密码加密
        /// </summary>
        /// <returns></returns>
        private static string PasswordToEncrypt()
        {
            //1. MD5加密
            string md5Str = BaseService.EncryptMD5(JDVOPConfig.Password).ToLower();

            //2. RSA 私钥加密
            byte[] rst = RsaEncryptUtil.EncryptByPrivateKey(md5Str, JDVOPConfig.RSAPrivateKey);

            //3. 做 base64 转换
            string base64Str = Convert.ToBase64String(rst);

            //4. 做 urlencoding 编码
            string urlEncodeStr = System.Web.HttpUtility.UrlEncode(base64Str);

            return urlEncodeStr;
        }


        /// <summary>
        /// 获取认证完成url
        /// </summary>
        /// <returns></returns>
        public static string GetAuthorizeForVopUrl()
        {
            string userName = System.Web.HttpUtility.UrlEncode(JDVOPConfig.UserName);
            string password = PasswordToEncrypt();
            string redirectUrl = System.Web.HttpUtility.UrlEncode(JDVOPConstant.AUTHORIZE_FOR_VOP_REDIRECT_URL);

            string url = $"{JDVOPConstant.AUTHORIZE_URL}authorizeForVOP?app_key={JDVOPConfig.AppKey}" +
                $"&response_type=code&redirect_uri={redirectUrl}&username={userName}&password={password}&scope=snsapi_base";

            return url;
        }
        #endregion
    }
}
