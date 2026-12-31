package com.jd.mallcoo.crm.mp.domain;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Date;


/**
 * 用户过期积分Response'
 */
public class UserExpiredBouns {
    /**
     * 积分清零积分
     */
    private BigDecimal bonus;
    /**
     * 积分到期时间（清零时间）
     */
    private LocalDateTime clearTime;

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
    public LocalDateTime getClearTime() {
        return this.clearTime;
    }

    /**
     * 积分到期时间（清零时间）
     */
    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }
}
