namespace Mc.CardVoucher.MP.WebSite.Core
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 敏感数据导出
        /// </summary>
        SensitiveDataExport,

        /// <summary>
        /// 券明细列表
        /// </summary>
        cv_VoucherDetailsList,

        /// <summary>
        /// 券明细列表导出
        /// </summary>
        cv_VoucherDetailsExport,

        /// <summary>
        /// 第三方券列表
        /// </summary>
        cv_ThirdPartyVCodeList,

        /// <summary>
        /// 券查询列表
        /// </summary>
        cv_CouponList,

        /// <summary>
        /// 券核销
        /// </summary>
        cv_CardVoucherVerification,

        /// <summary>
        /// 券新增/编辑
        /// </summary>
        cv_CouponEdit,

        /// <summary>
        /// 券模板批量导入
        /// </summary>
        cv_CouponBatchAdd,

        /// <summary>
        /// 投放渠道列表
        /// </summary>
        cv_PutInChannelList,

        /// <summary>
        /// 投放渠道新增/编辑
        /// </summary>
        cv_PutInChannelEdit,

        /// <summary>
        /// 主动发券编辑(新增主动发券、导出、修改投放量、修改每人最多领取、更改商场用户)
        /// </summary>
        cv_OfflineEdit,

        /// <summary>
        /// 主动发券列表
        /// </summary>
        cv_OfflineList,

        /// <summary>
        /// 后台发券列表
        /// </summary>
        cv_MPPutInCouponList,

        /// <summary>
        /// 后台发券编辑
        /// </summary>
        cv_MPPutInCouponEdit,

        /// <summary>
        /// 券库存投放渠道
        /// </summary>
        cv_CouponPutInChannel,

        #region 二维码

        /// <summary>
        /// 小票列表
        /// </summary>
        cv_QRCodeList,

        /// <summary>
        /// 小票编辑(新增、编辑、设置模版、修改模版、下载二维码)
        /// </summary>
        cv_QRCodeEdit,

        /// <summary>
        /// 小票删除
        /// </summary>
        cv_QRCodeDel,

        #endregion

        #region 撤销核销

        /// <summary>
        /// 撤销核销
        /// </summary>
        cv_CancelWriteOff,

        /// <summary>
        /// 撤销核销列表 
        /// </summary>
        cv_CancelList,

        /// <summary>
        /// 卡券状态变更信息列表
        /// </summary>
        cv_StateChangeList,

        /// <summary>
        /// 撤销核销列表导出
        /// </summary>
        cv_CancelListExport,

        #endregion

        #region 猫管家发券

        /// <summary>
        /// 猫管家发券列表
        /// </summary>
        cv_CatSendVoucherList,

        /// <summary>
        /// 猫管家发券编辑(修改库存、修改发券人、新增发券)
        /// </summary>
        cv_CatSendVoucherEdit,

        /// <summary>
        /// 猫管家发券导出
        /// </summary>
        cv_CatSendVoucherExport,

        /// <summary>
        /// 发券记录
        /// </summary>
        cv_SendVoucherRecord,

        /// <summary>
        /// 发券记录导出
        /// </summary>
        cv_SendVoucherRecordExport,

        /// <summary>
        /// 长效二维码时效设置
        /// </summary>
        cv_QrCodeDays,

        /// <summary>
        /// 操作记录
        /// </summary>
        cv_OperationRecord,

        /// <summary>
        /// 操作记录导出
        /// </summary>
        cv_OperationRecordExport,

        #endregion

        #region 特殊操作专用
        /// <summary>
        /// 手动强制作废卡券
        /// </summary>
        cv_Manual_CouponInvalid,
        #endregion

        #region 集团层专用规则
        /// <summary>
        /// 集团券模板新增/编辑
        /// </summary>
        cv_Group_CouponEdit,

        /// <summary>
        /// 集团券查询列表
        /// </summary>
        cv_Group_CouponList,

        /// <summary>
        /// 集团层券明细列表
        /// </summary>
        cv_Group_VoucherDetailsList,

        /// <summary>
        /// 集团层券明细列表导出
        /// </summary>
        cv_Group_VoucherDetailsExport,

        /// <summary>
        /// 集团层分配管理列表
        /// </summary>
        cv_Group_BelongList,

        /// <summary>
        /// 集团层分配管理设置
        /// </summary>
        cv_Group_BelongEdit,

        /// <summary>
        /// 集团层下载列表
        /// </summary>
        cv_Group_ExportList,
        #endregion


        #region 商户层专用规则
        /// <summary>
        /// 商户券模板新增/编辑
        /// </summary>
        cv_Shop_CouponEdit,

        /// <summary>
        /// 商户券查询列表
        /// </summary>
        cv_Shop_CouponList,

        /// <summary>
        /// 商户层券明细列表
        /// </summary>
        cv_Shop_VoucherDetailsList,
        #endregion

        /// <summary>
        /// 商户券审核配置
        /// </summary>
        cv_Config_ShopRuleAudit,

        /// <summary>
        /// 券转赠记录导出
        /// </summary>
        cv_DonationList_Export,


        /// <summary>
        /// 券模板适用商户导出
        /// </summary>
        cv_JoinShop_Export,
    }
}