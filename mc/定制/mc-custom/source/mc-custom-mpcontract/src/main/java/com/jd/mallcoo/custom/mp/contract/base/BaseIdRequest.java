package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2022-08-29
 */
public class BaseIdRequest extends  BaseMallIDRequest{
    @Min(0)
    @ApiModelProperty(value = "Id")
    @JsonProperty("Id")
    private Long id;

    public Long getId() {
        if(id==null){
            id=0L;
        }
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
