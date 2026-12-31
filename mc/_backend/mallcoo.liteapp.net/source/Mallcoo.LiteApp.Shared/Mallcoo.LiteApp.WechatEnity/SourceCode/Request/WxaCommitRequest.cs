using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaCommitRequest : BaseRequest
    {
        /// <summary>
        /// 代码库中的代码模版ID
        /// </summary>
        public long template_id { get; set; }

        /// <summary>
        /// 第三方自定义的配置
        /// </summary>
        public string ext_json { get; set; }

        /// <summary>
        /// 代码版本号，开发者可自定义
        /// </summary>
        public string user_version { get; set; }

        /// <summary>
        /// 代码描述，开发者可自定义
        /// </summary>
        public string user_desc { get; set; }
    }
}
