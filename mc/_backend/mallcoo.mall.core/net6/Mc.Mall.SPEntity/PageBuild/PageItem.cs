using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{

    /// <summary>
    /// 页面元素
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PageItem : IPageItem
    {
        /// <summary>
        /// 首页组件，目前有：首页导航、滚动屏、首页菜单、通用行组件等
        /// </summary>
        public PageAsse PageAsse { get; set; }

        /// <summary>
        /// 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
        /// </summary>
        public long PageAsseID { get; set; }

        [Obsolete]
        public string PageAsseName { get; set; }
    }

    public interface IPageItem
    {
        /// <summary>
        /// 首页组件，目前有：首页导航、滚动屏、首页菜单、通用行组件等
        /// </summary>
        PageAsse PageAsse { get; set; }
        /// <summary>
        /// 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
        /// </summary>
        long PageAsseID { get; set; }
    }

    /// <summary>
    /// 页面元素基类，设计用来方便页面提交数据：页面传入List<BasePageItem>，根据PageAsse判断属于哪种元素，在list中的次序就是页面展现的次序
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BasePageItem : BaseCommonEntity, IPageItem
    {
        /// <summary>
        /// 首页组件，目前有：首页导航、滚动屏、首页菜单、通用行组件等
        /// </summary>
        public PageAsse PageAsse { get; set; }
        /// <summary>
        /// 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
        /// </summary>
        public long PageAsseID { get; set; }

        /// <summary>
        /// 配置应用于哪个平台
        /// </summary>
        public PlatForm PlatForm { get; set; }
        /// <summary>
        /// 页面类型
        /// </summary>
        public PageType PageType { get; set; }

        /// <summary>
        /// 背景图
        /// </summary>
        public string BgPhoto { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 文字颜色
        /// </summary>
        public string FontColor { get; set; }
        /// <summary>
        /// 上边距
        /// </summary>
        public int MarginTop { get; set; }

        /// <summary>
        /// 左边距
        /// </summary>
        public int MarginLeft { get; set; }
        /// <summary>
        /// 右边距
        /// </summary>
        public int MarginRight { get; set; }
    }

    /// <summary>
    /// 草稿接口
    /// </summary>
    public interface IDraft
    {
    }
}
