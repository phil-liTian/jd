package com.jd.mallcoo.cardvoucher.mp.website;

/**
 * 权限点
 *
 * @author mallcoo
 */
public final class PermissionList {

    private PermissionList() {
        // 工具类，禁止实例化
    }

    /**
     * 敏感数据导出
     */
    public static final String SensitiveDataExport = "SensitiveDataExport";

    // region 券模板

    /**
     * 券模板列表查看
     */
    public static final String CV_RULE_LIST = "mpv_CV_RuleList";

    /**
     * 新增/编辑券模板
     */
    public static final String CV_RULE_EDIT = "mpv_CV_RuleEdit";

    /**
     * 查看券模板配置
     */
    public static final String CV_RULE_VIEW = "mpv_CV_RuleView";

    /**
     * 删除券模板
     */
    public static final String CV_RULE_DELETE = "mpv_CV_RuleDelete";

    /**
     * 删除券模板草稿
     */
    public static final String CV_RULE_DELETE_DRAFT = "mpv_CV_RuleDeleteDraft";

    /**
     * 复制券模板
     */
    public static final String CV_RULE_COPY = "mpv_CV_RuleCopy";

    /**
     * 停用券模板
     */
    public static final String CV_RULE_DISABLE = "mpv_CV_RuleDisable";

    /**
     * 启用券模板
     */
    public static final String CV_RULE_ENABLE = "mpv_CV_RuleEnable";

    /**
     * 提交审核
     */
    public static final String CV_RULE_SUBMIT_AUDIT = "mpv_CV_RuleSubmitAudit";

    /**
     * 撤销提审
     */
    public static final String CV_RULE_REVOKE_AUDIT = "mpv_CV_RuleRevokeAudit";

    /**
     * 审核通过
     */
    public static final String CV_RULE_APPROVE_AUDIT = "mpv_CV_RuleApproveAudit";

    /**
     * 审核驳回
     */
    public static final String CV_RULE_REJECT_AUDIT = "mpv_CV_RuleRejectAudit";

    /**
     * 调整库存
     */
    public static final String CV_RULE_ADJUST_STOCK = "mpv_CV_RuleAdjustStock";

    /**
     * 券码导出
     */
    public static final String CV_RULE_VCODE_EXPORT = "mpv_CV_RuleVCodeExport";

    /**
     * 导入第三方券码
     */
    public static final String CV_RULE_IMPORT_THIRD_VCODE = "mpv_CV_RuleImportThirdVCode";

    // endregion

    // region 券明细

    /**
     * 券明细列表查看：查看券实例维度的基础信息、归属用户、使用条件、发券信息、转赠信息、核销信息
     */
    public static final String CV_VOUCHER_DETAILS_LIST = "mpv_CV_VoucherDetailsList";

    /**
     * 导出券明细：导出当前查询结果
     */
    public static final String CV_VOUCHER_DETAILS_EXPORT = "mpv_CV_VoucherDetailsExport";

    // endregion

    // region 三方券码

    /**
     * 三方券码列表查看：查看三方券码、使用状态、状态、三方名称、三方券模板编号、业务参数
     */
    public static final String CV_THIRD_PARTY_VCODE_LIST = "mpv_CV_ThirdPartyVCodeList";

    /**
     * 导出三方券码：导出当前查询结果
     */
    public static final String CV_THIRD_PARTY_VCODE_EXPORT = "mpv_CV_ThirdPartyVCodeExport";

    // endregion

    // region 券转赠

    /**
     * 券转赠记录查看：查看券基础信息、发券信息、赠与人、受赠人、领取状态
     */
    public static final String CV_DONATION_LIST = "mpv_CV_DonationList";

    /**
     * 导出转赠记录：导出当前查询结果
     */
    public static final String CV_DONATION_LIST_EXPORT = "mpv_CV_DonationList_Export";

    // endregion

    // region 后台发券

    /**
     * 后台发券任务列表查看：查看发券任务、发券方主体、发券方类型、投放状态、投放结果、最后修改信息
     */
    public static final String CV_MP_PUT_IN_COUPON_LIST = "mpv_CV_MPPutInCouponList";

    /**
     * 导出发券任务：导出当前任务查询结果
     */
    public static final String CV_MP_PUT_IN_COUPON_EXPORT = "mpv_CV_MPPutInCouponExport";

    /**
     * 新增/编辑后台发券任务：创建/编辑后台发券投放任务
     */
    public static final String CV_MP_PUT_IN_COUPON_EDIT = "mpv_CV_MPPutInCouponEdit";

    /**
     * 查看任务详情：查看任务信息、投放对象、投放券配置
     */
    public static final String CV_MP_PUT_IN_COUPON_VIEW = "mpv_CV_MPPutInCouponView";

    /**
     * 查看发券详情 / 发券明细查看：进入后台发券详情页，查看某个发券任务下的券基础信息、用户信息、发券结果
     */
    public static final String CV_MP_PUT_IN_COUPON_INFO_VIEW = "mpv_CV_MPPutInCouponInfoView";

    /**
     * 导出发券明细：导出当前发券明细结果
     */
    public static final String CV_MP_PUT_IN_COUPON_INFO_EXPORT = "mpv_CV_MPPutInCouponInfoExport";

    // endregion

    // region 券核销

    /**
     * 券核销页面访问：进入券核销页面
     */
    public static final String CV_CARD_VOUCHER_VERIFICATION_PAGE = "mpv_CV_CardVoucherVerificationPage";

    /**
     * 券码核销：输入券码并操作核销
     */
    public static final String CV_CARD_VOUCHER_VERIFICATION = "mpv_CV_CardVoucherVerification";

    /**
     * 核销记录查看：查看历史核销记录
     */
    public static final String CV_CARD_VOUCHER_VERIFICATION_RECORD_LIST = "mpv_CV_CardVoucherVerificationRecordList";

    /**
     * 导出核销记录：导出当前核销记录查询结果
     */
    public static final String CV_CARD_VOUCHER_VERIFICATION_RECORD_EXPORT = "mpv_CV_CardVoucherVerificationRecordExport";

    // endregion

    // region 券撤销核销

    /**
     * 券撤销核销页面访问：进入撤销核销页面
     */
    public static final String CV_CANCEL_WRITE_OFF_PAGE = "mpv_CV_CancelWriteOffPage";

    /**
     * 操作撤销核销：提交退券 / 撤销核销申请
     */
    public static final String CV_CANCEL_WRITE_OFF = "mpv_CV_CancelWriteOff";

    // endregion

    // region 投放渠道

    /**
     * 投放渠道列表
     */
    public static final String CV_PUT_IN_CHANNEL_LIST = "mpv_CV_PutInChannelList";

    /**
     * 投放渠道新增/编辑
     */
    public static final String CV_PUT_IN_CHANNEL_EDIT = "mpv_CV_PutInChannelEdit";

    // endregion

    // region 审核配置

    /**
     * 商户券审核配置
     */
    public static final String CV_CONFIG_SHOP_RULE_AUDIT = "mpv_CV_Config_ShopRuleAudit";

    // endregion
}
