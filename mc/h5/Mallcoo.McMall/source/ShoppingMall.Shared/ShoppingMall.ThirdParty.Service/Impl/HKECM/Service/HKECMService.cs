using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Service
{
    /// <summary>
    /// 海库ECM基础service
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <typeparam name="TRequest"></typeparam>
    public abstract class HKECMService<TResponse, TRequest>
        where TResponse : HKECMResponse
        where TRequest : HKECMRequest
    {
        /// <summary>
        /// 第三方日志 仓储
        /// </summary>
        public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long> { }


        /// <summary>
        /// 消息类型
        /// </summary>
        public abstract string MsgType { get; set; }

        public abstract string ApiName { get; set; }

        /// <summary>
        /// 方法调用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TResponse> Execute(TRequest request, long mallId, string searchId = "")
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.JDInternational, ApiName, HKECMConfig.HK_ECM_URL, searchId);
            Stopwatch sw = new Stopwatch();

            string resStr = string.Empty;
            try
            {
                string url = GetUrl();
                string requestStr = XmlUtil.GetXmlStr(request);

                sw.Start();
                resStr = await HttpHelper.PostAsync(url, requestStr, "application/xml").ConfigureAwait(false);
                log.Response = resStr;

                return XmlUtil.XmlToResponse<TResponse>(resStr);
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                TResponse response = (TResponse)HKECMResponse.Failed("-1", "海库ECM接口调用异常");
                return response;
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(request);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
        }

        /// <summary>
        /// 获取接口url
        /// </summary>
        /// <returns></returns>
        private string GetUrl()
        {
            string timestampStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string timestamp = System.Net.WebUtility.UrlEncode(timestampStr);
            string sign = HKECMUtil.GetSign(timestampStr);
            var url = string.Format("{0}?timestamp={1}&sign={2}&userid={3}&msgtype={4}", HKECMConfig.HK_ECM_URL, timestamp, sign, HKECMConfig.USER_ID, MsgType);
            return url;
        }

        
    }
}
