
using MongoDB.Driver;
using ShoppingMall.OpenEntity;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JD
{
    public class JDAccessTokenService : BaseService
    {
        #region GetInstance

        private static Lazy<JDAccessTokenService> _instance = new Lazy<JDAccessTokenService>(() => new JDAccessTokenService());
        public static JDAccessTokenService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        public JDAccessTokenService()
        {
        }
        #endregion

        /// <summary>
        /// 获取京东商品AccessToken
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="JDSendAPIMethod"></param>
        /// <returns></returns>
        public JDResponse2<T> InvokeAccessTokenAPI<T>(BaseRequest request, string JDAPIMethod) where T : class, new()
        {
            JDResponse2<T> response = new JDResponse2<T>();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMessage = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                #region 加密和构建URl

                //SortedDictionary<string, string> param = new SortedDictionary<string, string>();

                //string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //var grantType = "accessToken";
                //var sign = GetSignForAccessToken(grantType, timestamp);

                //param.Add("appId", JDProductAppId);
                //param.Add("appSecret", JDProductAppSecret);
                //param.Add("grantType", grantType);
                //param.Add("timestamp", timestamp);
                //param.Add("sign", sign);

                ////生成请求url
                //var resultUrl = BuildGetUrl(JDdApi+ JDAPIMethod, param);

                #endregion

                response = Common.CommonUtil.PostRequestWithHeader<JDResponse2<T>>(JDdApi + JDAPIMethod, new Dictionary<string, string>(), request, out result);
                response.apiResult = result;
            }
            catch (Exception ex)
            {
                response.success = false;
                response.resultMessage = ex.Message;
                return response;
            }
            return response;

        }

        /// <summary>
        /// 刷新京东商品AccessToken
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethod"></param>
        /// <returns></returns>
        public JDResponse2<T> InvokeRefreshAccessTokenAPI<T>(BaseRequest request, string JDAPIMethod) where T : class, new()
        {
            JDResponse2<T> response = new JDResponse2<T>();

            if (!request.InvalidParams())
            {
                response.success = false;
                response.resultMessage = "参数异常";
                return response;
            }

            string result = string.Empty;

            try
            {
                response = Common.CommonUtil.PostRequestWithHeader<JDResponse2<T>>(JDdApi + JDAPIMethod, GetRequestHeaders(), request, out result);
                response.apiResult = result;
            }
            catch (Exception ex)
            {
                response.success = false;
                response.resultMessage = ex.Message;
                return response;
            }
            return response;

        }

        /// <summary>
        /// 刷新AccessToken,利用RefreshAccessToken重新获取，并刷新
        /// </summary>
        /// <returns></returns>
        public Tuple<bool,string> RefreshAccessToken()
        {
            JDAccessToken jdAccessToken = JDAccessTokenRepository.Get(x => true);

            if (jdAccessToken != null)
            {
                #region 刷新AccessToken
                AccessTokenRefreshRequest request = new AccessTokenRefreshRequest() {
                    refreshToken= jdAccessToken.RefreshToken,
                    appId = JDProductAppId,
                    appSecret = JDProductAppSecret
                };

                var accessTokenRes = JDAccessTokenService.GetInstance.InvokeAccessTokenAPI<AccessTokenResponse>(request, JDUrlConfig.OAuth2RefreshToken);
                if (accessTokenRes.success)
                {
                    #region 刷新AccessToken
                    JDAccessTokenRepository.UpdateOne(x => x.ID == jdAccessToken.ID, u => u
                                .Set(x => x.AccessToken, accessTokenRes.value.accessToken)
                                .Set(x => x.AccessTokenExpireTime, accessTokenRes.value.accessTokenExpireTime)
                                .Set(x => x.RefreshTokenExpireTime, accessTokenRes.value.refreshTokenExpireTime)
                                .Set(x => x.ResultMessage, accessTokenRes.apiResult)
                                .Set(x => x.UpdateTime, DateTime.Now));

                    return new Tuple<bool, string>(true, "");
                    #endregion
                }
                else
                {
                    return new Tuple<bool, string>(false, accessTokenRes.resultMessage);
                }

                #endregion
            }
            else
            {
                #region 新建AccessToken
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var grantType = "accessToken";
                var sign = GetSignForAccessToken(grantType, timestamp);

                AccessTokenGetRequest request = new AccessTokenGetRequest() {
                    grantType= grantType,
                    appId=JDProductAppId,
                    appSecret=JDProductAppSecret,
                    timestamp= timestamp,
                    sign= sign
                };

                var accessTokenRes = JDAccessTokenService.GetInstance.InvokeAccessTokenAPI<AccessTokenResponse>(request, JDUrlConfig.AuthAccessToken);
                if (accessTokenRes.success)
                {
                    #region 插入一条AccessToken
                    JDAccessToken toInsert = new JDAccessToken()
                    {
                        AccessToken = accessTokenRes.value.accessToken,
                        RefreshToken=accessTokenRes.value.refreshToken,
                        AccessTokenExpireTime= accessTokenRes.value.accessTokenExpireTime,
                        RefreshTokenExpireTime= accessTokenRes.value.refreshTokenExpireTime,
                        ResultMessage = accessTokenRes.apiResult,
                        CreateTime=DateTime.Now,
                        UpdateTime=DateTime.Now,
                    };
                    JDAccessTokenRepository.Insert(toInsert);

                    return new Tuple<bool, string>(true,"");
                    #endregion
                }
                else
                {
                    return new Tuple<bool, string>(false,accessTokenRes.resultMessage);
                }

                #endregion
            }
        }

        /// <summary>
        /// 刷新AccessToken,重新调AccessToken接口，并重写数据库
        /// </summary>
        /// <returns></returns>
        public Tuple<bool, string> ReGetAccessToken()
        {
            #region 获取最新accessToken

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var grantType = "accessToken";
            var sign = GetSignForAccessToken(grantType, timestamp);

            AccessTokenGetRequest request = new AccessTokenGetRequest()
            {
                grantType = grantType,
                appId = JDProductAppId,
                appSecret = JDProductAppSecret,
                timestamp = timestamp,
                sign = sign
            };

            var accessTokenRes = JDAccessTokenService.GetInstance.InvokeAccessTokenAPI<AccessTokenResponse>(request, JDUrlConfig.AuthAccessToken);
            
            #endregion

            if (accessTokenRes.success)
            {
                JDAccessToken jdAccessToken = JDAccessTokenRepository.Get(x => true);

                if (jdAccessToken != null)
                {
                    #region 刷新AccessToken
                    JDAccessTokenRepository.UpdateOne(x => x.ID == jdAccessToken.ID, u => u
                                .Set(x => x.AccessToken, accessTokenRes.value.accessToken)
                                .Set(x => x.RefreshToken, accessTokenRes.value.refreshToken)
                                .Set(x => x.AccessTokenExpireTime, accessTokenRes.value.accessTokenExpireTime)
                                .Set(x => x.RefreshTokenExpireTime, accessTokenRes.value.refreshTokenExpireTime)
                                .Set(x => x.ResultMessage, accessTokenRes.apiResult)
                                .Set(x => x.UpdateTime, DateTime.Now));

                    return new Tuple<bool, string>(true, "");
                    #endregion
                }
                else
                {
                    #region 插入一条AccessToken
                    JDAccessToken toInsert = new JDAccessToken()
                    {
                        AccessToken = accessTokenRes.value.accessToken,
                        RefreshToken = accessTokenRes.value.refreshToken,
                        AccessTokenExpireTime = accessTokenRes.value.accessTokenExpireTime,
                        RefreshTokenExpireTime = accessTokenRes.value.refreshTokenExpireTime,
                        ResultMessage = accessTokenRes.apiResult,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                    };
                    JDAccessTokenRepository.Insert(toInsert);

                    return new Tuple<bool, string>(true, "");
                    #endregion
                }
            }
            else
            {
                return new Tuple<bool, string>(false, accessTokenRes.resultMessage);
            }
        }

    }
}
