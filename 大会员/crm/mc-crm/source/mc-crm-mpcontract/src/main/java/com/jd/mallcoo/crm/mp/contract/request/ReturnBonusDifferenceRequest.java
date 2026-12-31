package com.jd.mallcoo.crm.mp.contract.request;

import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-10
 */
public class ReturnBonusDifferenceRequest {
    /**
     * 退货退积分记录id
     */
    @NotNull
    private Long id;
    /**
     * 差价
     */
    @NotNull
    @Range(min = 0, max = 999999999L)
    private BigDecimal returnAmountDifference;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public BigDecimal getReturnAmountDifference() {
        return returnAmountDifference;
    }

    public void setReturnAmountDifference(BigDecimal returnAmountDifference) {
        this.returnAmountDifference = returnAmountDifference;
    }
}
