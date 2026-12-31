package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 消费积分活动规则加载业态和商户
 * @author gelian
 * @date 2020/9/11 10:29
 */
@ApiModel(value = "消费积分活动规则加载业态和商户")
public class GetRuleCategoriesShopsDTO {
    /**
     * 业态集合
     */
    @ApiModelProperty(value = "业态集合")
    private List<CategorySimple> categories;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<ShopIncludeCategoryDTO> shops;

    public List<CategorySimple> getCategories() {
        return categories;
    }

    public void setCategories(List<CategorySimple> categories) {
        this.categories = categories;
    }

    public List<ShopIncludeCategoryDTO> getShops() {
        return shops;
    }

    public void setShops(List<ShopIncludeCategoryDTO> shops) {
        this.shops = shops;
    }
}
