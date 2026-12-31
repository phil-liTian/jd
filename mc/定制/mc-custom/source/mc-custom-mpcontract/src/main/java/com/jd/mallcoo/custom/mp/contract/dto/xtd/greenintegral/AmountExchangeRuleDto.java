package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-10-19
 */
public class AmountExchangeRuleDto {
    /**
     * 比例
     */
    @JsonProperty(value = "Proportion")
    private int proportion;

    public int getProportion() {
        return proportion;
    }

    public void setProportion(int proportion) {
        this.proportion = proportion;
    }
}
