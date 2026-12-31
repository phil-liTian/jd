using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 首页模块配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IndexPage : BaseCommonEntity
    {
        /// <summary>
        /// 配置应用于哪个平台
        /// </summary>
        public PlatForm PlatForm { get;set;}
        /// <summary>
        /// 页面类型：首页、个人中心
        /// </summary>
        public PageType PageType { get; set; }

        /// <summary>
        /// 首页模板样式
        /// </summary>
        public PageTemplateStyle PageTemplateStyle { get; set; }
        /// <summary>
        /// 首页配置名称
        /// </summary>
        public string PageSettingName { get; set; }

        /// <summary>
        /// 全局设置
        /// </summary>
        public PageGlobalSetting GlobalSetting { get; set; }

        /// <summary>
        /// 第三方首页
        /// </summary>
        public string ThirdIndexUrl { get; set; }

        /// <summary>
        /// 是否全屏，当存在全屏滚屏时为true，否则为false
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 页面元素集合
        /// </summary>
        public List<PageItem> PageItemList { get; set; }

        /// <summary>
        /// 固底菜单
        /// </summary>
        public BottomMenu BottomMenu { get; set; }
        /// <summary>
        /// 会员信息
        /// </summary>
        public UserInfoPageItem UserInfo { get; set; }

        /// <summary>
        /// 会员卡
        /// </summary>
        public UserCardPageItem UserCard { get; set; }

        /// <summary>
        /// 付费会员卡
        /// </summary>
        public UserCardPlusPageItem UserCardPlus { get; set; }

        /// <summary>
        /// 电商推广
        /// </summary>
        public ECommercePageItem ECommerce { get; set; }

        /// <summary>
        /// 电商团购
        /// </summary>
        public TuanSeckillPageItem TuanSeckill { get; set; }

        /// <summary>
        /// 电商秒杀
        /// </summary>
        public SeckillPageItem Seckill { get; set; }

        /// <summary>
        /// 电商普通秒杀
        /// </summary>
        public GeneralSeckillPageItem GeneralSeckill { get; set; }

        /// <summary>
        /// 电商浮标
        /// </summary>
        public BuoyPageItem Buoy { get; set; }

        /// <summary>
        /// 会员卡片
        /// </summary>
        public MemberPageItem Member { get; set; }
        /// <summary>
        /// 商品2.0
        /// </summary>
        //public List<ShopGoodsPageItem> ShopGoods { get; set; }

        /// <summary>
        /// 电商商户列表
        /// </summary>
        public MerchantPageItem Merchant { get; set; }

        /// <summary>
        /// 辅助空白组件
        /// </summary>
        public List<EmptyPageItem> EmptyPageItems { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 是否为当前生效配置（主要用于标记草稿）
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 针对特殊商场存在多个小程序 用AppId区分
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 版本【新增的都使用2.0版本】
        /// </summary>
        public int Verson { get; set; }

        /// <summary>
        /// 应用到的【首页、小程序等等】
        /// </summary>
        public List<PageApplyPlatform> PageApplyPlatformList { get; set; }

        /// <summary>
        /// 页面描述
        /// </summary>
        public string PageDesc { get; set; }
        /// <summary>
        /// 草稿箱ID
        /// </summary>
        public long DraftID { get; set; }
        /// <summary>
        /// 小程序登录配置
        /// </summary>
        public List<AppletTempForm> AppletLoginConfigs { get; set; }

        /// <summary>
        /// 构造 
        /// </summary>
        public IndexPage()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            PageApplyPlatformList = new List<PageApplyPlatform>();
            PageItemList = new List<PageItem>();
            GlobalSetting = new PageGlobalSetting();
            DraftID = 0;
        }
    }
    /// <summary>
    /// 小程序登录配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppletTempForm
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
         public string AppletAppId { get; set; }
        /// <summary>
        /// 小程序名称
        /// </summary>
        public string AppletAppName { get; set; }
        /// <summary>
        /// 是否开启微信快捷登录
        /// </summary>
        public bool IsOpenQuickLogin { get; set; }

    }

    /// <summary>
    /// 页面应用到
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PageApplyPlatform
    {
        /// <summary>
        /// 唯一值 2020-07-10 修改 不管此字段
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 平台
        /// </summary>
        public PlatForm PlatForm { get; set; }

        /// <summary>
        /// 页面类型
        /// </summary>
        public PageType PageType { get; set; }

        /// <summary>
        /// 页面状态【0、未上架；1、已上架;；2、删除；】2020-07-10 修改 不管此字段
        /// </summary>
        public int PageStatus { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
    }

    /// <summary>
    /// 全局设置
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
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
        /// 小程序收藏
        /// </summary>
        public bool IsCollect { get; set; }
        /// <summary>
        /// 是否开启灰白主题
        /// </summary>
        public bool IsGrayTheme { get; set; }
        /// <summary>
        /// 是否显示home键，默认显示[0、显示；1、不显示;]
        /// </summary>
        public int IsTurnOnHomeBtn { get; set; } = 0;
    }
}
