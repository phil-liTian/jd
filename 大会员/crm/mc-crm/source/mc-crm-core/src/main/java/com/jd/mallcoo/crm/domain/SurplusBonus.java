package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2021-01-20
 */
public class SurplusBonus {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 剩余可用积分
     */
    private BigDecimal surplusBonus;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public BigDecimal getSurplusBonus() {
        return surplusBonus;
    }

    public void setSurplusBonus(BigDecimal surplusBonus) {
        this.surplusBonus = surplusBonus;
    }
}
