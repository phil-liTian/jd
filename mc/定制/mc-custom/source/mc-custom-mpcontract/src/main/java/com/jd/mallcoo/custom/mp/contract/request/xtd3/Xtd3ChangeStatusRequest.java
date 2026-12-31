package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3ChangeStatusRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "记录ID")
    private Long id;

    @JsonProperty("Status")
    @ApiModelProperty(value = "目标状态：1启用 0停用")
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
