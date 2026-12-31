package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

public class IsCatogryEntity {
    private boolean isContains;

    public boolean contains() {
        return isContains;
    }

    public void setContains(boolean contains) {
        isContains = contains;
    }

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    private BigDecimal multiple;
}
