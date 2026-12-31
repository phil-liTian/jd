package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 业态下的商户集合
 * @author gelian
 * @date 2020/9/11 10:57
 */
@ApiModel(value = "业态下的商户集合")
public class ShopIncludeCategoryDTO {

    /**
     * 业态
     */
    @ApiModelProperty(value = "业态")
    private CategorySimple category;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<ShopSimple> shops;

    public CategorySimple getCategory() {
        return category;
    }

    public void setCategory(CategorySimple category) {
        this.category = category;
    }

    public List<ShopSimple> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimple> shops) {
        this.shops = shops;
    }
}
