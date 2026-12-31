package com.jd.mallcoo.crm.domain;

import com.baomidou.mybatisplus.annotation.TableField;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class UserClearTypeStatistics {
    /**
     * 清零时间
     */
    @TableField("expire_time")
    private LocalDateTime expireTime;

    /**
     * 清零积分
     */
    @TableField("clear_bonus")
    private BigDecimal clearBonus;

    /**
     * 积分清零计划类型，1代表基础积分，2代表活动清零
     */
    @TableField("clear_plan_type")
    private  Integer clearPlanType;


    public Integer getClearPlanType() {
        return clearPlanType;
    }

    public void setClearPlanType(Integer clearPlanType) {
        this.clearPlanType = clearPlanType;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }

}
