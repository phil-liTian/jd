package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

public class ConsBonusHistoryUserDayCountEntity {
    /**
     * 天
     */
    public String dayDate;

    /**
     * 累加金额
     */
    public BigDecimal amountTotal;

    public String getDayDate() {
        return dayDate;
    }

    public void setDayDate(String dayDate) {
        this.dayDate = dayDate;
    }

    public BigDecimal getAmountTotal() {
        return amountTotal;
    }

    public void setAmountTotal(BigDecimal amountTotal) {
        this.amountTotal = amountTotal;
    }
}
