package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.MMSType;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;

/**
 * @author liuxiaoqing45
 * @date 2024-04-19
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class MallSettingResult {
    @JsonProperty("Id")
    private String id;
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

    public SmsSendTypeEnum getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(SmsSendTypeEnum smsSendType) {
        this.smsSendType = smsSendType;
    }

    public MMSType getMmsType() {
        return mmsType;
    }

    public void setMmsType(MMSType mmsType) {
        this.mmsType = mmsType;
    }

    public SmsType getSmsType() {
        return smsType;
    }

    public void setSmsType(SmsType smsType) {
        this.smsType = smsType;
    }
}
