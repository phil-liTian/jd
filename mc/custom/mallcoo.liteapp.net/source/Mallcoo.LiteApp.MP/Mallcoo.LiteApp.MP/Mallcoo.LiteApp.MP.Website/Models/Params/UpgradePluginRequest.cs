using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class UpgradePluginRequest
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
        /// 升级版本号
        /// </summary>
        public string Version { get; set; }
    }
}