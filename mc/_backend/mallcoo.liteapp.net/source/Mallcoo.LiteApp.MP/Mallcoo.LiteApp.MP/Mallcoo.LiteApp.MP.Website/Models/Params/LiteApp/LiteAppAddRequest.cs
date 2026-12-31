using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class LiteAppAddRequest
    {
        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 绑定商场
        /// </summary>
        public List<MallData> MallIs { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 开放平台小程序ID
        /// </summary>
        public long Op_TemplateID { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 小程序配置项
        /// </summary>
        public Dictionary<string, string> ConfigParams { get; set; }

        /// <summary>
        /// 提交的小程序版本
        /// </summary>
        public string CurrentVersion { get; set; }

        public bool IsJoinAutoUpgrade { get; set; }

        public int AutoUpgradeBatch { get; set; }

        public bool IsAppliedLivePlugin { get; set; }

        public VersionType VersionType { get; set; }
        public ReleaseType ReleaseType { get; set; }

        /// <summary>
        /// 小程序订单中心页面
        /// </summary>
        public string OrderCenterPage { get; set; }

        /// <summary>
        /// 过滤掉的插件
        /// </summary>
        public List<string> ExceptPlugins { get; set; }

    }
}