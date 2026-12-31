package com.jd.mallcoo.service.inner.contract.v1.coupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取单张券明细 内部入参
 */
@ApiModel("获取单张券明细 内部入参")
public class InnerCouponDetailParam {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "猫酷用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "用户关联ID（例：微信券时是微信Open，支付宝券时是支付宝OpenID）", required = false)
    private String UserRefID;

    @ApiModelProperty(value = "券模板ID（券模块的模板ID）", required = false)
    private long PlatformRuleID;

    @ApiModelProperty(value = "券ID（券模块的券ID）", required = false)
    private long PlatformCouponID;

    @ApiModelProperty(value = "券码（券模块自己的码）", required = false)
    private String PlatformVCode;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public String getUserRefID() {
        return UserRefID;
    }

    public void setUserRefID(String UserRefID) {
        this.UserRefID = UserRefID;
    }

    public long getPlatformRuleID() {
        return PlatformRuleID;
    }

    public void setPlatformRuleID(long PlatformRuleID) {
        this.PlatformRuleID = PlatformRuleID;
    }

    public long getPlatformCouponID() {
        return PlatformCouponID;
    }

    public void setPlatformCouponID(long PlatformCouponID) {
        this.PlatformCouponID = PlatformCouponID;
    }

    public String getPlatformVCode() {
        return PlatformVCode;
    }

    public void setPlatformVCode(String PlatformVCode) {
        this.PlatformVCode = PlatformVCode;
    }
}
