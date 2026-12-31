package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-10-12
 */
public class AmountExchangeRuleDto {
    /**
     * 比例
     */
    @ApiModelProperty(value = "比例",name = "Proportion")
    @JsonProperty(value = "Proportion")
    private int proportion;

    public int getProportion() {
        return proportion;
    }

    public void setProportion(int proportion) {
        this.proportion = proportion;
    }
}
