package com.jd.mallcoo.custom.mp.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 一级业态分类 DTO（后台管理）
 */
public class ShopCategoryDto {

    @JsonProperty("Id")
    private long id;

    /**
     * 分类ID（0 表示全部）
     */
    @JsonProperty("CategoryID")
    private Integer categoryID;

    /**
     * 分类名称
     */
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 商户数量
     */
    @JsonProperty("ShopCount")
    private Long shopCount;

    /**
     * 增值服务清单
     */
    @JsonProperty("ValueServices")
    private List<String> valueServices;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Long getShopCount() {
        return shopCount;
    }

    public void setShopCount(Long shopCount) {
        this.shopCount = shopCount;
    }

    public List<String> getValueServices() {
        return valueServices;
    }

    public void setValueServices(List<String> valueServices) {
        this.valueServices = valueServices;
    }
}