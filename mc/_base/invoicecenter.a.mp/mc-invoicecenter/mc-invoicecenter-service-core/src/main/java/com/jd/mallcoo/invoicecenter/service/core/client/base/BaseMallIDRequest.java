package com.jd.mallcoo.invoicecenter.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:34
 * @desc : 文件描述
 */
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
