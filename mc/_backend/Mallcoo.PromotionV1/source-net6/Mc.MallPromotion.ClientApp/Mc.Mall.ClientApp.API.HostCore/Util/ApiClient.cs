using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Util
{
    public static class ApiClient
    {
        private static Raven.Rpc.HttpProtocol.RpcHttpClient client = null;

        public static void Init(Raven.Rpc.HttpProtocol.RpcHttpClient client)
        {
            ApiClient.client = client;
        }

        public static string Invoke(string url)
        {
            var result = client.Invoke<string>(url,timeout:20000);
            return result;
        }
    }
}
