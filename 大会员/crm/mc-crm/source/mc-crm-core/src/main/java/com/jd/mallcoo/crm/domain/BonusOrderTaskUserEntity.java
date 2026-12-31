package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

public class BonusOrderTaskUserEntity {
    private Long bonusHistoryUserId;

    private Long userId;

    private BigDecimal bonus;

    public Long getBonusHistoryUserId() {
        return bonusHistoryUserId;
    }

    public void setBonusHistoryUserId(Long bonusHistoryUserId) {
        this.bonusHistoryUserId = bonusHistoryUserId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
}
