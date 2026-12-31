namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PayCenterPermissionList
    {
        /// <summary>
        /// 支付相关查询导出
        /// </summary>
        OrdersExport,

        /// <summary>
        /// 商场应用账号
        /// </summary>
        MallAppAccountEdit,

        /// <summary>
        /// 商场账号
        /// </summary>
        MallAccountEdit,

        /// <summary>
        /// 应用账号
        /// </summary>
        AppAccountEdit,

        /// <summary>
        /// 商场管理者联系方式
        /// </summary>
        MallManage,

        /// <summary>
        /// 手动退款单管理
        /// </summary>
        ManualRefund,
        /// <summary>
        /// 支付渠道配置
        /// </summary>
        PayChannelEdit,
        /// <summary>
        /// 商场支付方式配置
        /// </summary>
        MallChannelEdit,
        /// <summary>
        /// 电商平台商户号管理
        /// </summary>
        PlatformAccountEdit,
        /// <summary>
        /// 进件相关申请查询管理
        /// </summary>
        ApplyMentEdit,

        /// <summary>
        /// 支付管理(猫管家)--猫管家进件
        /// </summary>
        AccountApplyment,
        /// <summary>
        /// 重置进件
        /// </summary>
        ResetApplyMent,
        /// <summary>
        /// 支付业务状态管理
        /// </summary>
        PayBusinessStatusEdit,
        /// <summary>
        /// 保证金设置
        /// </summary>
        PayDepositEdit,
        /// <summary>
        /// 余额提现
        /// </summary>
        FundWithdraw,
        /// <summary>
        /// 新增商场账号
        /// </summary>
        AddApplyMallAccount,

        /// <summary>
        /// 新增猫酷平台账号
        /// </summary>
        AddApplyMallcooPlatformAccount,
        /// <summary>
        /// 商场支付渠道管理
        /// </summary>
        MallShopChannelConfigEdit,
        /// <summary>
        /// 商户基础配置
        /// </summary>
        ShopChannelBaseConfigEdit,
        /// <summary>
        /// 出境订单表
        /// </summary>
        FundOverSeaOrderList,
        /// <summary>
        /// 申请出境记录
        /// </summary>
        FundOverSeaApplyRecord,
        /// <summary>
        /// GoodsTag配置
        /// </summary>
        GoodsTagEdit,
        /// <summary>
        /// GoodsTag查看
        /// </summary>
        GoodsTagQuery,
    }
}
