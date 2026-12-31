using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Util
{
    public class MPServiceAPIClient
    {
        private static Raven.Rpc.HttpProtocol.RpcHttpClient _client = null;

        public static void Init(Raven.Rpc.HttpProtocol.RpcHttpClient client)
        {
            MPServiceAPIClient._client = client;
        }

        /// <summary>
        /// Get用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<getMiniProgramPathModel> GetMiniProgramPath(getMiniProgramPathRequest request)
        {
            string requestUrl = "pqrCode/getMiniProgramPath";

            APIResult<BizResult<getMiniProgramPathModel>> apiresult = await _client.PostAsync<getMiniProgramPathRequest, APIResult<BizResult<getMiniProgramPathModel>>>(requestUrl, request);
            if(apiresult.m==1 && apiresult.d!=null)
            {
                if (apiresult.d.bizCode == 1 && apiresult.d.data != null)
                {
                    return apiresult.d.data;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public class getMiniProgramPathRequest
        {
            public long mallID { get; set; }
            public string prefix { get; set; }
        }
        public class getMiniProgramPathModel
        {
            public string path { get; set; }
        }
    }
}
