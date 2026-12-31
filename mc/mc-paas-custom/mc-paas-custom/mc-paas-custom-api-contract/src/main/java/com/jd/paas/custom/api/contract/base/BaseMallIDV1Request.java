package com.jd.paas.custom.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2025-07-10
 */
public class BaseMallIDV1Request implements ICustomValidate {
    @Min(0)
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallID ;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    @Override
    public String validate() {
        return null;
    }
}
