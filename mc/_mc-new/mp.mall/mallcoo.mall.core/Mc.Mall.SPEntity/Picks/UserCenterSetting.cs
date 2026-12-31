using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 个人中心配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserCenterSetting : BaseCommonEntity
    {
        /// <summary>
        /// 配置名称
        /// </summary>
        public string SettingName { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 是否为当前生效配置（主要用于标记草稿）
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 个人中心模板样式：1|无会员信息背景图、有会员卡图，2|有会员信息背景图、有会员卡图，3|有会员信息背景图、无会员卡图
        /// </summary>
        public int TemplateStyle { get; set; }

        /// <summary>
        /// 个人中心页面元素列表
        /// </summary>
        public List<UCBasePageItem> PageItemList { get; set; }

        /// <summary>
        /// 功能模块组
        /// </summary>
        public List<FunctionModule> FunctionList { get; set; }

        /// <summary>
        /// 会员信息
        /// </summary>
        public UserInfoModule UserInfo { get; set; }

        /// <summary>
        /// 会员卡
        /// </summary>
        public UserCardModule UserCard { get; set; }

        /// <summary>
        /// 全局设置
        /// </summary>
        public PageGlobalSetting GlobalSetting { get; set; }
        /// <summary>
        /// 富文本组件列表
        /// </summary>
        public List<UCArticlePageItem> ArticleList { get; set; }
        /// <summary>
        /// 自定义组件列表
        /// </summary>
        public List<UCCustomPageItem> CustomList { get; set; }

        public List<string> RowList { get; set; }

        public UserCenterSetting()
        {
            //GlobalSetting = new PageGlobalSetting();
            PageItemList = new List<UCBasePageItem>();
            FunctionList = new List<FunctionModule>();
            ArticleList = new List<UCArticlePageItem>();
            CustomList = new List<UCCustomPageItem>();
            RowList = new List<string>();
        }
    }

    /// <summary>
    /// 功能模块
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FunctionModule: UCBasePageItem, ISysfunctionRes
    {
        /// <summary>
        /// 列表中的序号，从1开始递增
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 样式
        /// </summary>
        public FunctionStyle FunctionStyle { get; set; }
        /// <summary>
        /// 每行按钮个数，0就是自动
        /// </summary>
        public int ButtonNumPerRow { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图标URL
        /// </summary>
        public string IconURL { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int IconWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int IconHeight { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }

        /// <summary>
        /// 内容类型：url:跳转URL|sysfunc：系统功能
        /// </summary>
        [Obsolete]
        public string CmsType { get; set; }
        /// <summary>
        /// 功能URL （系统功能最终也会转换成url存储在这里）
        /// </summary>
        [Obsolete]
        public string FuntionURL { get; set; }
        /// <summary>
        /// 具体系统功能，null表示非系统功能
        /// </summary>
        [Obsolete]
        public ActivityType? ActivityType { get; set; }

        /// <summary>
        ///排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 功能列表项
        /// </summary>
        public List<FunctionModule> FuncItemList { get; set; }

        public FunctionModule()
        {
            PageItemType = UCPageItemType.FunctionModel;
        }
    }



    /// <summary>
    /// 个人中心页面组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UCBasePageItem : IPageItem
    {
        public PageAsse PageAsse { get; set; }
        /// <summary>
        /// 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
        /// </summary>
        public long PageAsseID { get; set; }

        /// <summary>
        /// 个人中心页面组件类型
        /// </summary>
        public UCPageItemType? PageItemType { get; set; }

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
    /// 会员信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserInfoModule : UCBasePageItem
    {
        /// <summary>
        /// 会员信息样式（1左头像无底图、2左头像加底图、3中头像加底图）
        /// </summary>
        public int UserInfoStyle { get; set; }
        /// <summary>
        /// 会员信息背景图类型
        /// </summary>
        [Obsolete]
        public UserInfoBgType BgType { get; set; }
        /// <summary>
        /// 会员信息背景图
        /// </summary>
        public string UserInfoBgPhoto { get; set; }
        /// <summary>
        /// 登录后是否显示会员卡卡样,true为显示
        /// </summary>
        public bool? HasCardBg { get; set; }
        /// <summary>
        /// 会员信息中的按钮列表，收藏店铺、新消息、签到这三个按钮，此前的数据为null显示全部。
        /// 新功能保存之后就算全部隐藏也是有数据的，只是display=false而已
        /// </summary>
        public List<UserInfoButton> ButtonList { get; set; }
        public UserInfoModule()
        {
            PageItemType = UCPageItemType.UserInfo;
        }
    }

    /// <summary>
    /// 会员信息按钮
    /// </summary>
    public class UserInfoButton
    {
        /// <summary>
        /// 按钮类型
        /// </summary>
        public UserInfoButtonType ButtonType { get; set; }
        /// <summary>
        /// true显示,false隐藏
        /// </summary>
        public bool Display { get; set; }
    }

    /// <summary>
    /// 会员卡
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserCardModule : UCBasePageItem
    {
        /// <summary>
        /// 会员卡样式（1大图、2小图标）
        /// </summary>
        public int UserCardStyle { get; set; }

        public UserCardModule()
        {
            PageItemType = UCPageItemType.UserCard;
        }
    }

    /// <summary>
    /// 富文本组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UCArticlePageItem : UCBasePageItem
    {
        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }

        public UCArticlePageItem()
        {
            PageItemType = UCPageItemType.Article;
        }
    }
    /// <summary>
    /// 自定义组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UCCustomPageItem : UCBasePageItem
    {
        /// <summary>
        /// CustomPageItem表的ID
        /// </summary>
        public long ID { get; set; }

        public UCCustomPageItem()
        {
            PageItemType = UCPageItemType.Custom;
        }
    }
}
