package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class CategoryLevelSimpleDTO {
    /**
     * 业态Id
     */
    @ApiModelProperty(value = "业态Id")
    private Long id;

    /**
     * 业态编码
     */
    @ApiModelProperty(value = "业态编码")
    private Integer code;

    /**
     * 业态名
     */
    @ApiModelProperty(value = "业态名")
    private String name;

    /**
     * 子业态列表
     */
    @ApiModelProperty(value = "子业态列表")
    private List<CategoryLevelSimpleDTO> children;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<CategoryLevelSimpleDTO> getChildren() {
        return children;
    }

    public void setChildren(List<CategoryLevelSimpleDTO> children) {
        this.children = children;
    }
}
