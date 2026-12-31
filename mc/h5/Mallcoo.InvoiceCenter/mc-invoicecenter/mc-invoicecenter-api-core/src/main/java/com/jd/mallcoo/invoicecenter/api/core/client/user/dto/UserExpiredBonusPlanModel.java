package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UserExpiredBonusPlanModel
{
    /**
     * 积分清零计划类型  1代表基础积分  2代表活动清零
     */
    @JsonProperty("ClearPlanType")
    private int ClearPlanType ;
    /**
     * 清零时间
     */
    @JsonProperty("ClearTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime ClearTime ;
    /**
     * 清零积分
     */
    @JsonProperty("Bonus")
    private double Bonus ;

    public int getClearPlanType() {
        return ClearPlanType;
    }

    public void setClearPlanType(int clearPlanType) {
        ClearPlanType = clearPlanType;
    }

    public LocalDateTime getClearTime() {
        return ClearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        ClearTime = clearTime;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }
}
