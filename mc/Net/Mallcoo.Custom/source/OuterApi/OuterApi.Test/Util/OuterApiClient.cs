using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OuterApi.Test.Util
{
    public static class OuterApiClient
    {
        public static HttpClient client = new HttpClient();
        static OuterApiClient()
        {
            client.BaseAddress = new Uri(Config.Host);
        }

        public static async Task<T> PostAsync<T>(string method, object param)
        {
            var json = JsonConvert.SerializeObject(param);
            var response = await PostAsync(method, json);
            var res = JsonConvert.DeserializeObject<T>(response);
            return res;
        }

        public static async Task<string> PostAsync(string method, string param)
        {
            var response = await client.PostAsync(method, new StringContent(param));
            var str = await response.Content.ReadAsStringAsync();
            return str;
        }

        public static T Post<T>(string method, object param)
        {
            var res = PostAsync<T>(method, param).GetAwaiter().GetResult();
            return res;
        }

        public static string Post(string method, string param)
        {
            var str = PostAsync(method, param).GetAwaiter().GetResult();
            return str;
        }

        public static string Get(string method)
        {
            var res= client.GetStringAsync(method).GetAwaiter().GetResult();
            return res;
        }
    }
}
