using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.BaseInfo.Request
{
    /// <summary>
    /// 上传小程序用户隐私保护指引
    /// </summary>
    public class UploadprivacyextfileRequest : BaseRequest
    {
        public HttpContent content { get; set; }

        [JsonIgnore]
        public string privacyContent { get; set; }

        [JsonIgnore]
        public string MiniAppName { get; set; }
    }
}
