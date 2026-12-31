package com.jd.paas.custom.mp.contract.request.xadyc;


import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class BaseMallIDRequest implements ICustomValidate {
    @Min(0)
    @ApiModelProperty(value = "项目ID")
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
