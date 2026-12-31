package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-10-19
 */
public class AmountExchangeRuleRequest extends BaseMallIDRequest {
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
