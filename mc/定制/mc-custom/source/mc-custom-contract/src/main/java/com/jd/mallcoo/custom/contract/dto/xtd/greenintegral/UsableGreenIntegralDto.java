package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-13
 */
public class UsableGreenIntegralDto {

    /**
     * 总积分
     */
    @ApiModelProperty(value = "绿心",name = "GreenIntegral")
    @JsonProperty(value = "GreenIntegral")
    private long greenIntegral;

    public long getGreenIntegral() {
        return greenIntegral;
    }

    public void setGreenIntegral(long greenIntegral) {
        this.greenIntegral = greenIntegral;
    }
}
