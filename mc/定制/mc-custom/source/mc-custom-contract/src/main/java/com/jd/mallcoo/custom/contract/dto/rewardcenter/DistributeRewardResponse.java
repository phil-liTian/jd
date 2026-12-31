package com.jd.mallcoo.custom.contract.dto.rewardcenter;

public class DistributeRewardResponse {
    public DistributeRewardResponse(){
        success=true;
    }
    private Boolean success;
    private String msg;
    private PointRewardResult pointRewardResult;
    private CouponRewardResult couponRewardResult;
    private Long orderId;

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public PointRewardResult getPointRewardResult() {
        return pointRewardResult;
    }

    public void setPointRewardResult(PointRewardResult pointRewardResult) {
        this.pointRewardResult = pointRewardResult;
    }

    public CouponRewardResult getCouponRewardResult() {
        return couponRewardResult;
    }

    public void setCouponRewardResult(CouponRewardResult couponRewardResult) {
        this.couponRewardResult = couponRewardResult;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}
