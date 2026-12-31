package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
@ApiModel
public class CategoryShopSimpleDTO {
    /**
     * 业态编码
     */
    @ApiModelProperty(value = "业态编码")
    private Integer categoryCode;
    /**
     * 业态名称
     */
    @ApiModelProperty(value = "业态名称")
    private String categoryName;
    /**
     * 商户列表
     */
    @ApiModelProperty(value = "商户列表")
    private List<ShopSimpleDTO> shops;

    public Integer getCategoryCode() {
        return categoryCode;
    }

    public void setCategoryCode(Integer categoryCode) {
        this.categoryCode = categoryCode;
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
