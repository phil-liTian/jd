package com.jd.mallcoo.custom.core.client.imssend.dto;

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
}
