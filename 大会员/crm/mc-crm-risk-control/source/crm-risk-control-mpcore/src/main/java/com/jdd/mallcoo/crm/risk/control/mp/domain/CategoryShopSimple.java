package com.jdd.mallcoo.crm.risk.control.mp.domain;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class CategoryShopSimple {
    /**
     * 业态编码
     */
    private Integer categoryCode;
    /**
     * 业态名称
     */
    private String categoryName;
    /**
     * 商户列表
     */
    private List<ShopSimple> shops;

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

    public List<ShopSimple> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimple> shops) {
        this.shops = shops;
    }
}
