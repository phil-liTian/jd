using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.Custom.ClientApp.API.HostCore.Util
{
    public static class HttpContextData
    {
        private const string UID_Key = "_UID";

        public static long GetUID(HttpRequestMessage request)
        {
            return request.GetOwinContext().Get<long>(UID_Key);


        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            request.GetOwinContext().Set(UID_Key, uid);
        }
    }
}