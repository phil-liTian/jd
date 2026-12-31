using ShoppingMall.ContractModel.ShoppingService.Kuaidi100;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Kuaidi100
{
    public class Kuaidi100Service
    {
        #region GetInstance
        private static Lazy<Kuaidi100Service> _lazy = new Lazy<Kuaidi100Service>(() => { return new Kuaidi100Service(); });
        public static Kuaidi100Service GetInstance
        {
            get { return _lazy.Value; }
        }
        private Kuaidi100Service() { }
        #endregion

        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="express"></param>
        /// <param name="mobiletelephone"></param>
        public void SubscribeKuaidi100(ShoppingMall.Entity.Express express,string mobiletelephone)
        {
            var request = new Kuaidi100SubscribeRequest();
            request.schema = "json";
            var paramReq = new ParamsRequest();
            paramReq.company = express.CompanyCode;
            paramReq.key = "rfVlOUrI4360";
            paramReq.from = express.AddressFrom;
            paramReq.to = express.AddressTo;
            paramReq.number = express.ExpressNumber;
            paramReq.parameters = new Parameter
            {
                callbackurl= "http://express.openapi-t.mallcoo.cn/Express/Index",
                mobiletelephone=mobiletelephone
            };
            request.param = Newtonsoft.Json.JsonConvert.SerializeObject(paramReq);
            try
            {
                var receive=PostAsync<SubscribeReceive>("http://www.kuaidi100.com/poll", request, "application/x-www-form-urlencoded");
                receive.IsOk();
            }
            catch (Exception e)
            {
                throw e;
            }
                    
        }

        /// <summary>
        /// httppost请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="contentType"></param>
        /// <returns></returns>
        private T PostAsync<T>(string url,object postData, string contentType= "application/json") {
            string result = "";
            var data = Encoding.ASCII.GetBytes(ObjectToQuery(postData));
            using (HttpClient http = new HttpClient())
            {
                HttpResponseMessage message = null;
                using (Stream dataStream = new MemoryStream(data ?? new byte[0]))
                {
                    using (HttpContent content = new StreamContent(dataStream))
                    {
                        content.Headers.Add("Content-Type", contentType);
                        var task = http.PostAsync(url, content);
                        message = task.Result;
                    }
                }
                if (message != null && message.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    using (message)
                    {
                        result = message.Content.ReadAsStringAsync().Result;
                        return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(result);
                    }
                }
            }
            return default(T);
        }

        /// <summary>
        /// 把obj 对象转成url参数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        private string ObjectToQuery<T>(T obj)
        {
            if (obj == null)
            {
                return "";
            }
            var properties = obj.GetType().GetProperties();
            var list = new List<string>();
            foreach (var item in properties)
            {
                var proValue = item.GetValue(obj, null);
                if ((proValue != null && !string.IsNullOrEmpty(proValue.ToString())))
                {
                    var value = proValue != null ? proValue.ToString() : "";
                    value = value.Replace("+", "%20");
                    var filedName = item.Name;
                    list.Add(filedName + "=" + value);
                }
            }
            return string.Join("&", list);
        }

    }
}
