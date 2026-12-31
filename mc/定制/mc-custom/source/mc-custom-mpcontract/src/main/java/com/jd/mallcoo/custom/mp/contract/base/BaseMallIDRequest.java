package com.jd.mallcoo.custom.mp.contract.base;


import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class BaseMallIDRequest implements ICustomValidate {
    @Min(0)
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private Long mallID ;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    @Override
    public String validate() {
        return null;
    }
}
