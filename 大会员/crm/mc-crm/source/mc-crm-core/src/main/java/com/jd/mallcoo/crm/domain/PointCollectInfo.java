package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
public class PointCollectInfo {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 积分
     */
    private BigDecimal bonus;
    /**
     * 扣减积分动作
     */
    private Integer consumeBonusAction;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getConsumeBonusAction() {
        return consumeBonusAction;
    }

    public void setConsumeBonusAction(Integer consumeBonusAction) {
        this.consumeBonusAction = consumeBonusAction;
    }
}
