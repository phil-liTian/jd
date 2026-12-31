using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    /// <summary>
    /// 京东开普勒
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="T"></typeparam>
    public abstract class JDCPTBaseService<TEntity, T> : BaseService where T : BaseRequest
    {
        /// <summary>
        /// 京东开普勒商品AccessToken获取
        /// </summary>
        public JDCPTAccessTokenRepository jdCPTAccessTokenRep
        {
            get { return RepositoryContainer.Resolve<JDCPTAccessTokenRepository>(); }
        }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; set; }

        /// <summary>
        /// 接口方法名称
        /// </summary>
        public abstract string APIMethod { get; set; }

        /// <summary>
        /// 是否需要 token
        /// </summary>
        public abstract bool NeedAccessToken { get; set; }

        public async Task<JDCPT_Response<TEntity>> Invoke(T request, long mallId, string searchId = "", ThirdApiType thirdApiType = ThirdApiType.JDCPT)
        {
            JDCPT_Response<TEntity> response = new JDCPT_Response<TEntity>();
            if (!request.InvalidParams())
            {
                response.code = "-1";
                response.apiResult = "参数异常";
                return response;
            }
            if (string.IsNullOrWhiteSpace(searchId)) { searchId = APIMethod; }
            ThirdApiLog log = new ThirdApiLog();
            Stopwatch sw = new Stopwatch();
            string requestJson = string.Empty;
            try
            {
                requestJson = CommonUtil.ToJson(request);
                var token = await GetToken(thirdApiType).ConfigureAwait(false);
                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDCPT(APIMethod, requestJson, NeedAccessToken, token);

                //生成请求url
                var requestUrl = BuildGetUrl(JDCPTUrl, param);
                sw.Start();
                log = ThridApiLogService.GetInstance.GetLog(0, thirdApiType, ApiName, requestUrl, searchId);

                var tuple = await InvokePostAsync<JDCPT_Response<TEntity>>(requestUrl, "", new Dictionary<string, string>(), slic: true).ConfigureAwait(false);
                response = tuple.Item1;
                response.apiResult = tuple.Item2;
                log.Response = tuple.Item2;
                log.Code = response.code;
                log.Desc = "";
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.apiResult = ex.Message;
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.ToString();
                return response;
            }
            finally
            {
                sw.Stop();
                log.Request = requestJson;
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
            return response;
        }

        /// <summary>
        /// 同步调用方法
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="searchId"></param>
        /// <param name="thirdApiType"></param>
        /// <returns></returns>
        public JDCPT_Response<TEntity> InvokeSync(T request, long mallId, string searchId = "", ThirdApiType thirdApiType = ThirdApiType.JDCPT)
        {
            return Invoke(request, mallId, searchId, thirdApiType).ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Token
        /// </summary>
        /// <returns></returns>
        private async Task<string> GetToken(ThirdApiType thirdApiType)
        {
            var token = "";
            if (NeedAccessToken)
            {
                //获取AccessToken
                JDCPTAccessToken accessToken = jdCPTAccessTokenRep.GetAccessToken(thirdApiType);
                token = accessToken.AccessToken;
                //提前15天刷新token
                if (accessToken != null && accessToken.UpdateTime.AddSeconds(Convert.ToInt64(accessToken.Expires_in)).AddDays(-15) <= DateTime.Now)
                {
                    token = await RefreshToken(accessToken.ID, accessToken.AccessToken, accessToken.RefreshToken, thirdApiType).ConfigureAwait(false);
                }
            }
            return token;
        }

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="old_token"></param>
        /// <param name="refresh_token"></param>
        /// <returns></returns>
        public async Task<string> RefreshToken(string Id, string old_token, string refresh_token, ThirdApiType thirdApiType)
        {
            string newToken = old_token;
            ThirdApiLog log = new ThirdApiLog();
            Stopwatch sw = new Stopwatch();
            try
            {
                string appkey = JDCPTApp_key;
                string appSecre = JDCPTApp_Secret;
                //参数替换
                if (thirdApiType == ThirdApiType.JDWorldwide)
                {
                    appkey = JDWorldwideApp_key;
                    appSecre = JDWorldwideApp_Secret; ;
                }
                //获取公共参数param

                SortedDictionary<string, string> param = new SortedDictionary<string, string>();
                param.Add("app_key", appkey);
                param.Add("app_secret", appSecre);
                param.Add("grant_type", "refresh_token");
                param.Add("refresh_token", refresh_token);

                //生成请求url
                var requestUrl = BuildGetUrl("https://open-oauth.jd.com/oauth2/refresh_token", param);
                sw.Start();
                log = ThridApiLogService.GetInstance.GetLog(0, thirdApiType, "刷新Token", requestUrl, Id);
                var tuple = await InvokePostAsync<CPTAccessTokenResponse>(requestUrl, "", new Dictionary<string, string>()).ConfigureAwait(false);
                CPTAccessTokenResponse response = tuple.Item1;
                if (response.code == 0)
                {
                    newToken = response.access_token;//返回最新的token
                    jdCPTAccessTokenRep.UpdateToken(Id, response.access_token, response.refresh_token, response.expires_in);
                }
                else
                {
                    jdCPTAccessTokenRep.UpdateMsg(Id, response.msg);
                }
                log.Response = tuple.Item2;
                log.Code = response.code.ToString();
                log.Desc = response.msg;
            }
            catch (Exception ex)
            {
                jdCPTAccessTokenRep.UpdateMsg(Id, ex.Message.ToString());
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.ToString();
            }
            finally
            {
                sw.Stop();
                log.Request = "";
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

            return newToken;
        }

        private async Task<Tuple<TE, string>> InvokePostAsync<TE>(string requestUrl, string requestJson, Dictionary<string, string> headerDic, bool slic = false)
        where TE : class, new()
        {
            string resStr = string.Empty;
            try
            {
                resStr = await HttpHelper.PostAsync(requestUrl, "", headerDic).ConfigureAwait(false);
                if (typeof(T) == typeof(Dictionary<string, object>))
                {
                    var result = CommonUtil.JsonToDictionary(resStr) as TE;
                    return new Tuple<TE, string>(result, resStr);
                }
                else
                {
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };
                    var resContentSlic = resStr;
                    if (slic)
                    {
                        //移除返回json的第一层级
                        //JavaScriptSerializer s = new JavaScriptSerializer();
                        //Dictionary<string, object> dictionary = (Dictionary<string, object>)s.DeserializeObject(resStr);
                        Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(resStr??"");
                        resContentSlic = "";
                        List<string> list = new List<string>();
                        foreach (var value in dictionary.Values)
                        {
                            list.Add(CommonUtil.ToJson(value));
                        }

                        resContentSlic = list[0];

                    }
                    var result = JsonConvert.DeserializeObject<TE>(resContentSlic, settings) ?? Activator.CreateInstance<TE>();
                    return new Tuple<TE, string>(result, resStr);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

    }
}
