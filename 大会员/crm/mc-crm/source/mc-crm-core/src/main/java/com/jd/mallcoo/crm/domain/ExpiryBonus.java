package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-01-20
 */
public class ExpiryBonus {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 过期时间
     */
    private LocalDateTime expireTime;
    /**
     * 清零积分
     */
    private BigDecimal surplusBonus;

    public ExpiryBonus() {
        surplusBonus = BigDecimal.ZERO;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public BigDecimal getSurplusBonus() {
        return surplusBonus;
    }

    public void setSurplusBonus(BigDecimal surplusBonus) {
        this.surplusBonus = surplusBonus;
    }
}
