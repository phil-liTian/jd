using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    public static class Util
    {
        #region User

        private const string Prefix_User = "cuser_"; //client user
        public const string User = Util.Prefix_User + "User:";
        public const string UserToken = Util.Prefix_User + "Token:";

        #endregion

        #region IndexPage 首页配置
        public const string IndexPage = "indexpage:";
        public const string IndexPage_Ali = "indexpage_ali:";
        public const string IndexPageJson = "indexpagejson:";
        public const string IndexMallJson = "indexmalljson:";
        public const string IndexGlobalJson = "indexglobaljson:";
        #endregion

        #region PageTheme

        private const string Prefix_Theme = "theme_"; //client user
        public const string Theme_Page = Util.Prefix_Theme + "Page:";

        #endregion

        #region UserCenterSetting
        public const string UserCenterSetting = "usercentersetting:";
        #endregion

        #region MallCardSetting
        public const string MallCardSetting = "mallcardsetting:";

        #endregion

        #region Api3rdMallCard code by ChenZhuoJie

        /// <summary>
        /// api 3rdmallcard
        /// </summary>
        public const string Prefix_Api3rdMallCard = "Api3rdMallCard:";

        #endregion

        #region Park

        private const string Prefix_Park = "park_"; //park
        public const string Park_MemberRight = Util.Prefix_Park + "MebR:"; //ParkMemberRight
        public const string Park_Warning = Util.Prefix_Park + "Warning:"; //ParkWarning
        public const string Park_LoginToken = Util.Prefix_Park + "LoginToken:"; //ParkWarning
        public const string Park_Pay = Util.Prefix_Park + "Pay:"; //ParkPay
        public const string Park_Discount = Util.Prefix_Park + "ParkDiscount:"; //ParkDiscount

        #endregion

        #region 商场扩展信息配置
        public const string Prefix_MallExtentionConfig = "MallExtentionConfig:";

        #endregion

        #region 微信会员卡开卡组件url
        /// <summary>
        /// 微信会员卡开卡组件url
        /// </summary>
        public const string WX_MemberCardActivateUrl = "WX_MemberCardActivateUrl:";

        #endregion

        #region 微信会员卡进入会员卡事件处理
        /// <summary>
        /// 微信会员卡开卡组件url
        /// </summary>
        public const string WX_UpdateUserMemberCard = "WX_UpdateUserMemberCard:";

        #endregion

        #region 微信opservice

        #region 微信AccessToken相关
        /// <summary>
        /// 第三方平台Component_AccessToken，用于获取公众号AAToken、UserToken等。
        /// {0}|openAppID（第三方平台appID）
        /// </summary>
        public const string WX_CAToken = "WX_CAToken_{0}";
        /// <summary>
        /// 公众号第三方授权方式AccessToken。
        /// {0}|openAppID，{1}|mallID
        /// </summary>
        public const string WX_AAToken = "WX_AAToken_{0}:{1}";
        /// <summary>
        /// 公众号直接授权方式AccessToken。
        /// {0}是appID
        /// </summary>
        public const string WX_AccessToken = "WX_AccessToken:{0}";
        /// <summary>
        /// 用于调用JS API的临时票据。
        /// {0}|type（目前都是jsapi），{1}|appID
        /// </summary>
        public const string WX_JsApiTicket = "WX_JsApiTicket_{0}:{1}";

        /// <summary>
        /// 微信小程序第三方授权方式AccessToken，0|openAppID,1|小程序appID
        /// </summary>
        public const string WX_MiniAAToken = "WX_MiniAAToken_{0}:{1}";

        #endregion
        #region 微信AppID与MallID映射关系
        /// <summary>
        /// 微信AppID与MallID映射关系，0|微信appID
        /// </summary>
        public const string WX_AppIDMallID = "WX_AppIDMallID:{0}";
        #endregion

        #region 微信公众号相关信息
        /// <summary>
        /// 微信公众号基本信息，0|MallID
        /// </summary>
        public const string WX_AppInfoCache = "WX_AppInfoCache:{0}";
        /// <summary>
        /// 多商场共用同一微信公众号，0|MallID，返回值是微信公众号所在的主MallID
        /// </summary>
        public const string WX_ShareAppCache = "WX_ShareAppCache:{0}";
        /// <summary>
        /// 用于检查opservice可否访问redis
        /// </summary>
        public const string WX_Testing = "WX_Testing:{0}";
        #endregion

        #region 微信回调事件排重
        /// <summary>
        /// 微信回调事件排重
        /// </summary>
        public const string Prefix_WX_CallbackDuplicateCache = "WX_CallbackDuplicate:{0}";
        #endregion

        /// <summary>
        /// 微信opservice的appsettings
        /// </summary>
        public const string Prefix_WX_OpserviceAppSettings = "WX_OpserviceAppSettings:{0}";
        #endregion

        #region 影院相关
        /// <summary>
        /// 影院海报
        /// </summary>
        public const string Prefix_MoviePoster = "MoviePoster:";

        /// <summary>
        /// 影片排片
        /// </summary>
        public const string Prefix_MoviePlan = "MoviePlan:";
        #endregion

        #region 任务分配
        /// <summary>
        ///  任务人员分配队列
        /// </summary>
        public const string Prefix_WorkerQueue = "WorkerQueue:";
        #endregion

        #region 商场巡检
        /// <summary>
        /// 商场巡检任务
        /// </summary>
        public const string Prefix_MallInspectionTask = "MallInspectionTask:";
        #endregion

        #region 小程序
        /// <summary>
        /// 小程序登陆session
        /// </summary>
        public const string Prefix_MiniProgramSession = "MiniProgramSession:";
        #endregion

        #region 发票中心
        /// <summary>
        /// 发票中心商场配置信息
        /// </summary>
        public const string Prefix_InvoiceConfig = "InvoiceConfig:";
        #endregion

        #region 定制站点
        public const string Prefix_XtdBOCAuth = "XtdBOCAuth:";
        #endregion

        #region 开放平台应用信息
        public const string Prefix_OpenPlatformAppList = "Custom_OpenPlatformAppList:";

        #endregion

        #region MP后台首页

        /// <summary>
        /// 统计模块
        /// </summary>
        public const string Prefix_MpIndexSummary = "MpIndexSummary:";
        #endregion

        #region {动态会员码}
        /// <summary>
        /// 用户与动态会员码关系
        /// </summary>
        public const string UserDynamicMemberNo = "UserDynamicMemberNo:";
        /// <summary>
        /// 会员卡号与动态会员码关系
        /// </summary>
        public const string CardNoDynamicMemberNo = "CardNoDynamicMemberNo:";
        #endregion
    }
}
