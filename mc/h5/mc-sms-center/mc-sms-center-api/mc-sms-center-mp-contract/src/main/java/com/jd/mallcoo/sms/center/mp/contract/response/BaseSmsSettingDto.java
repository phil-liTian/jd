package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.*;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;
import com.jd.mallcoo.sms.center.mp.contract.base.BaseDTO;


/**
 * @author lxq
 * @date 2023-04-25
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class BaseSmsSettingDto extends BaseDTO {
    @JsonProperty("Id")
    private String id;
    /**
     * 所属
     */
    @JsonProperty("Owner")
    @JsonEnum
    private Owner owner;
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
    @JsonEnum
    private SmsSendTypeEnum smsSendType;
    /**
     * 彩信类型
     */
    @JsonProperty("MMSType")
    @JsonEnum
    private MMSType mmsType;

    /**
     * 短信类型 国内or国际
     */
    @JsonProperty("SmsType")
    @JsonEnum
    private SmsType smsType;

    /**
     * 接口状态
     */
    @JsonProperty("Status")
    @JsonEnum
    private SmsState status;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public SmsState getStatus() {
        return status;
    }

    public void setStatus(SmsState status) {
        this.status = status;
    }

    public SmsType getSmsType() {
        return smsType;
    }

    public void setSmsType(SmsType smsType) {
        this.smsType = smsType;
    }

    public MMSType getMmsType() {
        return mmsType;
    }

    public void setMmsType(MMSType mmsType) {
        this.mmsType = mmsType;
    }

    public Owner getOwner() {
        return owner;
    }

    public void setOwner(Owner owner) {
        this.owner = owner;
    }

    public SmsSendTypeEnum getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(SmsSendTypeEnum smsSendType) {
        this.smsSendType = smsSendType;
    }
}
