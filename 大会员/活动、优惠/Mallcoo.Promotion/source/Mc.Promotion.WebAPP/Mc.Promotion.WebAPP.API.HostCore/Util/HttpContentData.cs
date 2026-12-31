using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.WebAPP.API.HostCore.Util
{
    public static class HttpContentData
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
            //#if Owin
            return request.GetOwinContext().Get<long>(UID_Key);
            //#else
            //            return (long)HttpContext.Current.Items[UID_Key];
            //#endif


        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            //#if Owin
            request.GetOwinContext().Set(UID_Key, uid);
            //#else
            //            HttpContext.Current.Items[UID_Key] = uid;
            //#endif
        }
    }
}
