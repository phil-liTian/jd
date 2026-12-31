package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3DeleteRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "分类ID")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
