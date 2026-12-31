package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.promotion.RewardPlan;

import java.util.List;

/**
 * 优惠券消息响应DTO
 * 对应C#中的CouponMsgRes类
 */
public class CouponMsgRes {

    @JsonProperty("code")
    private int code;

    @JsonProperty("msg")
    private String msg;

    @JsonProperty("newRewardPlan")
    private List<RewardPlan> newRewardPlan;

    @JsonProperty("CouponID")
    private long couponID;

    // Getters and Setters
    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public List<RewardPlan> getNewRewardPlan() {
        return newRewardPlan;
    }

    public void setNewRewardPlan(List<RewardPlan> newRewardPlan) {
        this.newRewardPlan = newRewardPlan;
    }

    public long getCouponID() {
        return couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }
}
