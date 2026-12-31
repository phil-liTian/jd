package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询单张券的基本信息入参
 */
@ApiModel("查询单张券的基本信息入参")
public class QuerySingleCouponParam {
    @ApiModelProperty(value = "卡券信息ID【与VCode二选一】", required = false)
    private long CardVoucherInfoID;

    @ApiModelProperty(value = "卡券的VCode【与CardVoucherInfoID二选一】", required = false)
    private String VCode;

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "如果商户券，商户ID必传；如果是商场券，商户ID请传默认值0", required = false)
    private long ShopID;

    public long getCardVoucherInfoID() {
        return CardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long CardVoucherInfoID) {
        this.CardVoucherInfoID = CardVoucherInfoID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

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
}
