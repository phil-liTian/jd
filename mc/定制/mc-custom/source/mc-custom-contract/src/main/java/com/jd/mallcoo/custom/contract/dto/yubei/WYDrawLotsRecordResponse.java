package com.jd.mallcoo.custom.contract.dto.yubei;

import io.swagger.annotations.ApiModelProperty;

public class WYDrawLotsRecordResponse extends WYConfirmDrawResponse{
    @ApiModelProperty(value = "商品图片")
    private String image;

    @ApiModelProperty(value = "是否中奖")
    private boolean hasWon;

    @ApiModelProperty(value = "中奖券，券码")
    private DrawLotsCouponInfoModel couponInfoModel;

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public boolean isHasWon() {
        return hasWon;
    }

    public void setHasWon(boolean hasWon) {
        this.hasWon = hasWon;
    }

    public DrawLotsCouponInfoModel getCouponInfoModel() {
        return couponInfoModel;
    }

    public void setCouponInfoModel(DrawLotsCouponInfoModel couponInfoModel) {
        this.couponInfoModel = couponInfoModel;
    }

}
