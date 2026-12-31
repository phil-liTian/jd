package com.jd.mallcoo.pojo.mongo.biz;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 项目表
 *
 * @author wangchongfei
 * @date 2024-01-19
 */
@Document(collection = "mall_config")
public class MallConfig extends BaseEntity {
    /**
     * 项目ID
     */
    @Field("mall_id")
    private Long mallId;

    /**
     * 项目名称
     */
    @Field("mall_name")
    private String mallName;

    /**
     * 集团ID
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 集团名称
     */
    @Field("group_name")
    private String groupName;

    /**
     * 销控产品ID
     */
    @Field("pms_product_id")
    private String pmsProductId;

    /**
     * 销控产品名称
     */
    @Field("pms_product_name")
    private String pmsProductName;

    /**
     * 销控产品状态
     */
    @Field("pms_product_status")
    private Integer pmsProductStatus;

    /**
     * 销控产品剩余额度
     */
    @Field("pms_product_left_quota")
    private BigDecimal pmsProductLeftQuota;

    /**
     * 票据真伪校验开关 true|false
     */
    @Field("bill_truth_check")
    private boolean billTruthCheck;

    /**
     * 票据类型校验开关 true|false
     */
    @Field("bill_type_check")
    private boolean billTypeCheck;

    /**
     * 允许通过票据类型 小票|发票|签购单
     */
    @Field("white_bill_type_list")
    private List<Integer> whiteBillTypeList;

    /**
     * 单用户每日拍照上限
     */
    @Field("peruser_photo_limit")
    private Integer peruserPhotoLimit;

    /**
     * 积分规则内容
     */
    @Field("bonus_rule_content")
    private String bonusRuleContent;

    /**
     * 复检时间
     */
    @Field("recheck_time")
    private LocalDateTime recheckTime;
    /**
     * 过滤词
     */
    @Field("stop_word_list")
    private List<String> stopWordList;

    /**
     * 风险票据筛查开关 true|false
     */
    @Field("risky_bill_sift_check")
    private boolean riskyBillSiftCheck;
    /**
     * 风险票据筛查开关是否配置过
     */
    @Field("risky_bill_sift_configured")
    private Boolean riskyBillSiftConfigured;
    /**
     * 客服电话开关 true|false
     */
    @Field("customer_service_phone_check")
    @Deprecated
    private boolean customerServicePhoneCheck;

    /**
     * 客服电话
     */
    @Field("customer_service_phone")
    private String customerServicePhone;

    /**
     * 真伪模式   BillTruthModeEnum  默认宽松模式
     */
    @Field("bill_truth_mode")
    private Integer billTruthMode;

    /**
     * 电子篡改真伪模式 1-宽松，2-严格，3-关闭校验，默认宽松模式
     *
     */
    @Field("bill_truth_mode_for_tp")
    private Integer billTruthModeForTP;

    /**
     * 手写篡改真伪模式 1-宽松，2-严格，3-关闭校验，默认宽松模式
     *
     */
    @Field("bill_truth_mode_for_hw")
    private Integer billTruthModeForHW;

    /**
     * 翻拍屏幕真伪模式 1-宽松，2-严格，3-关闭校验，默认宽松模式
     *
     */
    @Field("bill_truth_mode_for_sc")
    private Integer billTruthModeForSC;

    /**
     * 票据遮挡真伪模式 1-宽松，2-严格，3-关闭校验，默认宽松模式
     *
     */
    @Field("bill_truth_mode_for_ob")
    private Integer billTruthModeForOB;

    /**
     * 是否校验本商场，默认关闭
     */
    @Field("current_mall_check")
    private Boolean currentMallCheck;
    /**
     * 商场识别特征列表
     */
    @Field("mall_feature_list")
    private List<String> mallFeatureList;

    /**
     * AI识别支付方式 true|false
     */
    @Field("ai_payment_check")
    private Boolean aiPaymentCheck;

    /**
     * AI识别支付方式列表
     */
    @Field("ai_payment_list")
    private List<String> aiPaymentList;

    /**
     * 消费天数限制
     */
    @Field("before_days_limit")
    private Integer beforeDaysLimit;

    /**
     * 撤销积分是否等于原消费积分
     */
    @Field("revise_check")
    private Boolean reviseCheck;

    /**
     * 拍照后是否需要二次确认
     */
    @Field("enable_double_confirm")
    private Boolean enableDoubleConfirm;

    /**
     * 是否启用积分规则
     */
    @Field("enable_bonus_rule")
    private Boolean enableBonusRule;

    /**
     * 是否开始客服联系方式
     */
    @Field("enable_customer_service")
    private Boolean enableCustomerService;

    /**
     * 客服联系方式类型:1-电话，2-在线客服
     */
    @Field("customer_service_type")
    private Integer customerServiceType;

    /**
     * AI识别金额:1-应付金额，2-实付金额（默认2)
     *
     */
    @Field("ai_pay_amount_type")
    private Integer aiPayAmountType;

    /**
     * 缺失"时分秒"票据默认赋值，默认00:00:00
     */
    @Field("default_hms")
    private String defaultHms;

    /**
     * 是否启用订单截图识别
     */
    @Field("enable_electronic_bill")
    private Boolean enableElectronicBill;

    /**
     * 订单截图识别规则
     */
    @Field("electronic_bill_rule")
    private String electronicBillRule;

    /**
     * 是否启用订单截图识别拦截
     */
    @Field("electronic_bill_intercept")
    private Boolean enableElectronicBillIntercept;

    /**
     * 订单截图拦截类型：1-拦截提交模式，2-拦截仅提醒模式（用户仍可提交，仅提醒）
     */
    @Field("electronic_bill_intercept_type")
    private Integer electronicBillInterceptType;

    /**
     * 订单截图拦截类型1:拦截提交模式
     */
    @Field("electronic_bill_intercept_submit_content")
    private String electronicBillInterceptSubmitContent;

    /**
     * 订单截图拦截类型2-拦截仅提醒模式（用户仍可提交，仅提醒）
     */
    @Field("electronic_bill_intercept_only_remind_content")
    private String electronicBillInterceptOnlyRemindContent;

    /**
     * 订单截图图片上传模式 1-单图模式 2-多图模式
     */
    @Field("image_upload_mode")
    private Integer imageUploadMode;

    /**
     * 订单截图人工识别方
     */
    @Field("electronic_bill_intercept_identify_owner")
    private Integer electronicBillInterceptIdentifyOwner;

    /**
     * 此商场下订单业务类型 1-标准(saas)，2-太古里定制
     */
    @Field("business_type")
    private Integer businessType;

    /**
     * 是否为北京荟聚
     */
    @Field("is_livat")
    private Boolean isLivat;

    /**
     * 票据样式校验模式（1:宽松, 2:严格, 3:关闭）
     *
     */
    @Field("receipt_style_mode")
    private Integer receiptStyleMode;

    /** 多图提交规则类型 1-固定张数 2-范围张数 */
    @Field("multi_pic_rule_type")
    private Integer multiPicRuleType;

    /** 固定张数（multiPicRuleType=1 时有效，2-5） */
    @Field("multi_pic_fixed_count")
    private Integer multiPicFixedCount;

    /** 最少张数（multiPicRuleType=2 时有效，1-5） */
    @Field("multi_pic_min_count")
    private Integer multiPicMinCount;

    /** 最多张数（multiPicRuleType=2 时有效，2-5） */
    @Field("multi_pic_max_count")
    private Integer multiPicMaxCount;

    /** 用户需录入字段列表 1-消费商户 2-消费时间 3-消费金额，空表示无需录入 */
    @Field("user_input_fields")
    private List<Integer> userInputFields;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getPmsProductId() {
        return pmsProductId;
    }

    public void setPmsProductId(String pmsProductId) {
        this.pmsProductId = pmsProductId;
    }

    public String getPmsProductName() {
        return pmsProductName;
    }

    public void setPmsProductName(String pmsProductName) {
        this.pmsProductName = pmsProductName;
    }

    public Integer getPmsProductStatus() {
        return pmsProductStatus;
    }

    public void setPmsProductStatus(Integer pmsProductStatus) {
        this.pmsProductStatus = pmsProductStatus;
    }

    public BigDecimal getPmsProductLeftQuota() {
        return pmsProductLeftQuota;
    }

    public void setPmsProductLeftQuota(BigDecimal pmsProductLeftQuota) {
        this.pmsProductLeftQuota = pmsProductLeftQuota;
    }

    public boolean isBillTruthCheck() {
        return billTruthCheck;
    }

    public void setBillTruthCheck(boolean billTruthCheck) {
        this.billTruthCheck = billTruthCheck;
    }

    public boolean isBillTypeCheck() {
        return billTypeCheck;
    }

    public void setBillTypeCheck(boolean billTypeCheck) {
        this.billTypeCheck = billTypeCheck;
    }

    public List<Integer> getWhiteBillTypeList() {
        return whiteBillTypeList;
    }

    public void setWhiteBillTypeList(List<Integer> whiteBillTypeList) {
        this.whiteBillTypeList = whiteBillTypeList;
    }

    public Integer getPeruserPhotoLimit() {
        return peruserPhotoLimit;
    }

    public void setPeruserPhotoLimit(Integer peruserPhotoLimit) {
        this.peruserPhotoLimit = peruserPhotoLimit;
    }

    public String getBonusRuleContent() {
        return bonusRuleContent;
    }

    public void setBonusRuleContent(String bonusRuleContent) {
        this.bonusRuleContent = bonusRuleContent;
    }

    public LocalDateTime getRecheckTime() {
        return recheckTime;
    }

    public void setRecheckTime(LocalDateTime recheckTime) {
        this.recheckTime = recheckTime;
    }

    public List<String> getStopWordList() {
        return stopWordList;
    }

    public void setStopWordList(List<String> stopWordList) {
        this.stopWordList = stopWordList;
    }

    public boolean isRiskyBillSiftCheck() {
        return riskyBillSiftCheck;
    }

    public void setRiskyBillSiftCheck(boolean riskyBillSiftCheck) {
        this.riskyBillSiftCheck = riskyBillSiftCheck;
    }

    public Boolean getRiskyBillSiftConfigured() {
        return riskyBillSiftConfigured;
    }

    public void setRiskyBillSiftConfigured(Boolean riskyBillSiftConfigured) {
        this.riskyBillSiftConfigured = riskyBillSiftConfigured;
    }

    public boolean isCustomerServicePhoneCheck() {
        return customerServicePhoneCheck;
    }

    public void setCustomerServicePhoneCheck(boolean customerServicePhoneCheck) {
        this.customerServicePhoneCheck = customerServicePhoneCheck;
    }

    public String getCustomerServicePhone() {
        return customerServicePhone;
    }

    public void setCustomerServicePhone(String customerServicePhone) {
        this.customerServicePhone = customerServicePhone;
    }

    public Integer getBillTruthMode() {
        return billTruthMode;
    }

    public void setBillTruthMode(Integer billTruthMode) {
        this.billTruthMode = billTruthMode;
    }

    public Integer getBillTruthModeForTP() {
        return billTruthModeForTP;
    }

    public void setBillTruthModeForTP(Integer billTruthModeForTP) {
        this.billTruthModeForTP = billTruthModeForTP;
    }

    public Integer getBillTruthModeForHW() {
        return billTruthModeForHW;
    }

    public void setBillTruthModeForHW(Integer billTruthModeForHW) {
        this.billTruthModeForHW = billTruthModeForHW;
    }

    public Integer getBillTruthModeForSC() {
        return billTruthModeForSC;
    }

    public void setBillTruthModeForSC(Integer billTruthModeForSC) {
        this.billTruthModeForSC = billTruthModeForSC;
    }

    public Integer getBillTruthModeForOB() {
        return billTruthModeForOB;
    }

    public void setBillTruthModeForOB(Integer billTruthModeForOB) {
        this.billTruthModeForOB = billTruthModeForOB;
    }

    public Boolean getCurrentMallCheck() {
        return currentMallCheck;
    }

    public void setCurrentMallCheck(Boolean currentMallCheck) {
        this.currentMallCheck = currentMallCheck;
    }

    public List<String> getMallFeatureList() {
        return mallFeatureList;
    }

    public void setMallFeatureList(List<String> mallFeatureList) {
        this.mallFeatureList = mallFeatureList;
    }

    public Boolean getAiPaymentCheck() {
        return aiPaymentCheck;
    }

    public void setAiPaymentCheck(Boolean aiPaymentCheck) {
        this.aiPaymentCheck = aiPaymentCheck;
    }

    public List<String> getAiPaymentList() {
        return aiPaymentList;
    }

    public void setAiPaymentList(List<String> aiPaymentList) {
        this.aiPaymentList = aiPaymentList;
    }

    public Integer getBeforeDaysLimit() {
        return beforeDaysLimit;
    }

    public void setBeforeDaysLimit(Integer beforeDaysLimit) {
        this.beforeDaysLimit = beforeDaysLimit;
    }

    public Boolean getReviseCheck() {
        return reviseCheck;
    }

    public void setReviseCheck(Boolean reviseCheck) {
        this.reviseCheck = reviseCheck;
    }

    public Boolean getEnableDoubleConfirm() {
        return enableDoubleConfirm;
    }

    public void setEnableDoubleConfirm(Boolean enableDoubleConfirm) {
        this.enableDoubleConfirm = enableDoubleConfirm;
    }

    public Boolean getEnableBonusRule() {
        return enableBonusRule;
    }

    public void setEnableBonusRule(Boolean enableBonusRule) {
        this.enableBonusRule = enableBonusRule;
    }

    public Boolean getEnableCustomerService() {
        return enableCustomerService;
    }

    public void setEnableCustomerService(Boolean enableCustomerService) {
        this.enableCustomerService = enableCustomerService;
    }

    public Integer getCustomerServiceType() {
        return customerServiceType;
    }

    public void setCustomerServiceType(Integer customerServiceType) {
        this.customerServiceType = customerServiceType;
    }

    public Integer getAiPayAmountType() {
        return aiPayAmountType;
    }

    public void setAiPayAmountType(Integer aiPayAmountType) {
        this.aiPayAmountType = aiPayAmountType;
    }

    public String getDefaultHms() {
        return defaultHms;
    }

    public void setDefaultHms(String defaultHms) {
        this.defaultHms = defaultHms;
    }

    public Boolean getEnableElectronicBill() {
        return enableElectronicBill;
    }

    public void setEnableElectronicBill(Boolean enableElectronicBill) {
        this.enableElectronicBill = enableElectronicBill;
    }

    public String getElectronicBillRule() {
        return electronicBillRule;
    }

    public void setElectronicBillRule(String electronicBillRule) {
        this.electronicBillRule = electronicBillRule;
    }

    public Boolean getEnableElectronicBillIntercept() {
        return enableElectronicBillIntercept;
    }

    public void setEnableElectronicBillIntercept(Boolean enableElectronicBillIntercept) {
        this.enableElectronicBillIntercept = enableElectronicBillIntercept;
    }

    public Integer getElectronicBillInterceptType() {
        return electronicBillInterceptType;
    }

    public void setElectronicBillInterceptType(Integer electronicBillInterceptType) {
        this.electronicBillInterceptType = electronicBillInterceptType;
    }

    public String getElectronicBillInterceptSubmitContent() {
        return electronicBillInterceptSubmitContent;
    }

    public void setElectronicBillInterceptSubmitContent(String electronicBillInterceptSubmitContent) {
        this.electronicBillInterceptSubmitContent = electronicBillInterceptSubmitContent;
    }

    public String getElectronicBillInterceptOnlyRemindContent() {
        return electronicBillInterceptOnlyRemindContent;
    }

    public void setElectronicBillInterceptOnlyRemindContent(String electronicBillInterceptOnlyRemindContent) {
        this.electronicBillInterceptOnlyRemindContent = electronicBillInterceptOnlyRemindContent;
    }

    public Integer getImageUploadMode() {
        return imageUploadMode;
    }

    public void setImageUploadMode(Integer imageUploadMode) {
        this.imageUploadMode = imageUploadMode;
    }

    public Integer getElectronicBillInterceptIdentifyOwner() {
        return electronicBillInterceptIdentifyOwner;
    }

    public void setElectronicBillInterceptIdentifyOwner(Integer electronicBillInterceptIdentifyOwner) {
        this.electronicBillInterceptIdentifyOwner = electronicBillInterceptIdentifyOwner;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public Boolean getLivat() {
        return isLivat;
    }

    public void setLivat(Boolean livat) {
        isLivat = livat;
    }

    public Integer getReceiptStyleMode() {
        return receiptStyleMode;
    }

    public void setReceiptStyleMode(Integer receiptStyleMode) {
        this.receiptStyleMode = receiptStyleMode;
    }

    public Integer getMultiPicRuleType() {
        return multiPicRuleType;
    }

    public void setMultiPicRuleType(Integer multiPicRuleType) {
        this.multiPicRuleType = multiPicRuleType;
    }

    public Integer getMultiPicFixedCount() {
        return multiPicFixedCount;
    }

    public void setMultiPicFixedCount(Integer multiPicFixedCount) {
        this.multiPicFixedCount = multiPicFixedCount;
    }

    public Integer getMultiPicMinCount() {
        return multiPicMinCount;
    }

    public void setMultiPicMinCount(Integer multiPicMinCount) {
        this.multiPicMinCount = multiPicMinCount;
    }

    public Integer getMultiPicMaxCount() {
        return multiPicMaxCount;
    }

    public void setMultiPicMaxCount(Integer multiPicMaxCount) {
        this.multiPicMaxCount = multiPicMaxCount;
    }

    public List<Integer> getUserInputFields() {
        return userInputFields;
    }

    public void setUserInputFields(List<Integer> userInputFields) {
        this.userInputFields = userInputFields;
    }
}
