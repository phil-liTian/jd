package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class GetMembershipChangeInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "语言代码")
    private int langId = 2052;

    @ApiModelProperty(value = "国家电话代码")
    private int phoneCountryCode = 86;

    @ApiModelProperty(value = "申请Id")
    private String applyId;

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

    public String getApplyId() {
        return applyId;
    }

    public void setApplyId(String applyId) {
        this.applyId = applyId;
    }
}
