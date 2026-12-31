using Mallcoo.ClientUser.WebApi.TDIdentify.Model;
using Mallcoo.ClientUser.WebApi.UserRiskControl;
using Mallcoo.ClientUser.WebApi.UserRiskControl.Model;
using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API.HostCore;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MultiMedia.Upload.Exceptions;
using Newtonsoft.Json;
using System.Net;

namespace Mallcoo.ClientUser.WebApi.TDIdentify
{
    public static class TDIdentifyUtil
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public static void AddHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        public static void Intercept(long mallId, string accountId, int type, DateTime? registerTime,string openId="", string nickName="", DateTime? birthDay=null)
        {
            try
            {
                var headers = _httpContextAccessor.HttpContext.Request.Headers;

                //var request = _httpContextAccessor.HttpContext.Request;

                var tdRequestIP = GetUserIP();
                var tdRequestBlackBox = headers["TD-Requested-BlackBox"];
                Loger.GetInstance.LogInfo("铜盾拦截：BlackBox：" + tdRequestBlackBox);
                //black_box和ip二选一
                if (string.IsNullOrEmpty(tdRequestIP) && string.IsNullOrEmpty(tdRequestBlackBox))
                {
                    return;
                }
                //  return EnvelopeResult.Of(-1, "接口已下线");
                // 表示接口需要进行铜盾检查
                var res = TDIdentifyClient.GetInstance.TDIdentify(tdRequestIP, tdRequestBlackBox, accountId, registerTime,
                    type == 1 ? "register" : "login", nickName, birthDay);

                var checkRisk = InterceptUtil.Check(_httpContextAccessor.HttpContext.Request, mallId).Result;
                if (!checkRisk)
                {
                    DisposeInterceptResponse(res,openId);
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
            catch(Exception ex)
            {
                Loger.GetInstance.LogInfo("铜盾拦截：IP获取失败：" + ex.ToString());
            }

            return ipAddress;
        }

        private static void DisposeInterceptResponse(FraudIdentityResponse res, string openId = "")
        {
            if (res.code != 200)
            {
                //网关Code不等于200时，放行
                return;
            }

            //明确返回拒绝时
            if (res.result.Equals("decline"))
            {
                string signId = "";
                if (!string.IsNullOrEmpty(openId))
                {
                    signId = AesOpenIdUtil.FromDecrypt(openId).EncryptID;
                }

                throw new TDIdentifyException(res.score, res.result, openId, signId);
            }
        }
    }
}