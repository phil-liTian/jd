package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-29
 */
public class UpdateShortcutSmsSettingRequest {
    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password;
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
     * 短信类型 国内or国际
     */
    @JsonProperty("SmsType")
    private Integer smsType;
    /**
     * 所属
     */
    @JsonProperty("Owner")
    private Integer owner;

    /**
     * 玖伍二七需要的企业ID
     */
    @JsonProperty("CompanyID")
    private String companyId;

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

    public Integer getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        this.smsSendType = smsSendType;
    }

    public Integer getSmsType() {
        return smsType;
    }

    public void setSmsType(Integer smsType) {
        this.smsType = smsType;
    }

    public Integer getOwner() {
        return owner;
    }

    public void setOwner(Integer owner) {
        this.owner = owner;
    }
}
