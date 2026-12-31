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
using System.Text.RegularExpressions;

namespace Mallcoo.ClientUser.WebApi.TDIdentify
{
    public static class GetIPUtil
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public static void AddHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        /// <summary>
        /// 验证IP地址是否为标准格式
        /// </summary>
        /// <param name="ip">IP地址字符串</param>
        /// <returns>是否为有效的IP地址格式</returns>
        private static bool IsValidIP(string ip)
        {
            if (string.IsNullOrEmpty(ip))
                return false;
            
            // IPv4地址正则表达式
            string ipv4Pattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            
            // IPv6地址正则表达式（简化版，支持常见格式）
            string ipv6Pattern = @"^([0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}$|^::1$|^::$|^([0-9a-fA-F]{1,4}:)*:([0-9a-fA-F]{1,4}:)*[0-9a-fA-F]{1,4}$";
            
            return Regex.IsMatch(ip, ipv4Pattern) || Regex.IsMatch(ip, ipv6Pattern);
        }

        public static string GetUserIPByDefault(string ip)
        {
            // 1. 如果传入的IP是标准格式的IP地址，则直接返回该IP
            if (!string.IsNullOrEmpty(ip) && IsValidIP(ip))
            {
                return ip;
            }

            // 2. 如果传入的IP不是标准格式，则尝试获取IP
            string ipAddress = "";
            try
            {
                var headers = _httpContextAccessor.HttpContext?.Request.Headers;
                
                if (headers != null)
                {
                    ipAddress = headers["J-Forwarded-For"];

                    if (string.IsNullOrEmpty(ipAddress) || ipAddress.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        ipAddress = headers["x-forwarded-for"];
                    }
                    if (string.IsNullOrEmpty(ipAddress) || ipAddress.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        ipAddress = headers["Proxy-Client-IP"];
                    }
                    if (string.IsNullOrEmpty(ipAddress) || ipAddress.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        ipAddress = headers["WL-Proxy-Client-IP"];
                    }
                    
                    // 如果获取到IP，验证其格式
                    if (!string.IsNullOrEmpty(ipAddress) && IsValidIP(ipAddress))
                    {
                        //Loger.GetInstance.LogInfo("主动获取IP成功：" + ipAddress);
                        return ipAddress;
                    }
                }
            }
            catch (Exception ex)
            {
                //Loger.GetInstance.LogInfo("铜盾拦截：IP获取失败：" + ex.ToString());
            }

            // 3. 如果获取不到IP，则默认返回127.0.0.1
            //Loger.GetInstance.LogInfo("铜盾拦截：无法获取有效IP，返回默认值：127.0.0.1");
            return "127.0.0.1";
        }

    }
}