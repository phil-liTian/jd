using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.Util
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

            object uid = null;
            if (request.Properties.TryGetValue(UID_Key, out uid))
            {
                return (long)uid;
            }
            else
            {
                return 0;
            }

        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            request.Properties[UID_Key] = uid;
        }
    }
}
