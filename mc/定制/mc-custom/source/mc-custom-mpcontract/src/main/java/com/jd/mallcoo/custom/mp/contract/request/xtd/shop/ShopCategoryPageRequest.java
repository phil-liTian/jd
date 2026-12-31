package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 一级业态分类分页查询请求
 */
public class ShopCategoryPageRequest extends BasePageRequest {

    /**
     * 分类名称（模糊查询，可选）
     */
    @JsonProperty("CategoryName")
    @ApiModelProperty(value = "分类名称")
    private String categoryName;

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }
}