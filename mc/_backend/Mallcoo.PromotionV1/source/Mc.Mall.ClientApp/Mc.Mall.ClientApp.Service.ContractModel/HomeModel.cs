using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 首页
    /// </summary>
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

    public class HomeIndexRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 开放平台
        /// </summary>
        public PlatForm PlatForm { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 页面类型（首页、个人中心）
        /// </summary>
        public PageType PageType { get; set; }
    }

    public class IndexHeadModel
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场图标
        /// </summary>
        public string Logo { get; set; }
    }

    public class IndexNavigatorRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 首页模板数据返回
    /// </summary>
    public class HomeIndexAllResponse : ResponseModel<HomeModel>
    {

    }

    /// <summary>
    /// 首页结构
    /// </summary>
    public class IndexPageResponse : ResponseModel<IndexPage>
    {

    }

    /// <summary>
    /// 导航条
    /// </summary>
    public class IndexNavigatorResponse : ResponseModel<IndexNavigator>
    {

    }

    /// <summary>
    /// 首页菜单
    /// </summary>
    public class IndexMenuResponse : ResponseModel<List<IndexMenu>>
    {

    }

    public class TempleteActivityModel : TempleteActivity
    {
        public string Url { get; set; }

        public TempleteActivityModel()
        {

        }

        public TempleteActivityModel(TempleteActivity ta)
        {
            IconMore = ta.IconMore;
            NameMore = ta.NameMore;
            ActivityInfoList = ta.ActivityInfoList;
            CategoryID = ta.CategoryID;
            CategoryName = ta.CategoryName;
            CreateTime = ta.CreateTime;
            Creator = ta.Creator;
            CreatorID = ta.CreatorID;
            FontColor = ta.FontColor;
            Height = ta.Height;
            Icon = ta.Icon;
            ID = ta.ID;
            IsDisplayMore = ta.IsDisplayMore;
            IsDisplayTitle = ta.IsDisplayTitle;
            IsWxcImport = ta.IsWxcImport;
            MallID = ta.MallID;
            MallName = ta.MallName;
            Name = ta.Name;
            Rank = ta.Rank;
            ShopID = ta.ShopID;
            ShopName = ta.ShopName;
            Status = ta.Status;
            SubCategoryID = ta.SubCategoryID;
            SubCategoryName = ta.SubCategoryName;
            TargetPageType = ta.TargetPageType;
            TempleteID = ta.TempleteID;
            TempleteName = ta.TempleteName;
            Type = ta.Type;
            UpdateTime = ta.UpdateTime;
            Updator = ta.Updator;
            UpdatorID = ta.UpdatorID;
            Width = ta.Width;
            Url = ta.Url;
        }
    }

    /// <summary>
    /// 首页活动模板（活动、团购、特卖、美食）
    /// </summary>
    public class TempleteActivityListResponse : ResponseModel<List<TempleteActivity>>
    {

    }

    public class PhotoInfoModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }

        public long ID { get; set; }
        /// <summary>
        /// 跳转后的页面类型
        /// </summary>
        public TargetPageType TargetPageType { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActivityType ActivityType { get; set; }

        public string Photo { get; set; }

        public string Url { get; set; }

        public string ActivityName { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string Content { get; set; }

        public long CategoryID { get; set; }

        public long SubCategoryID { get; set; }

        public string Remark { get; set; }
    }

    public class FocusPhotoModel : BasePageItem
    {
        /// <summary>
        /// 滚屏集样式
        /// </summary>
        public PageFocusPhotoStyle? FocusPhotoStyle { get; set; }
        /// <summary>
        /// 是否开启弧形
        /// </summary>
        public bool IsBow { get; set; }

        public List<PhotoInfoModel> PhotoInfoList { get; set; }
        /// <summary>
        /// 显示宽度
        /// </summary>
        public double DisplayWidth { get; set; }
        /// <summary>
        /// 显示高度
        /// </summary>
        public double DisplayHeight { get; set; }
        /// <summary>
        /// 首页组件，目前有：首页导航、滚动屏、首页菜单、模板图文等
        /// </summary>
        public PageAsse PageAsse { get; set; }
        public FocusPhotoModel()
        {
            PhotoInfoList = new List<ContractModel.PhotoInfoModel>();
        }
    }
    /// <summary>
    /// 首页滚屏数据
    /// </summary>
    public class FocusPhotosListResponse : ResponseModel<FocusPhotoModel>
    {

    }

    /// <summary>
    /// 商场影院
    /// </summary>
    public class MovieCinemaModel
    {
        /// <summary>
        /// 影院商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 影院商户名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 品牌log
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 影院配置类型(访问自己接口|0,访问webView|1)
        /// </summary>
        public MovieCinemaType MovieCinemaType { get; set; }

        /// <summary>
        /// webView访问地址(只有配置类型为webview时才会有值)
        /// </summary>
        public string WebViewUrl { get; set; }
    }

    /// <summary>
    /// 商场里面的电影院配置数据
    /// </summary>
    public class MovieCinemaListResponse : ResponseModel<List<MovieCinemaModel>>
    {
        public int Count { get; set; }
    }


    /// <summary>
    /// 导航条
    /// </summary>
    public class IndexNavigatorModel
    {
        #region 左侧功能
        /// <summary>
        /// 首页导航左侧功能样式
        /// </summary>
        public PageNaviLeftStyle NaviLeftStyle { get; set; }
        /// <summary>
        /// 左侧功能对齐：1|左，2|中
        /// </summary>
        public int NaviLeftAlign { get; set; }
        /// <summary>
        /// 首页导航左侧功能图片
        /// </summary>
        public string NaviLeftPhoto { get; set; }
        /// <summary>
        /// 首页导航左侧功能文本内容
        /// </summary>
        public string NaviLeftText { get; set; }
        #endregion

        #region 右侧功能
        /// <summary>
        /// 首页导航右侧功能样式
        /// </summary>
        public PageNaviRightStyle NaviRightStyle { get; set; }
        /// <summary>
        /// 选自定义按钮之后的具体功能：1|扫一扫，2|个人中心
        /// </summary>
        public int NaviRightCustomerButton { get; set; }
        /// <summary>
        /// 首页导航右侧功能--图片
        /// </summary>
        public string NaviRightPhoto { get; set; }
        /// <summary>
        /// 首页导航右侧功能--图片对应的系统功能ID
        /// </summary>
        public long NaviRightSysfunctionResID { get; set; }
        /// <summary>
        /// 首页导航右侧功能--跳转URL
        /// </summary>
        public string NaviRightSysfunctionUrl { get; set; }

        #endregion

        #region 导航悬浮

        /// <summary>
        /// 是否开启导航悬浮
        /// </summary>
        public bool IsNaviFloat { get; set; }

        #endregion

        #region 侧边栏
        /// <summary>
        /// 是否开启侧边栏
        /// </summary>
        public bool HasSideBar { get; set; }
        /// <summary>
        /// 侧边栏样式
        /// </summary>
        public PageSideBar? SideBar { get; set; }

        /// <summary>
        /// 是否竖向导航
        /// </summary>
        public bool? IsVertical { get; set; }

        /// <summary>
        /// 是否自定义侧边栏菜单图标，false为默认
        /// </summary>
        public bool IsCustomerSideBarMenuIcon { get; set; }
        /// <summary>
        /// 侧边栏菜单打开图标
        /// </summary>
        public string SideBarOpenIcon { get; set; }
        /// <summary>
        /// 侧边栏菜单关闭图标
        /// </summary>
        public string SideBarCloseIcon { get; set; }

        /// <summary>
        /// 侧边栏顶部样式
        /// </summary>
        public PageSideBarTopStyle? SideBarTopStyle { get; set; }

        /// <summary>
        /// 顶部图片
        /// </summary>
        public string SideBarTopPhoto { get; set; }

        public PageSideBarButtonStyle SideBarButtonStyle { get; set; }

        /// <summary>
        /// 功能按钮列表
        /// </summary>
        public List<FunctionButtonModel> SideBarButtonList { get; set; }
        #endregion
    }

    /// <summary>
    /// 系统功能按钮
    /// </summary>
    public class FunctionButtonModel
    {
        /// <summary>
        /// 列表中的序号，从1开始递增
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片URL
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 图片宽度
        /// </summary>
        public double PhotoWidth { get; set; }
        /// <summary>
        /// 图片高度
        /// </summary>
        public double PhotoHeight { get; set; }

        /// <summary>
        /// 图片标题（首页侧边栏有图片标题的应用）
        /// </summary>
        public string PhotoForName { get; set; }

        /// <summary>
        ///排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能资源URL
        /// </summary>
        public string SysfunctionResUrl { get; set; }

        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }


    #region pagebuild Row

    public class RowIndexModel : BasePageItem
    {
        /// <summary>
        /// 模板ID。AppTemplete表的ID
        /// </summary>
        public long TemplateID { get; set; }
        /// <summary>
        /// 模板指定class，用于模板样式控制，如temp1
        /// </summary>
        public string TmplClass { get; set; }

        /// <summary>
        /// Row级别的CSS属性集，目前有上边距、左右边距、图片间隔。（在模板中，此为编辑项集）
        /// </summary>
        public List<AttributeIndexModel> Attributes { get; set; }

        /// <summary>
        /// 块集合。Block对应thumb（div class="thumb"）
        /// </summary>
        public List<BlockIndexModel> Blocks { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

       public  RowIndexModel() { }
    }



    /// <summary>
    /// 块。Block对应thumb（div class="thumb"）
    /// </summary>
    public class BlockIndexModel
    {
        /// <summary>
        /// 参数集。编辑项集，标题/副标题/备注/图片/链接等。
        /// 列表中同一VariableType仅出现一次
        /// </summary>
        public List<VariableIndexModel> Variables { get; set; }

        /// <summary>
        /// block类型，静态结构、动态结构、标题结构等
        /// </summary>
        public BlockType BlockType { get; set; }


        /// <summary>
        /// 图文内容，单图文只有一条数据，动态列表有一条或多条数据
        /// </summary>
        public List<ContentIndexModel> Contents { get; set; }
    }

    /// <summary>
    /// 图文内容
    /// </summary>
    public class ContentIndexModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 图片（宽）
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// 图片（高）
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// C端展现展现的图片宽
        /// </summary>
        public int DisplayWidth { get; set; }

        /// <summary>
        /// C端展现展现的图片高
        /// </summary>
        public int DisplayHeight { get; set; }

        #region 打开内容
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        #endregion

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 倒计时结束时间
        /// </summary>
        public DateTime? CountDownTime { get; set; }
        /// <summary>
        /// 链接地址
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 内容项参数，控制存在哪些编辑项，编辑项默认值、约束（如可图片尺寸）
    /// </summary>
    public class VariableIndexModel
    {
        /// <summary>
        ///内容项，Title/SubTitle/Remark/Img等等
        /// </summary>
        public VariableType VarType { get; set; }

        /// <summary>
        /// 内容项CSS属性集
        /// </summary>
        public List<AttributeIndexModel> Attributes { get; set; }

        /// <summary>
        /// 图片约束
        /// </summary>
        public ImgConstraintIndexModel ImgConstraint { get; set; }
    }

    /// <summary>
    /// CSS属性
    /// 非CSS属性不建议保存在此处
    /// </summary>
    public class AttributeIndexModel
    {
        /// <summary>
        /// 属性名。margin-top/margin-left/margin-right/color/font-size/自定义组合样式（图片分割）等等
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 属性值（在模板中，这个就是默认值）
        /// </summary>
        public string Value { get; set; }
    }

    /// <summary>
    /// 上传图片约束，限宽高、大小、约束说明等
    /// </summary>
    public class ImgConstraintIndexModel
    {
        /// <summary>
        /// whType宽高限制方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内；
        /// </summary>
        public ImgWhType WhType { get; set; }
        /// <summary>
        /// 限宽
        /// </summary>
        public int Width { get; set; }
        /// <summary>
        /// 限高
        /// </summary>
        public int Height { get; set; }
        /// <summary>
        /// 建议宽
        /// </summary>
        public int SugWidth { get; set; }
        /// <summary>
        /// 建议高
        /// </summary>
        public int SugHeight { get; set; }
        /// <summary>
        /// C端展现的图片宽
        /// </summary>
        public int DisplayWidth { get; set; }
        /// <summary>
        /// C端展现展现的图片高
        /// </summary>
        public int DisplayHeight { get; set; }
        /// <summary>
        /// 大小(MB)|小于1将显示为KB。比如要800KB，可以输入0.8
        /// </summary>
        public double Size { get; set; }
        /// <summary>
        /// 自定义约束说明，空值将采用自动生成
        /// </summary>
        public string Remark { get; set; }
    }

    #endregion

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
}
