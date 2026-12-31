package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 通过券码获取券信息接口[入参]
 */
@ApiModel("通过券码获取券信息接口[入参]")
public class GetCouponByVCodeParam {

    /**
     * 券码【必填】
     */
    @ApiModelProperty(value = "券码【必填】", required = true)
    private String VCode;

    /**
     * 商户ID【选填】
     */
    @ApiModelProperty(value = "商户ID【选填】", required = false)
    private long ShopID;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}
