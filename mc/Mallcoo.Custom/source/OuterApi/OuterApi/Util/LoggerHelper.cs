using OuterApi.Models;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Util
{
    public class LoggerHelper
    {
        private static LoggerHelper _instance;
        public static LoggerHelper GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{typeof(LoggerHelper).FullName}.Init方法初始化客户端");
                }
                return _instance;
            }
        }
        public static void Init(RpcHttpClient client)
        {
            _instance = new LoggerHelper(client);
        }

        private Raven.Rpc.HttpProtocol.RpcHttpClient httpClient;
        public LoggerHelper(RpcHttpClient client)
        {
            httpClient = client;
        }

        public async Task LogInfo(string text)
        {
            await httpClient.PostAsync<RequetModel<string>, TraceResponseModel>("Log/Info", new RequetModel<string>() { Data = text });
        }
        public async Task LogWaring(string text)
        {
            await httpClient.PostAsync<RequetModel<string>, TraceResponseModel>("Log/Waring", new RequetModel<string>() { Data = text });
        }
        public async Task LogError(string text = null)
        {
            await httpClient.PostAsync<RequetModel<string>, TraceResponseModel>("Log/Error", new RequetModel<string>() { Data = text });
        }
    }
}