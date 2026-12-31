using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb.Core
{
    public class HttpContentData
    {
        private const string UID_Key = "_UID";

        public static long GetUID(HttpRequestMessage request)
        {
            return long.Parse(HttpContext.Current.Items[UID_Key].ToString());
        }

        public static void SetUID(HttpRequestMessage request, long uid)
        {
            HttpContext.Current.Items[UID_Key] = uid;
        }
    }
}