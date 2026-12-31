using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Request
{

    /// <summary>
    /// 开放能力配置
    /// </summary>
    public class TiktokSetTemplateRequest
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
        /// 解决方案ID  实现配置界面进入解决方案详情页获取
        /// </summary>
        [JsonProperty("solution_id")]
        public string SolutionId { get; set; }

    }
}
