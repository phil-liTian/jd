using Mc.Mall.Code;
using Microsoft.AspNetCore.Http.Extensions;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore
{
    public static class ext
    {
        /// <summary>
        /// 从Request上下文获取key的value
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetValue(this System.Web.HttpContext context, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            return context?.Request?[key] ?? string.Empty;
        }

        public static bool IsFalsy(this string me)
        {
            return me == null || string.IsNullOrWhiteSpace(me);
        }

        public static bool IsTruthy(this string me) => !me.IsFalsy();
        
        public static bool IsFalsy(this long me)
        {
            return me == null || me == 0;
        }

        public static bool IsTruthy(this long me) => !me.IsFalsy();

        public static bool IsSuccess(this ResponseModel<int> me) => me?.Code == CodeEnum.Success.GetValue();
        public static bool IsNotSuccess(this ResponseModel<int> me) => !me.IsSuccess();
        public static bool IsSuccess<T>(this OPService.ContractModel.ResponseModel<T> me) => me?.Code == OPService.Code.CodeEnum.Success;
        public static bool IsNotSuccess<T>(this OPService.ContractModel.ResponseModel<T> me) => !me.IsSuccess();


        /// <summary>
        /// 获取小程序AppID（优先使用参数请求体中的AppID，否则从refer-url中解析）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appId"></param>
        /// <returns>微信小程序AppID</returns>
        public static string GetMiniAppID(this Microsoft.AspNetCore.Http.HttpRequest request, string appId = "")
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(appId))
                {
                    return appId;
                }

                string referUrl = request?.Headers.Referer;
                var pathAndQuery = string.Empty;
                if (!string.IsNullOrWhiteSpace(referUrl))
                {
                    pathAndQuery = new Uri(referUrl)?.PathAndQuery;
                }
                if (!string.IsNullOrWhiteSpace(pathAndQuery) && pathAndQuery.StartsWith("/wx"))
                {
                    var pathArr = pathAndQuery.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (pathArr != null && pathArr.Length > 1)
                    {
                        appId = pathArr.FirstOrDefault(x => x.StartsWith("wx"));
                    }
                }
                return appId;
            }
            catch (Exception)
            {
                return appId;
            }
        }
    }
}