package com.jd.mallcoo.custom.contract.dto.rewardcenter;

import java.util.List;

public class CouponRewardResult {
    private Boolean success;
    private String msg;

    private List<CouponRewardDetail> couponRewardDetails;

    public List<CouponRewardDetail> getCouponRewardDetails() {
        return couponRewardDetails;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public void setCouponRewardDetails(List<CouponRewardDetail> couponRewardDetails) {
        this.couponRewardDetails = couponRewardDetails;
    }
}
