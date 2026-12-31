package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
public class PointStatementInfo {
    /**
     * 扣减积分的项目id
     */
    private Long consumeProjectId;
    /**
     * 使用积分的项目id
     */
    private Long produceProjectId;
    /**
     * 总积分
     */
    private BigDecimal totalBonus;

    public Long getConsumeProjectId() {
        return consumeProjectId;
    }

    public void setConsumeProjectId(Long consumeProjectId) {
        this.consumeProjectId = consumeProjectId;
    }

    public Long getProduceProjectId() {
        return produceProjectId;
    }

    public void setProduceProjectId(Long produceProjectId) {
        this.produceProjectId = produceProjectId;
    }

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }
}
