package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public class CategoryShopSimpleVO {
    /**
     * 业态id
     */
    private Long categoryId;
    /**
     * 业态名称
     */
    private String categoryName;
    /**
     * 商户集合
     */
    private List<ShopSimpleVO> shops;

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

    public List<ShopSimpleVO> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimpleVO> shops) {
        this.shops = shops;
    }
}
