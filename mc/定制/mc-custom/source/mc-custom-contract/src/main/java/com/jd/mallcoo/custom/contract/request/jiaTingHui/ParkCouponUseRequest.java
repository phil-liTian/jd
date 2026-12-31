package com.jd.mallcoo.custom.contract.request.jiaTingHui;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class ParkCouponUseRequest extends BaseMallIDRequest {


    @ApiModelProperty(value = "畅泊券码")
    @JsonProperty("CouponCode")
    private String couponCode;

    @ApiModelProperty(value = "畅泊券ID")
    @JsonProperty("CouponRuleID")
    private String couponRuleID;

    @ApiModelProperty(value = "使用券车牌号")
    @JsonProperty("PlateNo")
    private String plateNo;

    @ApiModelProperty(value = "券使用时间")
    @JsonProperty("UseTime")
    private String useTime;

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public String getCouponRuleID() {
        return couponRuleID;
    }

    public void setCouponRuleID(String couponRuleID) {
        this.couponRuleID = couponRuleID;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getUseTime() {
        return useTime;
    }

    public void setUseTime(String useTime) {
        this.useTime = useTime;
    }
}
