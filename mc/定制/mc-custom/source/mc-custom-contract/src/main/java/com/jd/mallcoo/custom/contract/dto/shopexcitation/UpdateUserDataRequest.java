package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

public class UpdateUserDataRequest extends  ShopExcitationBase {

    @ApiModelProperty(value = "用户名称")
    private String userName;
    @ApiModelProperty(value = "商场id")
    private Long mallId;
    @ApiModelProperty(value = "商场名称")
    private  String mallName;
    @ApiModelProperty(value = "商户id")
    private Long shopId;
    @ApiModelProperty(value = "商户名称")
    private  String shopName;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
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
}
