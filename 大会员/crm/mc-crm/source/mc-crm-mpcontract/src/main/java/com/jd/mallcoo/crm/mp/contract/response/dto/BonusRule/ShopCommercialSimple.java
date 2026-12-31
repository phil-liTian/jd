package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 按照业态分组的商户集合
 *
 * @author gelian
 * @date 2020/9/9 19:52
 */
@ApiModel(value = "按照业态分组的商户集合")
public class ShopCommercialSimple {

    /**
     * 业态ID 一级
     */
    @ApiModelProperty(value = "业态ID 一级")
    private Integer categoryId;

    /**
     * 业态名称 一级
     */
    @ApiModelProperty(value = "业态名称 一级")
    private String categoryName;

    /**
     * 商户基础信息集合
     */
    @ApiModelProperty(value = "商户基础信息集合")
    private List<ShopSimple> shops;

    public Integer getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Integer categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public List<ShopSimple> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimple> shops) {
        this.shops = shops;
    }
}
