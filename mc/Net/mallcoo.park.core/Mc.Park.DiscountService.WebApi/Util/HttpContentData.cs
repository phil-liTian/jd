using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.Park.DiscountService.WebApi.Util
{
    public static class HttpContextData
    {
        private const string UID_Key = "_UID";

        [Obsolete]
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        [Obsolete]
        public static void SetUID(HttpRequestMessage request, long uid)
        {
            request.Properties[UID_Key] = uid;
        }
    }
}