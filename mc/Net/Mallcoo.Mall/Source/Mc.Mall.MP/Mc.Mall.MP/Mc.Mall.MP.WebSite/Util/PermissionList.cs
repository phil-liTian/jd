using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 集团列表权限
        /// </summary>
        MallGroupList,
        /// <summary>
        /// 集团层商场列表权限
        /// </summary>
        MallGroupMallList,
        /// <summary>
        /// 商场列表
        /// </summary>
        MallList,
        /// <summary>
        /// 商场基础属性
        /// </summary>
        MallEdit,
        /// <summary>
        /// 商场高级属性查看
        /// </summary>
        MallConfigView,
        /// <summary>
        /// 商场高级属性
        /// </summary>
        MallConfig,
        /// <summary>
        /// 商场申请列表
        /// </summary>
        MallRegApplyList,
        /// <summary>
        /// 商场申请新建
        /// </summary>
        MallRegApplyEdit,
        /// <summary>
        /// 商场申请审核(销管审核)
        /// </summary>
        MallRegApplyAudit,
        /// <summary>
        /// 商场申请审核(项目审核)
        /// </summary>
        MallRegApplyAudit2,
        /// <summary>
        /// 商场申请审核(运营审核)
        /// </summary>
        MallRegApplyAudit3,


        /// <summary>
        /// 公告/新功能列表
        /// </summary>
        NewsList,
        /// <summary>
        /// 公告/新功能编辑
        /// </summary>
        NewsEdit,


        /// <summary>
        /// 场景二维码列表
        /// </summary>
        PQRSceneList,
        /// <summary>
        /// 场景二维码编辑
        /// </summary>
        PQRSceneEdit,

        /// <summary>
        /// 场景二维码编辑
        /// </summary>
        PQRSceneEditWe,
        /// <summary>
        /// 扫码记录列表
        /// </summary>
        PQRScanRecordList,
        /// <summary>
        /// 生成小程序码
        /// </summary>
        PQRBuild,

        /// <summary>
        /// 小票二维码列表
        /// </summary>
        cv_QRCodeList,
        /// <summary>
        /// 小票二维码编辑
        /// </summary>
        cv_QRCodeEdit,
        /// <summary>
        /// 小票二维码删除
        /// </summary>
        cv_QRCodeDel,
        /// <summary>
        /// 商户业态数据处理
        /// </summary>
        ShopCategoryPerEdit,
        /// <summary>
        /// 活动分类列表
        /// </summary>
        PromotionCategoryList,
        /// <summary>
        /// 活动分类编辑
        /// </summary>
        PromotionCategoryEdit,
        /// <summary>
        /// 活动优惠图片尺寸限制
        /// </summary>
        PromotionImageSizeEdit,
        /// <summary>
        /// 活动商户创建
        /// </summary>
        ActivityMerchantCreation,
        /// <summary>
        /// 商户活动审核
        /// </summary>
        MerchantReview,

        /// <summary>
        /// 活动列表
        /// </summary>
        PromotionList,
        /// <summary>
        /// 活动编辑
        /// </summary>
        PromotionEdit,

        /// <summary>
        /// 优惠列表
        /// </summary>
        DiscountList,
        /// <summary>
        /// 优惠编辑
        /// </summary>
        DiscountEdit,
        /// <summary>
        /// 优惠分类列表
        /// </summary>
        DiscountCategoryList,
        /// <summary>
        /// 优惠分类编辑
        /// </summary>
        DiscountCategoryEdit,

        /// <summary>
        /// 优惠编辑
        /// </summary>
        PreferentialEdit,
        /// <summary>
        /// 优惠列表
        /// </summary>
        PreferentialList,
        /// <summary>
        /// 活动编辑
        /// </summary>
        ActivityEdit,
        /// <summary>
        /// 活动列表
        /// </summary>
        ActivityList,

        /// <summary>
        /// 活动退款Excel
        /// </summary>
        PromotionRefundAmount,
        /// <summary>
        /// 活动报名列表
        /// </summary>
        PromotionSignList,
        /// <summary>
        /// 活动报名字段配置
        /// </summary>
        PromotionSignFieldList,

        /// <summary>
        /// 积分金额换算比例配置
        /// </summary>
        ActivityBonusScalerEdit,
        /// <summary>
        /// 是否展示数据
        /// </summary>
        ActivityCycleShow,
        /// <summary>
        /// 是否展示数据
        /// </summary>
        ActivityCycleEditShow,

        /// <summary>
        /// 活动订单列表
        /// </summary>
        ActivityOrderList,

        /// <summary>
        /// 活动退单列表
        /// </summary>
        ActivityRefundOrderList,
        /// <summary>
        /// 活动退单重试
        /// </summary>
        ActivityRefundTaskRepeat,

        /// <summary>
        /// 活动优惠规则管理
        /// </summary>
        ActivityConfigManage,


        /// <summary>
        /// 业态列表
        /// </summary>
        MallCategoryList,
        /// <summary>
        /// 业态编辑
        /// </summary>
        MallCategoryEdit,

        /// <summary>
        /// 导出业态列表
        /// </summary>
        ExportMallCategoryList,


        /// <summary>
        /// 街区配置列表
        /// </summary>
        BlockConfigList,
        /// <summary>
        /// 街区配置编辑
        /// </summary>
        BlockConfigEdit,
        /// <summary>
        /// 街区楼层配置列表
        /// </summary>
        BlockFloorConfigList,
        /// <summary>
        /// 街区楼层配置编辑
        /// </summary>
        BlockFloorConfigEdit,


        /// <summary>
        /// 评论列表
        /// </summary>
        CommentList,
        /// <summary>
        /// 评论编辑
        /// </summary>
        CommentEdit,

        /// <summary>
        /// 评论删除
        /// </summary>
        CommentDelete,

        /// <summary>
        /// 微信公共账号配置
        /// </summary>
        WeixinMpConfigEdit,
        /// <summary>
        /// 微信菜单列表
        /// </summary>
        WeixinMenuList,
        /// <summary>
        /// 微信菜单编辑
        /// </summary>
        WeixinMenuEdit,
        /// <summary>
        /// 微信默认回复
        /// </summary>
        WeixinDefaultReply,
        /// <summary>
        /// 微信默认回复编辑
        /// </summary>
        WeixinDefaultReplyEdit,
        /// <summary>
        /// 微信欢迎词
        /// </summary>
        WeixinSalutatorys,
        /// <summary>
        /// 微信欢迎词编辑
        /// </summary>
        WeixinSalutatorysEdit,
        /// <summary>
        /// 微信关键字回复列表
        /// </summary>
        WeixinKeywordsList,
        /// <summary>
        /// 微信关键字回复编辑
        /// </summary>
        WeixinKeywordsEdit,
        /// <summary>
        /// 微信素材列表
        /// </summary>
        WeixinTemplateList,
        /// <summary>
        /// 微信素材编辑
        /// </summary>
        WeixinTemplateEdit,
        /// <summary>
        /// 支付公众号授权
        /// </summary>
        WeixinPayMpEdit,
        /// <summary>
        /// 集团授权管理（暂时只有微信公众号授权）
        /// </summary>
        MallGroupAuthorize,

        /// <summary>
        /// 商家列表
        /// </summary>
        ShopList,
        /// <summary>
        /// 商家编辑
        /// </summary>
        ShopEdit,
        /// <summary>
        /// 商家删除
        /// </summary>
        ShopDelete,
        /// <summary>
        /// 商家批量导入编辑
        /// </summary>
        ShopBatchUpdate,
        /// <summary>
        /// 商户配置
        /// </summary>
        ShopConfig,
        /// <summary>
        /// 商户配置编辑
        /// </summary>
        ShopConfigEdit,
        /// <summary>
        /// 导出商户Logo
        /// </summary>
        ExportShopLogo,
        /// <summary>
        /// 首页配置
        /// </summary>
        IndexPage,
        /// <summary>
        /// 商家冻结
        /// </summary>
        ShopFrozen,
        /// <summary>
        /// 商家解冻(变为正常)
        /// </summary>
        ShopNormal,
        /// <summary>
        /// 商家自定义编号编辑
        /// </summary>
        ShopEditShopCode,

        /// <summary>
        /// 页面升级
        /// </summary>
        IndexPageUpGrade,
        /// <summary>
        /// 页面升级01
        /// </summary>
        IndexPageTYUpGrade,

        /// <summary>
        /// 口碑首页配置
        /// </summary>
        AliIndexPage,

        /// <summary>
        /// 滚动屏
        /// </summary>
        [Obsolete]
        FocusPhotos,
        /// <summary>
        /// 滚动屏编辑
        /// </summary>
        [Obsolete]
        FocusPhotosEdit,
        /// <summary>
        /// 首页菜单列表
        /// </summary>
        [Obsolete]
        IndexMenuList,
        /// <summary>
        /// 首页菜单编辑
        /// </summary>
        [Obsolete]
        IndexMenuEdit,
        /// <summary>
        /// 首页模块配置
        /// </summary>
        [Obsolete]
        TempleteActivityEdit,

        /// <summary>
        /// 意见反馈列表
        /// </summary>
        MallQAList,
        /// <summary>
        /// 意见反馈编辑
        /// </summary>
        MallQAEdit,
        /// <summary>
        /// 意见反馈删除
        /// </summary>
        MallQADelete,
        /// <summary>
        /// 页面配色查看
        /// </summary>
        PageTheme,
        /// <summary>
        /// 页面配色编辑
        /// </summary>
        PageThemeEdit,
        /// <summary>
        /// 个人中心配置
        /// </summary>
        UserCenterSetting,
        /// <summary>
        /// 大礼包查看
        /// </summary>
        GiftPackage,
        /// <summary>
        /// 大礼包编辑
        /// </summary>
        GiftPackageEdit,

        /// <summary>
        /// 菜系列表
        /// </summary>
        MallQueueConfig,
        /// <summary>
        /// 菜系编辑
        /// </summary>
        MallQueueConfigEdit,
        /// <summary>
        /// 商家排号列表
        /// </summary>
        ShopQueueConfigList,
        /// <summary>
        /// 商家排号编辑
        /// </summary>
        ShopQueueConfiEdit,

        /// <summary>
        /// 集团商场列表
        /// </summary>
        ProjectConfigList,
        /// <summary>
        /// 集团商场编辑
        /// </summary>
        ProjectConfigEdit,
        /// <summary>
        /// APP配置列表
        /// </summary>
        AppInfoList,
        /// <summary>
        /// APP配置编辑
        /// </summary>
        AppInfoEdit,
        /// <summary>
        /// APP信息关联列表
        /// </summary>
        ProjectAppList,
        /// <summary>
        /// APP信息关联编辑
        /// </summary>
        ProjectAppEdit,
        /// <summary>
        /// APP版本配置列表
        /// </summary>
        AppVersionList,
        /// <summary>
        /// APP版本配置编辑
        /// </summary>
        AppVersionEdit,
        /// <summary>
        /// APP开机广告列表
        /// </summary>
        APPAdvertisementList,
        /// <summary>
        /// APP开机广告编辑
        /// </summary>
        APPAdvertisementEdit,
        /// <summary>
        /// 集团商场APP开机广告列表
        /// </summary>
        GroupAPPAdvertisementList,
        /// <summary>
        /// 集团商场APP开机广告编辑
        /// </summary>
        GroupAPPAdvertisementEdit,

        /// <summary>
        /// 下载列表
        /// </summary>
        ExportExcelList,
        /// <summary>
        /// 配置标签
        /// </summary>
        ConfigLable,
        /// <summary>
        /// 打标签
        /// </summary>
        Labelled,
        /// <summary>
        /// 餐饮配置
        /// </summary>
        CateringConfig,

        /// <summary>
        /// 餐饮查看
        /// </summary>
        CateringView,
        /// <summary>
        /// 餐饮编辑
        /// </summary>
        CateringEdit,
        /// <summary>
        /// 意见反馈快捷回复列表
        /// </summary>
        MallQAFastReplyList,
        /// <summary>
        /// 意见反馈快捷回复编辑
        /// </summary>
        MallQAFastReplyEdit,

        /// <summary>
        /// 支付宝第三方授权列表
        /// </summary>
        AliAppAuthList,
        /// <summary>
        /// 支付宝第三方授权编辑
        /// </summary>
        AliAppAuthEdit,
        /// <summary>
        /// 支付宝小程序授权列表
        /// </summary>
        AlipayMiniAuthList,
        /// <summary>
        /// 支付宝小程序授权编辑
        /// </summary>
        AlipayMiniAuthEdit,

        /// <summary>
        /// 云闪付授权配置
        /// </summary>
        YunShanFuAppConfigEdit,

        /// <summary>
        /// 页面自定义组件（用于首页配置和个人中心配置）
        /// </summary>
        CustomPageItem,

        /// <summary>
        /// 多商场共用微信公众号
        /// </summary>
        WeixinShareApp,

        /// <summary>
        /// 微信小程序授权
        /// </summary>
        WeixinMiniAuth,

        /// <summary>
        /// 研发基础设施管理
        /// </summary>
        AdminMapFacilityConfig,
        /// <summary>
        /// 商场基础设置管理
        /// </summary>
        MapFacilityConfig,
        /// <summary>
        /// 基础数据列表
        /// </summary>
        BasicList,
        /// <summary>
        /// 基础数据编辑
        /// </summary>
        BasicEdit,

        #region 维保权限点
        /// <summary>
        /// 列表
        /// </summary>
        MaintenanceList,
        /// <summary>
        /// 编辑
        /// </summary>
        MaintenanceEdit,
        /// <summary>
        /// 审核
        /// </summary>
        MaintenanceAudit,
        /// <summary>
        /// 申请延期Or申请续保
        /// </summary>
        MaintenanceDelayed,
        /// <summary>
        /// 强制停用Or开启
        /// </summary>
        MaintenanceForcedDisuse,
        /// <summary>
        /// 导入
        /// </summary>
        MaintenanceImport,
        /// <summary>
        /// 调整维保时间
        /// </summary>
        ModifyMaintenance,
        /// <summary>
        /// 维保同步商场状态
        /// </summary>
        SyncMallStatus,
        #endregion

        #region 待处理事项
        /// <summary>
        /// 列表
        /// </summary>
        TodoList,
        /// <summary>
        /// 编辑
        /// </summary>
        TodoEdit,
        #endregion

        #region 静态模板配置
        ///<summary>
        ///模板列表
        ///</summary>
        TemplateList,
        ///<summary>
        ///编辑
        ///</summary>
        TemplateEdit,

        #endregion
        /// <summary>
        /// 审计（不包含业务）
        /// </summary>
        NoneBusiness,

        /// <summary>
        /// 新增编辑应用
        /// </summary>
        AddMallSite,

        /// <summary>
        /// 删除应用
        /// </summary>
        DeleteMallSite,

        /// <summary>
        /// 应用列表
        /// </summary>
        MallSiteList,
        /// <summary>
        /// 用户协议配置
        /// </summary>
        UserAgreementConfig,

        #region 省市区-区域管理
        /// <summary>
        /// 区域管理
        /// </summary>
        RegionList,

        /// <summary>
        /// 区域管理新增、编辑
        /// </summary>
        RegionEdit,
        /// <summary>
        /// 区域删除
        /// </summary>
        RegionDel,

        /// <summary>
        /// 省市区数据同步
        /// </summary>
        RegionSync,

        #endregion
        /// <summary>
        /// 集团下载列表
        /// </summary>
        ExportExcelGroupList,

        /// <summary>
        /// 查看状态修改记录
        /// </summary>
        StatusLogList,

        /// <summary>
        /// 修改商场状态 冻结/解冻
        /// </summary>
        UpdateMallStatus,

        /// <summary>
        /// 运营管理列表
        /// </summary>
        OperationList,

        /// <summary>
        /// 运营管理-编辑
        /// </summary>
        EditOperation,

        /// <summary>
        /// 运营管理-同步流失情况
        /// </summary>
        UpdateLoss,

        /// <summary>
        /// 运营管理-导出
        /// </summary>
        ExportOperation,


        /// <summary>
        /// 集团业务池列表
        /// </summary>
        GroupBusinessPoolList,
        /// <summary>
        /// 集团业务池编辑
        /// </summary>
        GroupBusinessPoolEdit,
        /// <summary>
        /// 集团项目列表
        /// </summary>
        GroupProjectList,
        /// <summary>
        /// 集团项目编辑
        /// </summary>
        GroupProjectEdit,
        /// <summary>
        /// 删除商场
        /// </summary>
        DeleteMall,

        #region 智能客服
        /// <summary>
        /// 列表
        /// </summary>
        Ics_AccountList,

        /// <summary>
        /// 编辑
        /// </summary>
        Ics_AccountEdit,
        #endregion

        /// <summary>
        /// 用户协议确认列表
        /// </summary>
        AgreementConfirmList,

        /// <summary>
        /// 商场首页2.0
        /// </summary>
        MallIndexV2,

        /// <summary>
        /// 商场开通
        /// </summary>
        AddMallApply,

        /// <summary>
        /// 维保列表
        /// </summary>
        GetMaintList,

        /// <summary>
        /// 运营信息列表
        /// </summary>
        QueryMallOperateList,
        /// <summary>
        /// 用户隐私协议授权列表
        /// </summary>
        PrivacyAgreementAuthList,
        /// <summary>
        /// 刷数据用，请勿配置
        /// </summary>
        UserUpdatePrivate,


        /// <summary>
        /// 商家列表-带服务区
        /// </summary>
        ShopListService,

        /// <summary>
        /// 高阶地图配置
        /// </summary>
        AdvancedMapConfig,
    }

    /// <summary>
    /// 服务市场权限
    /// </summary>
    public enum ServiceMarketPermissionList
    {
        /// <summary>
        /// 排号
        /// </summary>
        Plugin_QueueUp,
        /// <summary>
        /// 订座
        /// </summary>
        Plugin_Book
    }
}
