package com.jd.mallcoo.service.contract.dto.v1.donation.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 创建券转赠 接口入参
 */
@ApiModel("创建券转赠 接口入参")
public class CreateDonationParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "券ID【与“VCode”二选一】", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券码【与“CouponID”二选一】", required = false)
    private String VCode;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }
}
