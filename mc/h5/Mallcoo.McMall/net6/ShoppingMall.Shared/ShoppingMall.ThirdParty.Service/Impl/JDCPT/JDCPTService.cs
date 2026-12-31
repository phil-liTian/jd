using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT;
using ShoppingMall.ThirdParty.Service.Model.JD.JDSendCheck;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Web;

namespace ShoppingMall.ThirdParty.Service.Impl.JD
{
    /// <summary>
    /// 京东开普勒接口服务
    /// </summary>
    public class JDCPTService : BaseService
    {
        #region GetInstance

        private static Lazy<JDCPTService> _instance = new Lazy<JDCPTService>(() => new JDCPTService());
        public static JDCPTService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public JDCPTService()
        {
        }
        #endregion

        #region init
        /// <summary>
        /// 京东开普勒商品AccessToken获取
        /// </summary>
        public JDCPTAccessTokenRepository JDCPTAccessTokenRepository
        {
            get { return RepositoryContainer.Resolve<JDCPTAccessTokenRepository>(); }
        }

        #region 仓储初始化

        /// <summary>
        /// 第三方日志 仓储
        /// </summary>
        public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long> { }
        ThirdPartyApiLogRepository ThirdPartyApiLogRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyApiLogRepository>(); }
        }
        #endregion

        #endregion

        /// <summary>
        /// 调用JD开普勒接口1
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public JDCPTResponse<T> InvokeJDCPTAPI<T>(BaseRequest request, string JDCPTAPIMethod,bool isSpecfiedJson=false,bool needAccessToken=false) where T : class, new()
        {
            JDCPTResponse<T> response = new JDCPTResponse<T>();

            if (!request.InvalidParams())
            {
                response.code = "-1";
                response.apiResult = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                var requestJson = CommonUtil.ToJson(request);

                #region 获取或刷新token

                var token = "";
                if (needAccessToken)
                {
                    //获取AccessToken
                    JDCPTAccessToken accessToken = JDCPTAccessTokenRepository.GetAccessToken(ThirdApiType.JDCPT);
                    token = accessToken.AccessToken;
                    //提前15天刷新token
                    if (accessToken != null && accessToken.UpdateTime.AddSeconds(Convert.ToInt64(accessToken.Expires_in)).AddDays(-15)<=DateTime.Now)
                    {
                        token = RefreshToken(accessToken.ID, accessToken.AccessToken,accessToken.RefreshToken);
                    }
                }

                #endregion

                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDCPT(JDCPTAPIMethod, requestJson, needAccessToken, token);

                //生成请求url
                var resultUrl = BuildGetUrl(JDCPTUrl, param);


                response = Common.CommonUtil.PostRequestWithHeader<JDCPTResponse<T>>(resultUrl, new Dictionary<string, string>(), requestJson, out result,slic:true);
                response.apiResult = result;


                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDdApi + JDCPTAPIMethod,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.apiResult = ex.Message;
                return response;
            }
            return response;

        }

        /// <summary>
        ///  调用JD开普勒接口1
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDCPTAPIMethod"></param>
        /// <param name="isSpecfiedJson"></param>
        /// <param name="needAccessToken"></param>
        /// <returns></returns>
        public JDCPTResponse2<T> InvokeJDCPTAPI2<T>(BaseRequest request, string JDCPTAPIMethod, bool isSpecfiedJson = false, bool needAccessToken = false) where T : class, new()
        {
            JDCPTResponse2<T> response = new JDCPTResponse2<T>();

            if (!request.InvalidParams())
            {
                response.code = "-1";
                response.apiResult = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                var requestJson = CommonUtil.ToJson(request);

                #region 获取或刷新token

                var token = "";
                if (needAccessToken)
                {
                    //获取AccessToken
                    JDCPTAccessToken accessToken = JDCPTAccessTokenRepository.GetAccessToken(ThirdApiType.JDCPT);
                    token = accessToken.AccessToken;
                    //提前15天刷新token
                    if (accessToken != null && accessToken.UpdateTime.AddSeconds(Convert.ToInt64(accessToken.Expires_in)) <= DateTime.Now.AddDays(-15))
                    {
                        token = RefreshToken(accessToken.ID, accessToken.AccessToken, accessToken.RefreshToken);
                    }
                }

                #endregion

                //获取公共参数param
                SortedDictionary<string, string> param = GetCommonParamsJDCPT(JDCPTAPIMethod, requestJson, needAccessToken, token);

                //生成请求url
                var resultUrl = BuildGetUrl(JDCPTUrl, param);


                response = Common.CommonUtil.PostRequestWithHeader<JDCPTResponse2<T>>(resultUrl, new Dictionary<string, string>(), requestJson, out result, slic: true);
                response.apiResult = result;

                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = JDdApi + JDCPTAPIMethod,
                    RequestInfo = CommonUtil.ToJson(request),
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogRep.Insert(thirdLogModel);
                #endregion
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.apiResult = ex.Message;
                return response;
            }
            return response;

        }

        /// <summary>
        /// 刷新AccessToken,需要对外提供接口调用刷新
        /// </summary>
        /// <param name="refresh_token"></param>
        /// <returns></returns>
        public string RefreshToken(string Id,string old_token, string refresh_token)
        {
            string newToken = old_token;

            string result = string.Empty;

            try
            {
                //获取公共参数param
                SortedDictionary<string, string> param = new SortedDictionary<string, string>();
                param.Add("app_key", JDCPTApp_key);
                param.Add("app_secret", JDCPTApp_Secret);
                param.Add("grant_type", "refresh_token");
                param.Add("refresh_token", refresh_token);

                //生成请求url
                var resultUrl = BuildGetUrl("https://open-oauth.jd.com/oauth2/refresh_token", param);

                CPTAccessTokenResponse response = Common.CommonUtil.PostRequestWithHeader<CPTAccessTokenResponse>(resultUrl, new Dictionary<string, string>(), "", out result);

                if (response.code==0)
                {
                    newToken = response.access_token;//返回最新的token

                    JDCPTAccessTokenRepository.UpdateOne(x => x.ID == Id, u => u
                    .Set(x => x.AccessToken, response.access_token)
                    .Set(x => x.RefreshToken, response.refresh_token)
                    .Set(x => x.Expires_in, response.expires_in)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    );
                }
                else
                {
                    JDCPTAccessTokenRepository.UpdateOne(x => x.ID == Id, u => u
                      .Set(x => x.ResultMessage, response.msg)
                      );
                }
            }
            catch (Exception ex)
            {
                JDCPTAccessTokenRepository.UpdateOne(x => x.ID == Id, u => u.Set(x => x.ResultMessage, ex.Message.ToString()));
            }

            return newToken;
        }

        /// <summary>
        /// 获取请求协议头
        /// </summary>
        /// <returns></returns>
        public Protocol GetProtocol(ThirdApiType thirdApiType)
        {
            Protocol protocol = new Protocol()
            {
                customerId= Convert.ToInt64(JDCPTCustomerID),
                clientPort="",
                channelId= Convert.ToInt64(JDCPTChannelID),
                traceId=Guid.NewGuid().ToString(),
                opName="电商",
                clientIp= "127.0.0.1",
                appKey= JDCPTApp_key
            };
            //京东云交易
            if (thirdApiType == ThirdApiType.JDWorldwide) {
                protocol.customerId = Convert.ToInt64(JDWorldwideCustomerID);
                protocol.channelId= Convert.ToInt64(JDWorldwideChannelID);
                protocol.appKey = JDWorldwideApp_key;
            }

            return protocol;
        }

    }
}
