using Mc.Mall.Enum.PageBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 页面设置展示实体
    /// </summary>
    public class PageSettingModel
    {
        /// <summary>
        /// 页面ID
        /// </summary>
        public long PageID { get; set; }
        /// <summary>
        /// 页面名称
        /// </summary>
        public string PageName { get; set; }
        /// <summary>
        /// 页面描述
        /// </summary>
        public string PageDesc { get; set; }
        /// <summary>
        /// 页面类型
        /// </summary>
        public int PageType { get; set; }
        /// <summary>
        /// 绑定页面的key值集合
        /// </summary>
        public List<string> ApplyKeyList { get; set; }

        /// <summary>
        /// 已经绑定得数据
        /// </summary>
        public List<string> BindingKeyList { get; set; }
    }

    /// <summary>
    /// 页面设置入参
    /// </summary>
    public class PageSettingParam
    {
        /// <summary>
        /// 页面ID
        /// </summary>
        public long PageID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 页面标题
        /// </summary>
        public string PageName { get; set; }

        /// <summary>
        /// 页面备注
        /// </summary>
        public string PageDesc { get; set; }

        /// <summary>
        /// 发布的页面
        /// </summary>
        public PageType PageType { get; set; }

        /// <summary>
        /// 绑定的应用数据
        /// </summary>
        public List<string> BindingApplication { get; set; }

    }

    /// <summary>
    /// 拷贝数据入参
    /// </summary>
    public class CopyPageParam
    {
        /// <summary>
        /// 页面ID
        /// </summary>
        public long PageID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        public string SettingName { get; set; }

        /// <summary>
        /// 复制的应用到数据
        /// </summary>
        public List<string> ApplyGUIDList { get; set; }
    }
}