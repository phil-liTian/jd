using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 应用列表【获取小程序】
    /// </summary>
    public class AppletViewModel
    {
        /// <summary>
        /// key【PlatForm|AppID】
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 展示名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public string Version { get; set; }

    }
}