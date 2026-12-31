package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.BasePageRequest;

/**
 * @author lxq
 * @date 2023-06-02
 */
public class SmsSettingPageRequest extends BasePageRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 发送类型 默认0验证短信 1营销短信 2单发营销 3彩信短信
     */
    @JsonProperty("SmsSendType")
    private Integer smsSendType;


    /**
     * 所属
     */
    @JsonProperty("Owner")
    private Integer owner;

    /**
     * 供应商
     */
    @JsonProperty("Supplier")
    private String supplier;
    /**
     * 账号
     */
    @JsonProperty("UserId")
    private String userId;

    /**
     * 短信类型 国内or国际
     */
    @JsonProperty("SmsType")
    private Integer smsType;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Integer getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        this.smsSendType = smsSendType;
    }

    public Integer getOwner() {
        return owner;
    }

    public void setOwner(Integer owner) {
        this.owner = owner;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public Integer getSmsType() {
        return smsType;
    }

    public void setSmsType(Integer smsType) {
        this.smsType = smsType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
