package com.jd.paas.custom.service.contract.request.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class BaseMallIDRequest {
    @Min(0)
    @ApiModelProperty(value = "项目ID")
    @JsonProperty("MallID")
    private long mallID ;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

}
