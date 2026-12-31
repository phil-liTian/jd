package com.jd.mallcoo.custom.contract.request.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-06-17
 */
public class ExchangeThePointRequest extends BaseMallIDRequest {

    /**
     *积分
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * 新鸿基积分
     */
    @JsonProperty("ThePoint")
    private long thePoint;

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }
}
