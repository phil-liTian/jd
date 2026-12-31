package com.jd.mallcoo.custom.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-07
 */
public class MedalDiscountOrderDto {
    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * 折扣积分
     */
    @JsonProperty("DisCountBonus")
    private long disCountBonus;

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getDisCountBonus() {
        return disCountBonus;
    }

    public void setDisCountBonus(long disCountBonus) {
        this.disCountBonus = disCountBonus;
    }
}
