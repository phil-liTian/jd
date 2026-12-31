using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Request
{
    /// <summary>
    /// 部署开放能力
    /// </summary>
    public class TiktokDeployTemplateRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [JsonProperty("mallId")]
        public long MallID { get; set; }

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

        /// <summary>
        /// 开发能力构建专用
        /// </summary>
        [JsonProperty(propertyName: "publish_id")]
        public string PublishId { get; set; }
    }
}
