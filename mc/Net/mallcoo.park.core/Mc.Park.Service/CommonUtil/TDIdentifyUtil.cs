using Mallcoo.Liteapp.Intercept.Filter;
using Mc.Park.Service.ContractModel.TONGDUN;
using Mc.Util;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public static class TDIdentifyUtil
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public static void AddHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        public static void Intercept(long mallId, string accountId, int type, Ext ext, string mobile, string orderId, double orderPrice)
        {
            try
            {
                var headers = _httpContextAccessor.HttpContext.Request.Headers;

                //var request = _httpContextAccessor.HttpContext.Request;

                var tdRequestIP = GetUserIP();
                var tdRequestBlackBox = headers["TD-Requested-BlackBox"];
                var tdRequestGps = headers["TD-Requested-Gps"];
                Loger.GetInstance.LogInfo("铜盾拦截：BlackBox：" + tdRequestBlackBox);
                Loger.GetInstance.LogInfo("铜盾拦截：GPS：" + tdRequestGps);
                //black_box和ip二选一
                if (string.IsNullOrEmpty(tdRequestIP) && string.IsNullOrEmpty(tdRequestBlackBox))
                {
                    return;
                }
                if (null != ext)
                {
                    ext.ext_gps = tdRequestGps;
                }
                FraudIdentityResponse res = null;
                // 表示接口需要进行铜盾检查
                if (2 == type)
                {
                    res = TDIdentifyClient.GetInstance.TDIdentifyOrder(tdRequestIP, tdRequestBlackBox, accountId, mobile, ext, orderId, orderPrice);
                }
                else if (1 == type)
                {
                    res = TDIdentifyClient.GetInstance.TDIdentifyLookup(tdRequestIP, tdRequestBlackBox, accountId, mobile, ext);
                }

                var checkRisk = InterceptUtil.Check(_httpContextAccessor.HttpContext.Request, mallId).Result;
                if (!checkRisk)
                {
                    //  return EnvelopeResult.Of(-1, "接口已下线");

                    DisposeInterceptResponse(res);
                }
            }
            catch (Exception ex)
            {
                if (ex is TDIdentifyException)
                {
                    throw;
                }
                Loger.GetInstance.LogInfo("铜盾拦截失败(-1)：" + ex);
            }
        }

        private static string GetUserIP()
        {
            string ipAddress = "";

            try
            {
                var headers = _httpContextAccessor.HttpContext.Request.Headers;

                ipAddress = headers["J-Forwarded-For"];

                if (ipAddress == null || ipAddress.Length == 0 || ipAddress.Equals("unknown", comparisonType: StringComparison.OrdinalIgnoreCase))
                {
                    ipAddress = headers["x-forwarded-for"];
                }
                if (ipAddress == null || ipAddress.Length == 0 || ipAddress.Equals("unknown", comparisonType: StringComparison.OrdinalIgnoreCase))
                {
                    ipAddress = headers["Proxy-Client-IP"];
                }
                if (ipAddress == null || ipAddress.Length == 0 || ipAddress.Equals("unknown", comparisonType: StringComparison.OrdinalIgnoreCase))
                {
                    ipAddress = headers["WL-Proxy-Client-IP"];
                }
                Loger.GetInstance.LogInfo("铜盾拦截：ip：" + ipAddress);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("铜盾拦截：IP获取失败：" + ex.ToString());
            }

            return ipAddress;
        }

        private static void DisposeInterceptResponse(FraudIdentityResponse res)
        {
            if (null == res) return;

            if (res.code != 200)
            {
                //网关Code不等于200时，放行
                return;
            }

            //明确返回拒绝时
            if (res.result.Equals("decline"))
            {
                throw new Mc.Park.Service.TDIdentifyException(res.score, res.result);
            }
        }
    }
}
