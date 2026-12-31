package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ApplyMembershipChangeRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "语言代码")
    private int langId = 2052;

    @ApiModelProperty(value = "国家电话代码")
    private int phoneCountryCode = 86;

    @ApiModelProperty(value = "调整后的商场ID")
    private Long targetMallId;

    @ApiModelProperty(value = "调整后的商场Code")
    private String targetMallCode;

    public int getLangId() {
        return langId;
    }

    public void setLangId(int langId) {
        this.langId = langId;
    }

    public int getPhoneCountryCode() {
        return phoneCountryCode;
    }

    public void setPhoneCountryCode(int phoneCountryCode) {
        this.phoneCountryCode = phoneCountryCode;
    }

    public Long getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(Long targetMallId) {
        this.targetMallId = targetMallId;
    }

    public String getTargetMallCode() {
        return targetMallCode;
    }

    public void setTargetMallCode(String targetMallCode) {
        this.targetMallCode = targetMallCode;
    }
}
