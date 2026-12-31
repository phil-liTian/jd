package com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting;

import com.jd.mallcoo.sms.center.common.enums.*;
import com.jd.mallcoo.sms.center.common.enums.setting.ThirdPushMethodEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author lxq
 * @date 2023-04-24
 */
@Document(collection = "SmsSetting")
public  class SmsSetting extends BaseStringEntity {

    /**
     * 商场ID
     */
    @Field(DBConst.MAll_ID)
    private long mallId;
    /**
     * 商场名称
     */
    @Field(DBConst.MALL_NAME)
    private String mallName;
    /**
     * 账号
     */
    @Field("UserId")
    private String userId;
    /**
     * 密码
     */
    @Field("Password")
    private String password;
    /**
     * 所属
     */
    @Field("Owner")
    private Owner owner;
    /**
     * 供应商
     */
    @Field("Supplier")
    private String supplier;
    /**
     * 企业ID
     */
    @Field("CompanyID")
    private String companyId;
    /**
     * 接口基地址
     */
    @Field("BaseUrl")
    private String baseUrl;
    /**
     * 发送类型 默认0验证短信 1营销短信 2单发营销 3彩信短信
     */
    @Field("SmsSendType")
    private SmsSendTypeEnum smsSendType;
    /**
     * 短信类型 国内or国际
     */
    @Field("SmsType")
    private SmsType smsType;
    /**
     * 第三方接口数据
     */
    @Field("SmsNonstandard")
    private SmsNonstandard smsNonstandard;
    /**
     * 接口状态
     */
    @Field("Status")
    private SmsState status;
    /**
     * 签名
     */
    @Field("Sign")
    private String sign;
    /**
     * 彩信类型
     */
    @Field("MMSType")
    private MMSType mmsType;
    /**
     * 彩信支持类型
     */

    @Field("MMSFileType")
    private String mmsFileType;

    /**
     * 原始Id
     */
    @Field("OriginalId")
    private String originalId;

    /**
     * 第三方推送结果方式
     */
    @Field("ThirdPushMethod")
    private ThirdPushMethodEnum thirdPushMethod;
    /**
     * 推送方式为空，则不填写
     * 推送:我们提送的地址配置在第三方
     * 拉取:拉取结果 的第三方接口
     */
    @Field("ReportUrl")
    private  String reportUrl;
    /**
     * 配置类型
     */
    @Field("SettingType")
    private  int  settingType;

    public int getSettingType() {
        return settingType;
    }

    public void setSettingType(int settingType) {
        this.settingType = settingType;
    }

    public String getReportUrl() {
        return reportUrl;
    }

    public void setReportUrl(String reportUrl) {
        this.reportUrl = reportUrl;
    }

    public ThirdPushMethodEnum getThirdPushMethod() {
        return thirdPushMethod;
    }

    public void setThirdPushMethod(ThirdPushMethodEnum thirdPushMethod) {
        this.thirdPushMethod = thirdPushMethod;
    }

    public String getOriginalId() {
        return originalId;
    }

    public void setOriginalId(String originalId) {
        this.originalId = originalId;
    }

    public String getCompanyId() {
        return companyId;
    }

    public void setCompanyId(String companyId) {
        this.companyId = companyId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public Owner getOwner() {
        return owner;
    }

    public void setOwner(Owner owner) {
        this.owner = owner;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public SmsSendTypeEnum getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(SmsSendTypeEnum smsSendType) {
        this.smsSendType = smsSendType;
    }

    public SmsType getSmsType() {
        return smsType;
    }

    public void setSmsType(SmsType smsType) {
        this.smsType = smsType;
    }

    public SmsNonstandard getSmsNonstandard() {
        return smsNonstandard;
    }

    public void setSmsNonstandard(SmsNonstandard smsNonstandard) {
        this.smsNonstandard = smsNonstandard;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getMmsFileType() {
        return mmsFileType;
    }

    public void setMmsFileType(String mmsFileType) {
        this.mmsFileType = mmsFileType;
    }

    public SmsState getStatus() {
        return status;
    }

    public void setStatus(SmsState status) {
        this.status = status;
    }

    public MMSType getMmsType() {
        return mmsType;
    }

    public void setMmsType(MMSType mmsType) {
        this.mmsType = mmsType;
    }
}
