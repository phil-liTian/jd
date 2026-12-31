package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3ChangeFeaturedRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "权益ID")
    private Long id;

    @JsonProperty("IsFeatured")
    @ApiModelProperty(value = "是否精选：true精选 false非精选")
    private Boolean isFeatured;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
}
