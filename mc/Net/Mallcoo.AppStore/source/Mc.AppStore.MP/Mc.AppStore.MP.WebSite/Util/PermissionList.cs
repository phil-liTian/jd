namespace Mc.AppStore.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        #region 积分规则
        /// <summary>
        /// 积分兑换规则设置
        /// </summary>
        PointExchangeRulesEdit,
        #endregion

        #region 积分兑换记录
        /// <summary>
        /// 兑换记录列表
        /// </summary>
        ExchangeRecordList,

        #endregion

        #region Custom站点
        /// <summary>
        /// 商场扩展信息配置 列表
        /// </summary>
        MallExtentionConfigList,
        /// <summary>
        /// 商场扩展信息配置 编辑
        /// </summary>
        MallExtentionConfigEdit,
        /// <summary>
        /// 商场扩展信息配置 删除
        /// </summary>
        MallExtentionConfigDelete,
        #endregion

        #region 插件管理
        /// <summary>
        /// 基础配置管理
        /// </summary>
        PlugInBasicConfigManger,

        /// <summary>
        /// 插件列表
        /// </summary>
        PlugInList,

        /// <summary>
        /// 插件管理 新增or编辑
        /// </summary>
        PlugInEdit,

        /// <summary>
        /// 插件详情
        /// </summary>
        PlugInDetail,

        /// <summary>
        /// 插件申请列表
        /// </summary>
        ApplyList,

        #region 商场插件
        /// <summary>
        /// 商场插件列表
        /// </summary>
        MallPlugInList,

        /// <summary>
        /// 插件详情编辑(上传结算流水等)
        /// </summary>
        MallPlugInDetailEdit,

        /// <summary>
        /// 插件编辑
        /// </summary>
        MallPlugInEdit,

        /// <summary>
        /// 导出已购买的应用
        /// </summary>
        ExportMallPlugin,

        /// <summary>
        /// 订单列表
        /// </summary>
        PluginOrderList,

        /// <summary>
        /// 订单明细
        /// </summary>
        PluginOrderDetail,
        #endregion

        /// <summary>
        /// 我的应用
        /// </summary>
        MyMallPlugIn,

        /// <summary>
        /// 我的订单
        /// </summary>
        MyMallOrder,

        /// <summary>
        /// 插件管理
        /// </summary>
        MallPlugInManage,

        /// <summary>
        /// 插件管理列表
        /// </summary>
        PlugInManagementList,
        #endregion

        #region
        /// <summary>
        /// 第三方应用24好玩
        /// </summary>
        ThirdPage24,
        #endregion
    }
}