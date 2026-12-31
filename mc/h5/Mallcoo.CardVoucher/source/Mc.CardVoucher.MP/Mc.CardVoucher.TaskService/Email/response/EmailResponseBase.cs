using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Email.response
{
    /// <summary>
    /// 返回结果
    /// </summary>
    public class EmailResponseBase<T>
    {
        [JsonProperty("m")]
        public int Code { get; set; }

        [JsonProperty("e")]
        public string Message { get; set; }

        [JsonProperty("d")]
        public T Data { get; set; }
    }
}
