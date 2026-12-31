using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.CatCoupon.ClientApp.WebSite.Core
{
    public static class HttpContextData
    {
        private const string UID_Key = "_UID";

        public static long GetUID(HttpRequestMessage request)
        {
            object value = null;
            if (request.Properties.TryGetValue("_UID", out value))
            {
                return (long)value;
            }
            return 0L;
        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            request.Properties["_UID"] = uid;
        }
    }

}