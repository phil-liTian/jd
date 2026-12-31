package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHSavePetTagRequest extends BaseMallIDRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "标签ID，新增时为空")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "标签名称")
    private String name;

    @JsonProperty("IsEnable")
    @ApiModelProperty(value = "是否启用：1-是 0-否")
    private Integer isEnable;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getIsEnable() { return isEnable; }
    public void setIsEnable(Integer isEnable) { this.isEnable = isEnable; }
}
