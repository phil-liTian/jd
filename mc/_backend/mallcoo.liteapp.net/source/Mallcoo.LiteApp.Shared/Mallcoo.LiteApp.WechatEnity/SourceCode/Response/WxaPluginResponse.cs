using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaPluginResponse : BaseResponse
    {
        public List<PluginData> plugin_list { get; set; }
    }

    public class PluginData
    {
        /// <summary>
        /// 插件 appid
        /// </summary>
        public string appid { get; set; }

        /// <summary>
        /// 插件申请状态  1-申请中 2-	申请通过 3-被拒绝  4-申请已超时
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 插件昵称
        /// </summary>
        public string nickname { get; set; }

        /// <summary>
        /// 插件头像
        /// </summary>
        public string headimgurl { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string reason { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public string version { get; set; }
    }
}
