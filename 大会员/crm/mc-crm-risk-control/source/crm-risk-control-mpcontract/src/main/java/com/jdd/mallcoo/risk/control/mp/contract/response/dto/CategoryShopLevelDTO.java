package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
@ApiModel
public class CategoryShopLevelDTO {
    /**
     * 业态id
     */
    @ApiModelProperty(value = "业态id")
    private Long categoryId;
    /**
     * 业态名称
     */
    @ApiModelProperty(value = "业态名称")
    private String categoryName;
    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<ShopSimpleDTO> shops;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public List<ShopSimpleDTO> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimpleDTO> shops) {
        this.shops = shops;
    }
}
