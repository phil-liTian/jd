package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHSaveBreedRequest extends BaseMallIDRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "品种ID，编辑时传")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "品种名称")
    private String name;

    @JsonProperty("Type")
    @ApiModelProperty(value = "类型：dog/cat/other")
    private String type;

    @JsonProperty("Sort")
    @ApiModelProperty(value = "排序值")
    private Integer sort;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public Integer getSort() { return sort; }
    public void setSort(Integer sort) { this.sort = sort; }
}
