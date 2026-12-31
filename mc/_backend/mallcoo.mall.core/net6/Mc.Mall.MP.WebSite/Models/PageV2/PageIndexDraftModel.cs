using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 首页列表页Model
    /// </summary>
    public class PageIndexDraftModel
    {
        /// <summary>
        /// 页面ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 配置应用于哪个平台
        /// </summary>
        public PlatForm PlatForm { get; set; }
        /// <summary>
        /// 页面类型：首页、个人中心
        /// </summary>
        public PageType PageType { get; set; }
        /// <summary>
        /// 页面配置名称
        /// </summary>
        public string PageSettingName { get; set; }
        /// <summary>
        /// 用于标记草稿
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string PageDesc { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 版本【新增的都使用2.0版本】
        /// </summary>
        public int Verson { get; set; }

        /// <summary>
        /// 应用到已发布的数据
        /// </summary>
        public List<string> ApplyTo_Publish { get; set; }

        /// <summary>
        /// 应用到未发布的数据
        /// </summary>
        public List<string> ApplyTo_NotPublish { get; set; }

        /// <summary>
        /// 是否包含H5
        /// </summary>
        public int IsContainsH5 { get; set; }

        /// <summary>
        /// 应用到的【首页、小程序等等】
        /// </summary>
        public List<PageApplyPlatform> PageApplyPlatformList { get; set; }

    }
}