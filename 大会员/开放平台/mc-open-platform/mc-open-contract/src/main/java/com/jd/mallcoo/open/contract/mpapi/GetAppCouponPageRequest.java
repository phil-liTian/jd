package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import java.util.List;

public class GetAppCouponPageRequest extends BasePageRequest {
    /**
     * 应用ID
     */
    @NotBlank(message = "应用ID不能为空")
    @ApiModelProperty("应用ID")
    private String appId;

    /**
     * 应用ID
     */
    @ApiModelProperty("投放ID")
    private List<Long> picmIdList;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public List<Long> getPicmIdList() {
        return picmIdList;
    }

    public void setPicmIdList(List<Long> picmIdList) {
        this.picmIdList = picmIdList;
    }
}
