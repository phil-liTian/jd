package com.jd.mallcoo.open.contract.proxy.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

public class GetThirdShopCodeRequest {

    @NotNull
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;

    @ApiModelProperty(value = "开发者ID")
    private Long devId;

    /**
     * alipay-支付宝 wechat-微信
     */
    @ApiModelProperty(value = "平台code")
    private String platformCode;

    @ApiModelProperty(value = "商户外部ID")
    private String thirdPartyCode;

    @ApiModelProperty(value = "店铺ID")
    private Long shopID;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getThirdPartyCode() {
        return thirdPartyCode;
    }

    public void setThirdPartyCode(String thirdPartyCode) {
        this.thirdPartyCode = thirdPartyCode;
    }

    public String getPlatformCode() {
        return this.platformCode;
    }

    public void setPlatformCode(String platformCode) {
        this.platformCode = platformCode;
    }
}
