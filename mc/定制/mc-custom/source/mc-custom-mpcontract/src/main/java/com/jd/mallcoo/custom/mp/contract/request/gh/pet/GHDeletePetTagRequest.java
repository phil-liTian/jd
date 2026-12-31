package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHDeletePetTagRequest extends BaseMallIDRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "标签ID")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
