package com.jd.mallcoo.custom.contract.dto.taikoo;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:15
 * @Desc 礼品分类
 */
public class GiftCategoryModel {

    public GiftCategoryModel(){}
    public GiftCategoryModel(long categoryId,String categoryName){
        this.categoryId = categoryId;
        this.categoryName = categoryName;
    }

    /**
     * 分类id
     */
    private long categoryId;

    /*
    分类名称
     */
    private String categoryName;

    /**
     * 二级分类信息
     */
    private List<GiftCategoryModel> subCategoryList;

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public List<GiftCategoryModel> getSubCategoryList() {
        return subCategoryList;
    }

    public void setSubCategoryList(List<GiftCategoryModel> subCategoryList) {
        this.subCategoryList = subCategoryList;
    }
}
