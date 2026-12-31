using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Response
{
    /// <summary>
    /// 勋章接口统一返回结果
    /// </summary>
    public class MedalResponse<T>
    {
        [JsonProperty(PropertyName = "m")]
        public int Code { get; set; }


        [JsonProperty(PropertyName = "d")]
        public T Data { get; set; }


        [JsonProperty(PropertyName = "e")]
        public string Msg { get; set; }
    }
}
