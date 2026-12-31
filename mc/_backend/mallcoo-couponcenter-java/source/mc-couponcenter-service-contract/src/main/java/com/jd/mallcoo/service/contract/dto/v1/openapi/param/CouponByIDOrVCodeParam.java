package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据CouponID或VCode获取指定券的明细 入参
 */
@ApiModel("根据CouponID或VCode获取指定券的明细 入参")
public class CouponByIDOrVCodeParam {

    /**
     * MallID【必填】
     */
    @ApiModelProperty(value = "MallID【必填】", required = true)
    private long MallID;

    /**
     * 券ID【与VCode二选一】
     */
    @ApiModelProperty(value = "券ID【与VCode二选一】", required = false)
    private long CouponID;

    /**
     * 券码【与CouponID二选一】
     */
    @ApiModelProperty(value = "券码【与CouponID二选一】", required = false)
    private String VCode;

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
}
