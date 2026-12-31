package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author yuanchengman
 * @date 2021-04-14
 */
@ApiModel
public class OpLogCustomDiffRequest {
    /**
     * 第一条操作日志id
     */
    @NotBlank
    @ApiModelProperty(value = "第一条操作日志id", required = true)
    private String firstId;

    /**
     * 第二条操作日志id
     */
    @NotBlank
    @ApiModelProperty(value = "第二条操作日志id", required = true)
    private String secondId;

    public String getFirstId() {
        return firstId;
    }

    public void setFirstId(String firstId) {
        this.firstId = firstId;
    }

    public String getSecondId() {
        return secondId;
    }

    public void setSecondId(String secondId) {
        this.secondId = secondId;
    }
}
