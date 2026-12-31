package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.Date;

public class UserExpiredBasicsActivityBounsDTO {
    /**
     * 积分清零积分
     */
    @ApiModelProperty(value = "积分清零积分")
    private BigDecimal bonus;
    /**
     * 积分到期时间（清零时间）
     */
    @ApiModelProperty(value = "积分到期时间（清零时间）")
    private Date clearTime;

    /**
     * 积分清零计划类型，1代表基础积分，2代表活动清零
     */
    @ApiModelProperty(value = "积分清零计划类型，1代表基础积分，2代表活动清零")
    private int clearPlanType;

    public void setClearPlanType(int clearPlanType) {
        this.clearPlanType = clearPlanType;
    }

    public int getClearPlanType() {
        return clearPlanType;
    }

    /**
     * 积分清零积分
     */
    public BigDecimal getBonus() {
        return this.bonus;
    }

    /**
     * 积分清零积分
     */
    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    /**
     * 积分到期时间（清零时间）
     */
    public Date getClearTime() {
        return this.clearTime;
    }

    /**
     * 积分到期时间（清零时间）
     */
    public void setClearTime(Date clearTime) {
        this.clearTime = clearTime;
    }
}
