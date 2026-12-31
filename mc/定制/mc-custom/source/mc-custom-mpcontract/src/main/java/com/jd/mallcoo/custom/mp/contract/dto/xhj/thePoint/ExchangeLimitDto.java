package com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
public class ExchangeLimitDto {
    /**
     * 次数
     */
    @JsonProperty("Number")
    private Long number;
    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Long bonus;

    public Long getNumber() {
        return number;
    }

    public void setNumber(Long number) {
        this.number = number;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }
}
