using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Alarm.Response
{
    /// <summary>
    /// 告警中心返回结果
    /// </summary>
    public class AlarmResult<T>
    {
        /// <summary>
        /// 返回码，1-成功
        /// </summary>
        [JsonProperty(PropertyName = "m")]
        public int Code { get; set; }

        /// <summary>
        /// 返回消息描述
        /// </summary>

        [JsonProperty(PropertyName = "e")]
        public string Msg { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        [JsonProperty(PropertyName = "d")]
        public JavaDataBase<T> Data { get; set; }

    }
}
