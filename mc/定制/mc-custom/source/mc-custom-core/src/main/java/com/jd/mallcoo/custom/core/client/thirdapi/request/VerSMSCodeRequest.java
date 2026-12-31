package com.jd.mallcoo.custom.core.client.thirdapi.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
public class VerSMSCodeRequest {
    /**
     * mallId
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 业主类型
     */
    @JsonProperty("BusinessType")
    private String businessType;

    /**
     * 业主类型
     */
    @JsonProperty("Code")
    private String code;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBusinessType() {
        return businessType;
    }

    public void setBusinessType(String businessType) {
        this.businessType = businessType;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
