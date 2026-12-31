using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 小程序支持插件列表查询
    /// </summary>
    public class GetPluginesPageModel
    {
        public Pager<GetPluginesPageEntity> Plugines { get; set; }
    }

    /// <summary>
    /// 小程序支持插件实体
    /// </summary>
    public class GetPluginesPageEntity
    {
     
        public long ID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 插件标记
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 差价appid
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        public string IsInternalText { get; set; }

        /// <summary>
        /// 插件状态
        /// </summary>
        public string PluginStateText { get; set; }

        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 插件appid
        /// </summary>
        public string Export { get; set; }
    }

}