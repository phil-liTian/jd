using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response
{
    /// <summary>
    /// 电商 erp 接口 java 统一返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ERPResponse<T>
    {
        [JsonProperty(PropertyName = "m")]
        public int Code { get; set; }

        [JsonProperty(PropertyName = "d")]
        public ERPBase<T>  Data { get; set; }


        [JsonProperty(PropertyName = "e")]
        public string Msg { get; set; }
    }

    /// <summary>
    /// 电商 erp 接口统一返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ERPBase<T> {

        [JsonProperty(PropertyName = "bizCode")]
        public int BizCode { get; set; }

        [JsonProperty(PropertyName = "data")]
        public T Data { get; set; }

        [JsonProperty(PropertyName = "msg")]
        public string Msg { get; set; }
    }
}
