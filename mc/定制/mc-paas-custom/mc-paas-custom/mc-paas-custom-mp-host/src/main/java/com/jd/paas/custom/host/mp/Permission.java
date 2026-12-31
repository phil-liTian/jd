package com.jd.paas.custom.host.mp;

/**
 * 权限集合
 *
 * @author mallcoo
 */
public class Permission {
    //region 学生认证记录
    /**
     * 认证记录列表
     */
    public static final String VERIFY_RECORD_LIST = "verifyRecordList";
    /**
     * 认证管理新增
     */
    public static final String VERIFY_RECORD_ADD = "verifyRecordAdd";
    /**
     * 批量认证管理
     */
    public static final String BATCH_VERIFY = "batchVerify";
    /**
     * 认证记录导出
     */
    public static final String VERIFY_RECORD_EXPORT = "verifyRecordExport";
    //endregion

    //region 学生认证配置
    /**
     * 学生认证基础配置查看
     */
    public static final String VERIFY_CONFIG_VIEW = "verifyConfigView";
    /**
     * 学生认证基础配置编辑
     */
    public static final String VERIFY_CONFIG_SAVE = "verifyConfigSave";
    /**
     * 学生认证高级配置查看
     */
    public static final String VERIFY_CONFIG_ADVANCED_VIEW = "verifyConfigAdvancedView";
    /**
     * 学生认证高级配置编辑
     */
    public static final String VERIFY_CONFIG_ADVANCED_SAVE = "verifyConfigAdvancedSave";
    //endregion

    //region 退货补偿查看
    /**
     * 订单列表查看
     */
    public static final String REFUND_COMPENSATION_ORDER_LIST_VIEW = "refundCompensationOrderList";
    /**
     * 详情查看
     */
    public static final String REFUND_COMPENSATION_ORDER_DETAIL_VIEW = "refundCompensationOrderView";
    /**
     * 日志查看
     */
    public static final String REFUND_COMPENSATION_ORDER_LOG_VIEW = "refundCompensationOrderLog";
    //endregion

    //region 退货补偿订单管理
    /**
     * 新增补偿订单
     */
    public static final String REFUND_COMPENSATION_ORDER_ADD = "refundCompensationOrderAdd";
    /**
     * 撤销补偿订单
     */
    public static final String REFUND_COMPENSATION_ORDER_CANCEL = "refundCompensationOrderCancel";
    //endregion

    //region

    public static final String DYC_TSSH = "DYC_TSSH";
    //endregion

    //积分抵现
    public static final String IntegralDeductionConfig = "IntegralDeductionConfig";


    //region 定制权限点
    /**
     *  页面配置管理
     */
    public static final String PAGE_SETTING_LIST = "PageCustomSetting";

    /**
     * 商户租赁管理
     */
    public static final String SHOP_RENT_MANAGE = "ShopRentManage";
    //endregion

    //region 长瀑布流
    /**
     * 长瀑布流
     */
    public static final String Long_Picture = "LongPicture";
    //endregion

    /**
     * Pos券核销规则管理
     */
    public static final String COUPON_VERIFICATION_RULE_MANAGE = "couponVerificationRuleList";

    /**
     * Pos券核销订单列表
     */
    public static final String COUPON_VERIFICATION_ORDER_LIST = "couponVerificationOrderList";

    //region 体验卡权限点
    /**
     * 体验卡列表查看
     */
    public static final String EXPERIENCE_CARD_LIST_VIEW = "experienceCardListView";

    /**
     * 配置体验卡活动（包含启用禁用新增编辑发布）
     */
    public static final String EXPERIENCE_CARD_ACTIVITY_CONFIG = "experienceCardActivityConfig";

    /**
     * 导出口令
     */
    public static final String EXPERIENCE_CARD_PASSWORD_EXPORT = "experienceCardPasswordExport";

    /**
     * 兑换记录查看
     */
    public static final String EXPERIENCE_CARD_EXCHANGE_VIEW = "experienceCardExchangeView";

    /**
     * 兑换记录导出
     */
    public static final String EXPERIENCE_CARD_EXCHANGE_EXPORT = "experienceCardExchangeExport";
    //endregion
}
