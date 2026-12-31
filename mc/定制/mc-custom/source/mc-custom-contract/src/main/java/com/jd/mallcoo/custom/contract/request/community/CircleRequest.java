package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class CircleRequest extends BaseMallIDRequest {
    /**
     * 塘Id
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "塘Id")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
