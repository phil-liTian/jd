package com.jd.mallcoo.crm.pojo.json;

import java.math.BigDecimal;

/**
 * 会员卡类型实体 for BonusRule.mccRuleList
 * @author gelian
 * @date 2020/9/8 18:57
 */
public class MccRule {
    /**
     * 会员卡Id
     */
    private Long mccId;

    /**
     * 倍率
     */
    private BigDecimal multiple;

    public Long getMccId() {
        return mccId;
    }

    public void setMccId(Long mccId) {
        this.mccId = mccId;
    }

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }
}
