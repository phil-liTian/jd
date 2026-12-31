package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-09-24
 */
@ApiModel(value = "业态基础信息")
public class CategorySimple2 {
    /**
     * 业态Id
     */
    @ApiModelProperty(value = "业态Id")
    private Long id;

    /**
     * 业态名
     */
    @ApiModelProperty(value = "业态名")
    private String name;

    ///**
    // * 是否禁用
    // */
    //@ApiModelProperty(value = "是否禁用")
    //private boolean disable;

    @ApiModelProperty(value = "是否包含所有子业态")
    private boolean allChildren;

    /**
     * 子业态集合
     */
    @ApiModelProperty(value = "子业态集合")
    private List<CategorySimple2> subCategories;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    //public boolean isDisable() {
    //    return disable;
    //}
    //
    //public void setDisable(boolean disable) {
    //    this.disable = disable;
    //}

    public boolean isAllChildren() {
        return allChildren;
    }

    public void setAllChildren(boolean allChildren) {
        this.allChildren = allChildren;
    }

    public List<CategorySimple2> getSubCategories() {
        return subCategories;
    }

    public void setSubCategories(List<CategorySimple2> subCategories) {
        this.subCategories = subCategories;
    }
}
