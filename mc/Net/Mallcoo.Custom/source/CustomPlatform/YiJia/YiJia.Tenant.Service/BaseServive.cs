using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Entity.BI;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.Repository.Custom;

namespace YiJia.Tenant.Service
{
    public class BaseServive
    {
        public static bool IsDebug { get { return _IsDebug; } }
        private static bool _IsDebug = false;
        private static long MallID = 0L; 
        private static BIRequestConfigRepo biRequestConfigRepo = RepositoryContainer.Resolve<BIRequestConfigRepo>();
        public static void Init(long mallId, bool debug = false)
        {
            MallID = mallId;
            _IsDebug = debug;
        }
        public async static Task<List<TResponse>> BIInvoke<TResponse>(BIRequest biRequest)
            where TResponse : class
        {
            return await BIInvoke<TResponse, BIRequest>(biRequest);
        }

        public async static Task<List<TResponse>> BIInvoke<TResponse, TRequest>(TRequest request)
         where TRequest : BIRequest
         where TResponse : class
        {
            if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            {
                request.SelectedGroups = null;
            }

            if (request.FilterConditions[0].Conditions.Count == 0)
            {
                request.FilterConditions = null;
            }

            if (request.ConditionGroup.Conditions.Count == 0)
            {
                request.ConditionGroup = null;
            }

            if (IsDebug)
            {
                switch (request.APIType)
                {
                    case "Attribute":
                        var biAttributeResponse = await LocalGetBIData<BIAttributeResponse<TResponse>, BIRequest>(request);
                        if (biAttributeResponse.code == 0)
                        {
                            return new List<TResponse>();
                        }
                        return biAttributeResponse.table;
                    default:
                        var biResponse = await LocalGetBIData<BIResponse<TResponse>, BIRequest>(request);
                        if (biResponse.code == 0)
                        {
                            return new List<TResponse>();
                        }
                        return biResponse.table.current.Result;
                }
            }

            switch (request.APIType)
            {
                case "Attribute":
                    var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponse>, BIRequest>(request);
                    if (biAttributeResponse == null)
                    {
                        return new List<TResponse>();
                    }
                    return biAttributeResponse.table;
                default:
                    var biResponse = await BIAPI<BIResponse<TResponse>, BIRequest>(request);
                    if (biResponse == null)
                    {
                        return new List<TResponse>();
                    }
                    return biResponse.table.current.Result;
            }

        }

        private async static Task<TResponse> LocalGetBIData<TResponse, TRequest>(TRequest request)
             where TRequest : BIRequest
            where TResponse : BIResponse
        {
            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            var request2 = new BaseBIAPIRequest();
            request2.StartDate = request.Action;
            request2.DateType = JsonConvert.SerializeObject(request);
            var responseStr = await PostAsync(url, JsonConvert.SerializeObject(request2));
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


        private async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            if (IsDebug)
            {
                //测试
                //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
                string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
                var request2 = new BaseBIAPIRequest();
                request2.StartDate = request.Action;
                request2.DateType = JsonConvert.SerializeObject(request);
                var responseStr = await PostAsync(url, JsonConvert.SerializeObject(request2));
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
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);

        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                if (IsDebug)
                {
                    http.DefaultRequestHeaders.Add("mp-session", "824B12BA5CAD52FD7976CB15BB0E7D8488963ECDBA0AB06DACB514BAD3AC86538BD4B8F3171D1EE23769EA693CE22E0F28E72ABADEDBCBD4");
                }
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }


        /// <summary>
        /// 根据action查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BIRequestConfig> GetBIRequestConfig(string action)
        {
            var configModel = await biRequestConfigRepo.GetConfigByAPIKey(MallID, action);
            if (configModel == null)
            {
                return null;
            }
            return configModel;
        }

        public static async Task<BIRequest> GetBIRequest(string apikey)
        {
            var config = await GetBIRequestConfig(apikey);
            if (config != null)
            {
                return new BIRequest()
                {
                    ProjectId = config.ProjectId,
                    APIId = config.APIID,
                    Action = config.Action,
                    APIType = config.APIType,
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Type = o.Type,
                        Code = o.Code,
                        Category = o.Category,
                        Value = o.Value,
                    }).ToList(),
                };
            }
            return null;
        }
    }
}
