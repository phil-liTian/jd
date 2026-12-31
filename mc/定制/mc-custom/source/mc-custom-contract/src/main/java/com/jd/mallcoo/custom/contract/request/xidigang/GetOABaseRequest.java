package com.jd.mallcoo.custom.contract.request.xidigang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOABaseRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "操作人ID")
    private long updatorID;

    @ApiModelProperty(value = "操作人")
    private String updator;

    public long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
