using Mallcoo.AspNetCore.Mvc.Extensions;
using Mallcoo.Extensions;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    public static class RequestExtensions
    {
        public static string GetRawUrl(this HttpRequest request)
        {
            if (request == null)
            {
                return string.Empty;
            }

            return request.Path + request.QueryString;
        }

        /// <summary>
        /// 从HttpRequest.Cookie,HttpRequest.From,HttpRequest.QueryString中获取值。
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(this HttpRequest request, string key)
        {
            if (request == null || key.IsFalsy())
            {
                return string.Empty;
            }

            string val = request.GetCookie(key);
            if (val.IsFalsy())
            {
                try
                {
                    val = request.RouteValues[key].ToString();
                }
                catch (Exception)
                {
                }
            }
            if (val.IsFalsy())
            {
                val = request.Query[key];
            }
            
            return val;
        }
    }
}
