package com.jd.mallcoo.open.contract.proxy.dto.v1;

import io.swagger.annotations.ApiModelProperty;

public class ShopThirdCodeDTO {

    @ApiModelProperty("项目ID")
    private  Long projectId;

    @ApiModelProperty("店铺ID")
    private  Long shopId;

    @ApiModelProperty("店铺名称")
    private  String shopName;

    @ApiModelProperty("第三方开发者ID")
    private Long devId;

    @ApiModelProperty("第三方开发者名称")
    private  String devName;

    @ApiModelProperty("第三方类型，1开发者 2平台")
    private  Integer  devType;

    @ApiModelProperty("外部ID")
    private String thirdPartyCode;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getDevName() {
        return devName;
    }

    public void setDevName(String devName) {
        this.devName = devName;
    }

    public Integer getDevType() {
        return devType;
    }

    public void setDevType(Integer devType) {
        this.devType = devType;
    }

    public String getThirdPartyCode() {
        return thirdPartyCode;
    }

    public void setThirdPartyCode(String thirdPartyCode) {
        this.thirdPartyCode = thirdPartyCode;
    }
}
