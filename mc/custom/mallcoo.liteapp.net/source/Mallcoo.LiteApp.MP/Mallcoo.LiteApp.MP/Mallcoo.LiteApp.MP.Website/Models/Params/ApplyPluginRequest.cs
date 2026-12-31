using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ApplyPluginRequest
    {
        /// <summary>
        /// 插件的AppID
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }
    }
}