using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 升级插件
    /// </summary>
    public class UpdatePluginRequest
    {
        /// <summary>
        /// 插件的AppID
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 升级至版本号，要求此插件版本支持快速更新
        /// </summary>
        public string UserVersion { get; set; }
    }
}