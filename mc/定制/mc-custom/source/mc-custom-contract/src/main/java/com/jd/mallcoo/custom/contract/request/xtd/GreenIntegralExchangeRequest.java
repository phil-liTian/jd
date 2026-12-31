package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-11
 */
public class GreenIntegralExchangeRequest extends BaseMallIDRequest {
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分",name = "Integral")
    @JsonProperty("Integral")
    private long integral;

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }
}
