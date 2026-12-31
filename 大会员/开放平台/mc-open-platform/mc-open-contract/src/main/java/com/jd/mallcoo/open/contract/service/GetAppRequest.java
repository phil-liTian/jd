package com.jd.mallcoo.open.contract.service;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetAppRequest {

    @NotNull
    @ApiModelProperty("应用id")
    private String id;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }
}
