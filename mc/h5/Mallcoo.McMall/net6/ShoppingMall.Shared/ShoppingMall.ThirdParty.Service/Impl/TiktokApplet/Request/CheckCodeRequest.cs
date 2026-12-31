using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 验券准备
    /// </summary>
    public class CheckCodeRequest
    {

        /// <summary>
        /// 从二维码解析出的 encrypted_data
        /// </summary>
        [JsonProperty("encrypted_data")]
        public string EncryptedData { get; set; }

        /// <summary>
        /// 用户券码
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

    }
}
