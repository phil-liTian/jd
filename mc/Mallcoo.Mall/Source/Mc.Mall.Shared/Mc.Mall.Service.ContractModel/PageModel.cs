using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{

    public class HomeModel
    {
        /// <summary>
        /// 页面基本配置
        /// </summary>
        public IndexPageModel IndexPage { get; set; }

        /// <summary>
        /// 所有组件的Html
        /// </summary>
        public List<string> HtmlList { get; set; }
    }

    public class IndexPageModel
    {
        /// <summary>
        ///自增主键
        /// </summary> 
        public long ID { get; set; }

        /// <summary>
        /// 配置应用于哪个平台
        /// </summary>
        public PlatForm PlatForm { get; set; }

        /// <summary>
        /// 首页模板样式
        /// </summary>
        public PageTemplateStyle PageTemplateStyle { get; set; }
        /// <summary>
        /// 首页配置名称
        /// </summary>
        public string PageSettingName { get; set; }

        /// <summary>
        /// 第三方首页
        /// </summary>
        public string ThirdIndexUrl { get; set; }

        /// <summary>
        /// 固底菜单
        /// </summary>
        public BottomMenuModel BottomMenu { get; set; }
        /// <summary>
        /// 会员卡
        /// </summary>
        public UserCardPageItem UserCard { get; set; }
        /// <summary>
        /// 页面元素集合
        /// </summary>
        public List<PageItem> PageItemList { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 是否为当前生效配置（主要用于标记草稿）
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 滚屏是否是全屏
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 全局设置
        /// </summary>
        public PageGlobalSetting GlobalSetting { get; set; }
    }
    public class BottomMenuModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片URL
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int PhotoWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int PhotoHeight { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能资源URL
        /// </summary>
        public string SysfunctionResUrl { get; set; }
        /// <summary>
        /// 系统功能结果描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 背景色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 文字颜色
        /// </summary>
        public string FontColor { get; set; }

        /// <summary>
        /// 列表项
        /// </summary>
        public List<BottomMenuModel> ItemList { get; set; }
    }

    public class PageGlobalSetting
    {
        /// <summary>
        /// 背景色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BgPhoto { get; set; }
        /// <summary>
        /// 是否开启灰白主题
        /// </summary>
        public bool IsGrayTheme { get; set; }
        /// <summary>
        /// 是否显示home键，默认显示[0、显示；1、不显示;]
        /// </summary>
        public int IsTurnOnHomeBtn { get; set; } = 0;
    }

    public class UserCardPageItem : BasePageItem
    {
        /// <summary>
        /// 会员卡样式（1大图、2小图标）
        /// </summary>
        public int UserCardStyle { get; set; }
        public UserCardPageItem()
        {
            PageAsse = PageAsse.UC_UserCard;
        }
    }


    public class PageItem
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

    public class BasePageItem
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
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
}
