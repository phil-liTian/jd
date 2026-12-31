using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request.Solution
{
    /// <summary>
    /// 构建开放能力
    /// </summary>
    public class BuildTemplateRequest
    {
        /// <summary>
        /// 当次请求操作人
        /// </summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }

        /// <summary>
        /// 发布原因 140字以内
        /// </summary>
        [JsonProperty("release_reason")]
        public string ReleaseReason { get; set; }


    }
}
