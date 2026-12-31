using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Util
{
    public static class HttpContextData
    {
        private const string UID_Key = "_UID";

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
