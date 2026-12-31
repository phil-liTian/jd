package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 用户使用距离检查 接口回参Entity
 */
@ApiModel("用户使用距离检查 接口回参Entity")
public class CheckUseDist_Out {

    @ApiModelProperty(value = "券码（如果传入VCodeList，则建议使用此列比对）", required = false)
    private String VCode;

    @ApiModelProperty(value = "券ID（如果传入CouponIDList，则建议使用此列比对）", required = false)
    private long CouponID;

    @ApiModelProperty(value = "检查通过（用户距离商场距离在配置的距离内）", required = false)
    private boolean CheckOK;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public boolean getCheckOK() {
        return CheckOK;
    }

    public void setCheckOK(boolean CheckOK) {
        this.CheckOK = CheckOK;
    }
}
