namespace Mc.Content.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        #region 内容管理
        /// <summary>
        /// 内容分类列表
        /// </summary>
        ArticleCateogryList,
        /// <summary>
        /// 内容分类编辑
        /// </summary>
        ArticleCateogryEdit,
        /// <summary>
        /// 内容列表
        /// </summary>
        ArticleList,
        /// <summary>
        /// 内容编辑
        /// </summary>
        ArticleEdit,
        /// <summary>
        /// 评论/回复列表
        /// </summary>
        ArticleCommentList,
        #endregion

        #region 礼品管理
        /// <summary>
        /// 礼品基础配置
        /// </summary>
        GiftConfig,
        /// <summary>
        /// 礼品分类列表
        /// </summary>
        GiftCateogryList,
        /// <summary>
        /// 礼品分类编辑
        /// </summary>
        GiftCateogryEdit,
        /// <summary>
        /// 礼品列表
        /// </summary>
        GiftList,
        /// <summary>
        /// 礼品编辑
        /// </summary>
        GiftEdit,
        /// <summary>
        /// 礼品券列表
        /// </summary>
        GiftCouponList,
        /// <summary>
        /// 礼品券核销
        /// </summary>
        GiftVerify,
        /// <summary>
        /// 礼品兑换记录
        /// </summary>
        GiftExchangeRecordList,
        #endregion


        #region 问卷管理
        /// <summary>
        /// 问卷账户管理
        /// </summary>
        SurveyAccount,

        /// <summary>
        /// 问卷管理，包括奖励设置
        /// </summary>
        SurveyList,

        /// <summary>
        /// 领奖列表
        /// </summary>
        SurveyAwardEdit,
        #endregion

        #region 服务管理
        /// <summary>
        /// 服务列表
        /// </summary>
        ServiceModuleList,
        /// <summary>
        /// 服务编辑
        /// </summary>
        ServiceModuleEdit,
        /// <summary>
        /// addPhotoData
        /// </summary>
        ServiceModuleAddPhoto,
        /// <summary>
        /// 高阶地图配置
        /// </summary>
        AdvancedMapConfig,
        #endregion

        #region 页面位置配置管理
        /// <summary>
        /// 页面位置配置
        /// </summary>
        PageLocationEdit,
        #endregion

        #region 遮罩广告管理
        /// <summary>
        /// 遮罩广告列表
        /// </summary>
        AdsMaskList,
        /// <summary>
        /// 遮罩广告编辑
        /// </summary>
        AdsMaskEdit,
        #endregion

        #region 浮动广告管理
        /// <summary>
        /// 浮动广告列表
        /// </summary>
        AdsFloatList,
        /// <summary>
        /// 浮动广告编辑
        /// </summary>
        AdsFloatEdit,
        /// <summary>
        /// 浮动广告删除
        /// </summary>
        AdsFloatDel,
        /// <summary>
        /// 禁用启用
        /// </summary>
        AdsFloatDisabled,
        #endregion





        #region 推荐位管理
        /// <summary>
        /// 推荐位列表
        /// </summary>
        RecommendList,
        /// <summary>
        /// 推荐位编辑
        /// </summary>
        RecommendEdit,
        #endregion

        #region 销售数据管理

        /// <summary>
        /// 销售数据编辑
        /// </summary>
        SalesDataEdit,

        /// <summary>
        /// 销售数据审核
        /// </summary>
        SalesDataApprove,

        /// <summary>
        /// 销售数据列表
        /// </summary>
        SalesDataList,

        /// <summary>
        /// 日销售数据编辑
        /// </summary>
        SalesDataDailyEdit,

        /// <summary>
        /// 日销售数据列表
        /// </summary>
        SalesDataDailyList,

        /// <summary>
        /// 日销售数据重算
        /// </summary>
        SalesDataDailyReCount,

        /// <summary>
        /// 收银类别编辑
        /// </summary>
        SalesCashTypeEdit,
        /// <summary>
        /// 收银类别列表
        /// </summary>
        SalesCashTypeList,

        /// <summary>
        /// 商户组别编辑
        /// </summary>
        SalesShopGroupEdit,
        /// <summary>
        /// 商户组别列表
        /// </summary>
        SalesShopGroupList,
        /// <summary>
        /// 月销售数据列表
        /// </summary>
        SalesDataMonthlyList,
        /// <summary>
        /// 基础数据配置
        /// </summary>
        BasicConfiguration,
        /// <summary>
        /// 下载全量销售数据
        /// </summary>
        ExportAllSalesData,
        /// <summary>
        /// 仅下载已审核数据
        /// </summary>
        ExportApprovedSalesData,

        #endregion

        #region 客户管理

        /// <summary>
        /// 客户经理列表
        /// </summary>
        CMManagerList,

        /// <summary>
        /// 客户管理列表
        /// </summary>
        CMCustomerList,

        /// <summary>
        /// 客户留言列表
        /// </summary>
        CMMessageList,

        /// <summary>
        /// 客户服务记录列表
        /// </summary>
        CMServiceList,
        #endregion

        #region 内容插件管理
        /// <summary>
        /// 审核管理
        /// </summary>
        ApproveList,
        /// <summary>
        /// 上报状态统计
        /// </summary>
        SalesDataV2List,
        /// <summary>
        /// 上报状态总览
        /// </summary>
        SalesDataV2DataList,
        #endregion

        #region 文章管理
        /// <summary>
        /// 置顶文章评论
        /// </summary>
        ToppingArticleComment,

        #endregion

        #region 浮标广告
        /// <summary>
        /// 编辑
        /// </summary>
        AdsBuoyEdit,
        /// <summary>
        /// 查看
        /// </summary>
        AdsBuoyList,
        #endregion

        #region 销售数据审核配置-分组
        /// <summary>
        /// 审核分组查看
        /// </summary>
        SaleAuditSearch,
        /// <summary>
        /// 审核分组开关
        /// </summary>
        SaleAuditSetting,
        /// <summary>
        /// 审核分组新增-编辑
        /// </summary>
        SaleAuditEdit,
        /// <summary>
        /// 审核分组删除
        /// </summary>
        SaleAuditDel,

        #endregion
    }

    /// <summary>
    /// 服务市场权限
    /// </summary>
    public enum ServiceMarketPermissionList
    {
        /// <summary>
        /// 问卷
        /// </summary>
        Plugin_Survey,

        /// <summary>
        /// 客户经理
        /// </summary>
        Plugin_CMManager
    }
}