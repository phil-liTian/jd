package com.jd.mallcoo.common.apidto.mall.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取商户数据请求
 */
@ApiModel("获取商户数据请求")
public class GetShopInfoRequest {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商家编号", required = false)
    private String ShopCode;

    @ApiModelProperty(value = "是否忽略状态", required = false)
    private boolean IsIgoredStatus;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public String getShopCode() {
        return ShopCode;
    }

    public void setShopCode(String ShopCode) {
        this.ShopCode = ShopCode;
    }

    public boolean getIsIgoredStatus() {
        return IsIgoredStatus;
    }

    public void setIsIgoredStatus(boolean IsIgoredStatus) {
        this.IsIgoredStatus = IsIgoredStatus;
    }
}
