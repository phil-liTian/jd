using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient
{
    public static class Extension
    {
        public static APIClient NewtonsoftJsonRegister(this APIClient apiClient, Action<Newtonsoft.Json.JsonSerializerSettings> jsonSerializerSettings)
        {
            jsonSerializerSettings((apiClient.JsonConvert as JsonConvertHelper.NewtonsoftJsonConvert).GetJsonSerializeOption());
            return apiClient;
        }
        public static APIClient CustomJsonRegister<T>(this APIClient apiClient) where T : JsonConvertHelper.IJsonConvert, new()
        {
            T customJsonConvert = new T();
            apiClient.JsonConvert = customJsonConvert;
            return apiClient;
        }
        public static APIClient SystemTextJsonRegister(this APIClient apiClient, Action<System.Text.Json.JsonSerializerOptions> jsonSerializerOptions = null)
        {
            var jsonConvert = new JsonConvertHelper.SystemTextJsonConvert();
            apiClient.JsonConvert = jsonConvert;
            if (jsonSerializerOptions != null)
            {
                jsonSerializerOptions(jsonConvert.GetJsonSerializeOption());
            }
            return apiClient;
        }
        public static ContractModel.BaseBIRequest SetTime(this ContractModel.BaseBIRequest bIRequest, DateTime startDate, DateTime? endDate = null)
        {
            bIRequest.StartDate = startDate.ToString("yyyy-MM-dd");
            if (endDate.HasValue)
            {
                bIRequest.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                bIRequest.EndDate = startDate.ToString("yyyy-MM-dd");
            }
            return bIRequest;
        }

        public static ContractModel.BaseBIRequest SetTime(this ContractModel.BaseBIRequest bIRequest, string startDate, string endDate = null)
        {
            bIRequest.StartDate = startDate;
            if (string.IsNullOrWhiteSpace(endDate))
            {
                bIRequest.EndDate = startDate;
            }
            else
            {
                bIRequest.EndDate = endDate;
            }
            return bIRequest;
        }

        /// <summary>
        /// 注册获取BIRequestConfigModel的委托
        /// </summary>
        /// <param name="apiClient"></param>
        /// <param name="biRequestConfigGetFunc">mallid,biKeys</param>
        /// <returns></returns>
        public static APIClient GetBIRequestsRegister(this APIClient apiClient, Func<long, IList<string>, Task<List<ContractModel.BIRequestConfigModel>>> biRequestConfigGetFunc)
        {
            apiClient.GetBIRequestsFunc = biRequestConfigGetFunc;
            return apiClient;
        }

        //public static async Task<string> PostAsync(this System.Net.Http.HttpClient httpClient, string action, string request)
        //{
        //    var content = new System.Net.Http.StringContent(request, Encoding.UTF8, "application/json");
        //    var res = await httpClient.PostAsync(action, content);
        //    if (res.IsSuccessStatusCode)
        //    {
        //        return await res.Content.ReadAsStringAsync();
        //    }
        //}
    }
}
