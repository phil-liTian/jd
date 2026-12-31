package com.jd.mallcoo.custom.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-03-18
 * @description 根据CouponID或VCode获取指定券的明细 入参
 */
@ApiModel(value = "根据CouponID或VCode获取指定券的明细 入参")
public class CouponByIDOrVCodeParam {

    /**
     * 商场ID【必填】
     */
    @ApiModelProperty(value = "商场ID【必填】")
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 券ID【与VCode二选一】
     */
    @ApiModelProperty(value = "券ID【与VCode二选一】")
    @JsonProperty("CouponID")
    private Long couponID;

    /**
     * 券码【与CouponID二选一】
     */
    @ApiModelProperty(value = "券码【与CouponID二选一】")
    @JsonProperty("VCode")
    private String vCode;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }
}
