package com.jd.mallcoo.custom.contract.request.hjCensent;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ConsentRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "UUID")
    private String uuid;


    @ApiModelProperty(value = "是否同意")
    private boolean agreed = true;

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public boolean isAgreed() {
        return agreed;
    }

    public void setAgreed(boolean agreed) {
        this.agreed = agreed;
    }
}
