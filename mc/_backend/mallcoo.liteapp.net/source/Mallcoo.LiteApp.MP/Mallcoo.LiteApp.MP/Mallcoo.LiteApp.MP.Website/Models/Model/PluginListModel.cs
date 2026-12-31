using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class PluginListModel
    {
        /// <summary>
        /// 插件名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 插件标记
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 插件appid
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 导出文件
        /// </summary>
        public string Export { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 当前版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 申请状态
        /// </summary>
        public int PluginApplyState { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 申请状态值
        /// </summary>
        public string PluginApplyStateText { get; set; }

        public bool IsInternal { get; set; }

        public bool CanUpgrade { get; set; }

        /// <summary>
        /// 是否被排除
        /// </summary>
        public bool IsExcept { get; set; }
    }

    public class PluginExtData
    {
        public string Version { get; set; }
        public string Provider { get; set; }
    }
}