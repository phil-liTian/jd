using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.Open.Business.Model;
using ShoppingMall.Open.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Third
{
    /// <summary>
    /// 电商相关service接口
    /// </summary>
    public class ShoppingServiceClient
    {
        /// <summary>
        /// httpClient封装
        /// </summary>
        private HttpClientWrapper _httpClientWrapper;


        private readonly AppSettings _appSettings;


        public ShoppingServiceClient(IOptions<AppSettings> appSettings, HttpClientWrapper httpClientWrapper)
        {
            this._appSettings = appSettings.Value;
            _httpClientWrapper = httpClientWrapper;
        }
        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 抖音小程序相关请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="actionUrl"></param>
        /// <param name="content"></param>
        /// <param name="headerDict"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<T>> TiktokPostSync<T>(string actionUrl, string content, Dictionary<string, string> headerDict)
        {
            var result = new TiktokBaseModel<T>();
            try
            {
                var res = await _httpClientWrapper.PostAsync($"{this._appSettings.ShoppingService}{actionUrl}", content, headerDict);
                result = JsonConvert.DeserializeObject<TiktokBaseModel<T>>(res, jsonSerializerSettings);
            }
            catch (Exception ex)
            {
                result.err_no = -1;
                result.err_tips = ex.ToString();
            }

            return result;
        }

        /// <summary>
        /// 普通请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="actionUrl"></param>
        /// <param name="content"></param>
        /// <param name="headerDict"></param>
        /// <returns></returns>
        public async Task<ResponseModel<T>> PostSync<T>(string actionUrl, string content, Dictionary<string, string> headerDict)
        {
            var result = new ResponseModel<T>();
            try
            {
                var res = await _httpClientWrapper.PostAsync($"{this._appSettings.ShoppingService}{actionUrl}", content, headerDict);
                result = JsonConvert.DeserializeObject<ResponseModel<T>>(res, jsonSerializerSettings);
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }

            return result;
        }
    }
}
