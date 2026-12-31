using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl
{
    /// <summary>
    ///   java 接口统一返回结果
    /// </summary>
    public class JavaBaseResponse<T>
    {
        [JsonProperty(PropertyName = "m")]
        public int Code { get; set; }

        [JsonProperty(PropertyName = "d")]
        public JavaDataBase<T> Data { get; set; }


        [JsonProperty(PropertyName = "e")]
        public string Msg { get; set; }
    }

    /// <summary>
    ///   java 接口统一返回结果
    /// </summary>
    public class JavaResponse<T>
    {
        public int Code { get; set; }

        public JavaDataBase<T> Data { get; set; }


        public string Msg { get; set; }
    }

    /// <summary>
    /// java 接口数据 统一返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JavaDataBase<T>
    {

        [JsonProperty(PropertyName = "bizCode")]
        public int BizCode { get; set; }

        [JsonProperty(PropertyName = "data")]
        public T Data { get; set; }

        [JsonProperty(PropertyName = "msg")]
        public string Msg { get; set; }
    }

    public class ResultV0<T>
    {
        [JsonProperty(PropertyName = "m")]
        public int Code { get; set; }

        [JsonProperty(PropertyName = "d")]
        public T Data { get; set; }


        [JsonProperty(PropertyName = "e")]
        public string Msg { get; set; }
    }

}
