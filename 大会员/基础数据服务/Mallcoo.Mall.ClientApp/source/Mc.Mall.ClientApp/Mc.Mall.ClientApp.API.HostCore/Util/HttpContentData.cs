using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.Mall.ClientApp.API.HostCore.Util
{
    public static class HttpContextData
    {
        private const string UID_Key = "_UID";
        //public const string TokenKey = "_Token";

//        public static string GetUserToken(HttpRequestMessage request)
//        {
//#if Owin
//            return request.GetOwinContext().Get<string>(TokenKey);
//#else
//            return (string)HttpContext.Current.Items[TokenKey];
//#endif
//        }

//        public static void SetUserToken(HttpRequestMessage request, string token)
//        {
//#if Owin
//            request.GetOwinContext().Set(TokenKey, token);
//#else
//            HttpContext.Current.Items[TokenKey] = token;
//#endif
//        }

        public static long GetUID(HttpRequestMessage request)
        {
            return (long)HttpContext.Current.Items[UID_Key];


        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            HttpContext.Current.Items[UID_Key] = uid;
        }
    }
}