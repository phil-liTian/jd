package com.jd.mallcoo.custom.contract.request.zhonghai;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class SignInAsMemberRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "登记姓名")
    private String registeredName;

    @ApiModelProperty(value = "登记证件号")
    private String registeredIDNo;

    @ApiModelProperty(value = "前端回调地址")
    private String returnUrl;

    public String getRegisteredName() {
        return registeredName;
    }

    public void setRegisteredName(String registeredName) {
        this.registeredName = registeredName;
    }

    public String getRegisteredIDNo() {
        return registeredIDNo;
    }

    public void setRegisteredIDNo(String registeredIDNo) {
        this.registeredIDNo = registeredIDNo;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }
}
