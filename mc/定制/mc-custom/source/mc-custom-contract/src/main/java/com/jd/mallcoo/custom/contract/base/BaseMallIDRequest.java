package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class BaseMallIDRequest extends BaseRequest implements ICustomValidate {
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
