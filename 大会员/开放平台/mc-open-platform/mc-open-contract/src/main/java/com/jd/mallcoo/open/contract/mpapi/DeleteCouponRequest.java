package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

public class DeleteCouponRequest {

    @ApiModelProperty(value = "应用id")
    @NotEmpty
    private String appId;

    @ApiModelProperty(value = "券规则id")
    @NotNull
    private Long cvrId;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }
}
