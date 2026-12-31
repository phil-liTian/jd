package com.jd.paas.custom.mp.core.client.imssend.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 14:34
 * @desc : 文件描述
 */
public class ResourceRecordUnitDto {
    /**
     * 积分发放单号
     */
    private String RefID;

    /**
     * 积分
     */
    private double Bonus;

    /**
     * 计划ID
     */
    private Long PlanId;

    /**
     * 计划名称
     */
    private String PlanName;

    /**
     * 用户id
     */
    private long UserId;

    /**
     * 卡券
     */
    private List<SendCouponUnitDto> Coupons;

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public List<SendCouponUnitDto> getCoupons() {
        return Coupons;
    }

    public void setCoupons(List<SendCouponUnitDto> coupons) {
        Coupons = coupons;
    }

    public Long getPlanId() {
        return PlanId;
    }

    public void setPlanId(Long planId) {
        PlanId = planId;
    }

    public String getPlanName() {
        return PlanName;
    }

    public void setPlanName(String planName) {
        PlanName = planName;
    }

    public long getUserId() {
        return UserId;
    }

    public void setUserId(long userId) {
        UserId = userId;
    }
}
