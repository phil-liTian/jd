package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 更新一级业态分类增值服务请求
 */
public class UpdateShopCategoryRequest extends BaseMallIDRequest {

    /**
     * 分类ID
     */
    @ApiModelProperty(value = "分类ID", required = true)
    @JsonProperty("CategoryID")
    private Integer categoryID;

    /**
     * 增值服务清单
     */
    @ApiModelProperty(value = "增值服务清单")
    @JsonProperty("ValueServices")
    private List<String> valueServices;

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public List<String> getValueServices() {
        return valueServices;
    }

    public void setValueServices(List<String> valueServices) {
        this.valueServices = valueServices;
    }

    @Override
    public String validate() {
        if (getMallID() == null || getMallID() <= 0) return "MallID不能为空";
        if (categoryID == null) return "CategoryID不能为空";
        return null;
    }
}