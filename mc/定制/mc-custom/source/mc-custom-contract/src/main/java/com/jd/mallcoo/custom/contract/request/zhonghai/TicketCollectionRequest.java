package com.jd.mallcoo.custom.contract.request.zhonghai;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class TicketCollectionRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "领取回调地址")
    private String returnUrl;

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }
}
