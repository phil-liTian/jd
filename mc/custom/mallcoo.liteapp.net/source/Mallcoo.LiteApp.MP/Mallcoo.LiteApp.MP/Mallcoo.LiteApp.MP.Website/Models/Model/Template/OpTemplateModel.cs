using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class OpTemplateModel
    {
        /// <summary>
        /// 被添加为模版的时间
        /// </summary>
        public string create_time { get; set; }

        /// <summary>
        /// 模版版本号，开发者自定义字段
        /// </summary>
        public string user_version { get; set; }

        /// <summary>
        /// 模版描述 开发者自定义字段
        /// </summary>
        public string user_desc { get; set; }

        /// <summary>
        /// 模版id
        /// </summary>
        public string template_id { get; set; }

        /// <summary>
        /// 开发者
        /// </summary>
        public string developer { get; set; }

        /// <summary>
        /// 原小程序
        /// </summary>
        public string source_miniprogram_appid { get; set; }

        /// <summary>
        /// 原小程序名称
        /// </summary>
        public string source_miniprogram { get; set; }
    }
    public class AppVersionInfoTemplateModel
    {
        public string bundle_id { get; set; }
        public string app_version { get; set; }
        public string version_description { get; set; }
        public string version_status { get; set; }
        public string create_time { get; set; }
    }

    /// <summary>
    /// 当前小程序的版本历史
    /// </summary>
    public class MiniAppVersionInfoModel
    {
        public List<AppVersionInfoTemplateModel> VersionList { get; set; }
        public long MiniAppId { get; set; }
        public string AppId { get; set; }
    }

}