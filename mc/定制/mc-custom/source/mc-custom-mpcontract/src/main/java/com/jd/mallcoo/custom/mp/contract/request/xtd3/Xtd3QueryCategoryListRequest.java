package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3QueryCategoryListRequest extends BaseMallIDRequest {

    @JsonProperty("Name")
    @ApiModelProperty(value = "分类名称（精确匹配，可选）")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用，可选")
    private Integer status;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
