package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 公约商户
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class GreenConventionShopDto extends  BaseGreenConventionShopDto{
    /**
     * 介绍
     */
    @JsonProperty(value = "Introduce")
    @ApiModelProperty(value = "介绍",name = "Introduce")
    private String introduce;

    public String getIntroduce() {
        return introduce;
    }

    public void setIntroduce(String introduce) {
        this.introduce = introduce;
    }
}
