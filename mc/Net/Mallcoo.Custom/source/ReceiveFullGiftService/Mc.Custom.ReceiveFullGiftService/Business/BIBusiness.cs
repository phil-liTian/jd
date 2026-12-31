using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Business
{
    public class BIBusiness
    {
        public async static Task<TResponse> BIAPI<TResponse, TRequest>(string action, TRequest request)
            where TRequest : class
            where TResponse : BIResponse
        {

#if DEBUG

            //测试
            //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            var request2 = new BaseBIAPIRequest();
            request2.StartDate = action;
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
#endif
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BasicAPI<TResponse, TRequest>(action, request);

        }
        /// <summary>
        ///  查询BI接口，返回解析后的数据列表
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<List<TResponse>> BIAPI_New<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : class
        {
#if DEBUG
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
#endif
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
#if DEBUG
        private async static Task<TResponse> LocalGetBIData<TResponse, TRequest>(TRequest request)
             where TRequest : BIRequest
            where TResponse : BIResponse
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
#endif

        public async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
    where TRequest : BaseBIRequest
    where TResponse : BIResponse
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
#if DEBUG
                http.DefaultRequestHeaders.Add("mp-session", "824B12BA5CAD52FD7976CB15BB0E7D8488963ECDBA0AB06DACB514BAD3AC86538BD4B8F3171D1EE23769EA693CE22E0F28E72ABADEDBCBD4");
#endif
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }


        public async static Task<GetConsumeRecordsResponse> GetConsumeRecords(BIGetConsumeRecordsRequest request)
        {
            return await BIAPI<GetConsumeRecordsResponse, BIGetConsumeRecordsRequest>("query/GetConsumeRecords", request);
        }
    }
}
