package com.jd.mallcoo.invoicecenter.service.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 基于mallid的基础请求
 *
 * @author mallcoo
 */
public class BaseMallIdRequest {
    /**
     * 项目ID
     */
    @NotNull
    @ApiModelProperty(value = "项目ID", required = true)
    @JsonProperty("MallID")
    private long MallID;


    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}
