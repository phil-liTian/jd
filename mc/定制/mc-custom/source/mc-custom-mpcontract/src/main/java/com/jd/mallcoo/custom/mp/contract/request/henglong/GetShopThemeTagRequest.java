package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopThemeTagRequest extends BasePageRequest {

    /**
     * 类型:
     * 1：商户【主题名称】
     * 2：商户分类【标签】
     * 3：商户【图例】
     * 4：【二级商户分类】
     * 5：【三级商户主题】
     */
    @ApiModelProperty(value = "类型")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    @ApiModelProperty(value = "状态")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @ApiModelProperty(value = "名称")
    private String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    @ApiModelProperty(value = "业态分类ID")
    private Integer categoryID;

    @ApiModelProperty(value = "业态主题")
    private String categoryThemeName;


    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public String getCategoryThemeName() {
        return categoryThemeName;
    }

    public void setCategoryThemeName(String categoryThemeName) {
        this.categoryThemeName = categoryThemeName;
    }
}
