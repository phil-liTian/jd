using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel.BI;

namespace WuYue.BI.BIAPIClient
{
    public class APIClient
    {
        private long ProjectID;
        private static APIClient _Init;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;
        private string _environmentType;
        public static APIClient GetInstance
        {
            get
            {
                if (_Init == null)
                {
                    throw new Exception("请先执行APIClient.Init方法初始化客户端");
                }
                return _Init;
            }
        }
        public APIClient(RpcHttpClient rpcHttpClient, string environmentType, long projectId)
        {
            _client = rpcHttpClient;
            _environmentType = environmentType;
            APIUrl.Init(environmentType);
            ProjectID = projectId;
        }
        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }
        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        public static void Init(RpcHttpClient rpcHttpClient, string environmentType, long projectId)
        {
            _Init = new APIClient(rpcHttpClient, environmentType, projectId);
        }

        public async Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : BIResponse
        {
            if (_environmentType == "0")
            {
                return await BIAPI_Debug<TResponse, TRequest>(request);
            }
            else
            {

                request.APIId = APIUrl.BIUrl[request.APIKey];
                request.ProjectId = ProjectID;
                return await _client.PostAsync<TRequest, TResponse>(request.Action, request);
            }
        }

        private async Task<TResponse> BIAPI_Debug<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : BIResponse
        {
            //测试
            request.APIId = BIAPIClient.APIUrl.BIUrl[request.APIKey];
            request.ProjectId = 401;
            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            var request2 = new ContractModel.MP.BaseBIAPIRequest();
            request2.StartDate = request.Action;
            request2.DateType = JsonConvert.SerializeObject(request);
            var responseStr = await PostAsync_Debug(url, JsonConvert.SerializeObject(request2));
            //m,d,e
            var mde = new { m = 0, d = "", e = "" };
            var resMde = JsonConvert.DeserializeAnonymousType(responseStr, mde);
            //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            if (resMde.m == 1)
            {
                return JsonConvert.DeserializeObject<TResponse>(resMde.d);
            }
            var r = System.Activator.CreateInstance<TResponse>();
            r.msg = resMde.e;
            return r;
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        private async static Task<string> PostAsync_Debug(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                http.DefaultRequestHeaders.Add("mp-session", "871E95B56C625D5CFAFCD9E06A253BF25ABABA9B1ABA6DC45868D77955F4F1F114B587A6C94C918A334370810DC4A48E8B637CBB285B6D8B");
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }
    }
}
