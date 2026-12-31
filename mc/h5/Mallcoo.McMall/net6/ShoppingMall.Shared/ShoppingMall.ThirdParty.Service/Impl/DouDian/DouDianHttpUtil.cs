using Dop.Json;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Repository;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖音http帮助类
    /// </summary>
    public class DouDianHttpUtil
    {
        #region Init
        /// <summary>
        /// 第三方密钥仓储
        /// </summary>
        private static ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();
        #endregion

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="apiUrl"></param>
        /// <param name="apiDesc"></param>
        /// <param name="searchId"></param>
        /// <returns></returns>
        public static async Task<BaseDouYinResponse<TEntity>> Execute<T, TEntity>(T request, long mallId, string apiUrl, string apiDesc, string searchId)
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.DouDian, apiDesc, DouDianConfig.BaseUrl + apiUrl, searchId);
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();

                var method = apiUrl.Replace('/', '.');
                string timestamp = DouDianUtil.GetTimestamp();
                string paramJson = DouDianUtil.Marshal(request);
                string sign = DouDianUtil.Sign(method, timestamp, paramJson);
                string url = $"{GetBaseUrl(apiUrl)}?app_key={DouDianConfig.AppKey}&method={method}&access_token={GetAccessToken(mallId, apiUrl)}&param_json={HttpUtility.UrlEncode(paramJson)}&timestamp={timestamp}&v=2&sign={sign}&sign_method=hmac-sha256";
                resStr = await HttpHelper.PostAsync(url, "");

                var res = JSONParser.FromJson<BaseDouYinResponse<TEntity>>(resStr);
                //var res = JsonConvert.DeserializeObject<BaseDouYinResponse<TEntity>>(resStr);
                log.Response = resStr;
                log.Code = res.code + "";
                log.Desc = res.msg;
                return res;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new BaseDouYinResponse<TEntity>()
                {
                    code = -1,
                    msg = ex.Message
                };
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(request);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

        }

        #region 获取accessToken
        /// <summary>
        /// 获取accessToken
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="apiUrl"></param>
        /// <returns></returns>
        private static string GetAccessToken(long mallID, string apiUrl)
        {
            if (apiUrl == DouDianApiUrl.TOKEN_CREATE_URL || apiUrl == DouDianApiUrl.TOKEN_REFRESH_URL)
            {
                return "";
            }

            ThirdSecretKey tsKey = thirdSecretKeyRep.GetByThirdAndMall(ThirdApiType.DouDian, mallID);
            if (tsKey == null)
            {
                return "";
            }

            return tsKey.Access_Token;
        }
        #endregion

        #region 获取基础访问url
        /// <summary>
        /// 获取基础访问url
        /// </summary>
        /// <param name="apiUrl"></param>
        /// <returns></returns>
        private static string GetBaseUrl(string apiUrl)
        {
            if (DouDianApiUrl.ORDER_BATCHDECRYPT.Equals(apiUrl, StringComparison.OrdinalIgnoreCase))
            {
                return $"{DouDianConfig.ProxyUrl}OrderDecrypt/{apiUrl}";
            }

            return $"{DouDianConfig.BaseUrl}{apiUrl}";
        }
        #endregion
    }
}
