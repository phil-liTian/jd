package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;
import com.jd.mallcoo.sms.center.mp.contract.base.IdStringBaseRequest;

/**
 * @author lxq
 * @date 2023-05-18
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class UpdateSmsSettingRequest  extends IdStringBaseRequest {
    /**
     * 配置类型
     */
    @JsonProperty("SettingType")
    private  int  settingType;

    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password;
    /**
     * 接口基地址
     */
    @JsonProperty("BaseUrl")
    private String baseUrl;
    /**
     * 第三方接口数据
     */
    @JsonProperty("SmsNonstandard")
    private SmsNonstandardRequest smsNonstandard;
    /**
     * 彩信支持类型
     */

    @JsonProperty("MMSFileType")
    private String mmsFileType;
    /**
     * 所属
     */
    @JsonProperty("Owner")
    private Integer owner;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;
    /**
     * 账号
     */
    @JsonProperty("UserId")
    private String userId;
    /**
     * 供应商
     */
    @JsonProperty("Supplier")
    private String supplier;
    /**
     * 企业ID
     */
    @JsonProperty("CompanyID")
    private String companyId;
    /**
     * 签名
     */
    @JsonProperty("Sign")
    private String sign;
    /**
     * 发送类型 默认0验证短信 1营销短信 2单发营销 3彩信短信
     */
    @JsonProperty("SmsSendType")
    private Integer smsSendType;
    /**
     * 彩信类型
     */
    @JsonProperty("MMSType")
    private Integer mmsType;

    /**
     * 短信类型 国内or国际
     */
    @JsonProperty("SmsType")
    private Integer smsType;
    /**
     * 第三方推送结果方式
     */
    @JsonProperty("ThirdPushMethod")
    private Integer thirdPushMethod;
    /**
     * 推送方式为空，则不填写
     * 推送:我们提送的地址配置在第三方
     * 拉取:拉取结果 的第三方接口
     */
    @JsonProperty("ReportUrl")
    private  String reportUrl;

    public int getSettingType() {
        return settingType;
    }

    public void setSettingType(int settingType) {
        this.settingType = settingType;
    }

    public Integer getThirdPushMethod() {
        return thirdPushMethod;
    }

    public void setThirdPushMethod(Integer thirdPushMethod) {
        this.thirdPushMethod = thirdPushMethod;
    }

    public String getReportUrl() {
        return reportUrl;
    }

    public void setReportUrl(String reportUrl) {
        this.reportUrl = reportUrl;
    }

    public String getCompanyId() {
        return companyId;
    }

    public void setCompanyId(String companyId) {
        this.companyId = companyId;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public SmsNonstandardRequest getSmsNonstandard() {
        return smsNonstandard;
    }

    public void setSmsNonstandard(SmsNonstandardRequest smsNonstandard) {
        this.smsNonstandard = smsNonstandard;
    }

    public String getMmsFileType() {
        return mmsFileType;
    }

    public void setMmsFileType(String mmsFileType) {
        this.mmsFileType = mmsFileType;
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

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public Integer getOwner() {
        return owner;
    }

    public void setOwner(Integer owner) {
        this.owner = owner;
    }

    public Integer getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        this.smsSendType = smsSendType;
    }

    public Integer getMmsType() {
        return mmsType;
    }

    public void setMmsType(Integer mmsType) {
        this.mmsType = mmsType;
    }

    public Integer getSmsType() {
        return smsType;
    }

    public void setSmsType(Integer smsType) {
        this.smsType = smsType;
    }
}
