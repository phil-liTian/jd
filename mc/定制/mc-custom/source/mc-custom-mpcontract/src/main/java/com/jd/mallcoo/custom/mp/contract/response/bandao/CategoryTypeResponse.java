package com.jd.mallcoo.custom.mp.contract.response.bandao;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 分类类型响应
 */
public class CategoryTypeResponse {
    
    @ApiModelProperty(value = "分类ID")
    private String categoryId;
    
    @ApiModelProperty(value = "分类名称")
    private String categoryName;
    
    @ApiModelProperty(value = "分类编码")
    private String categoryCode;
    
    @ApiModelProperty(value = "子分类列表")
    private List<CategoryItemResponse> items;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getCategoryCode() {
        return categoryCode;
    }

    public void setCategoryCode(String categoryCode) {
        this.categoryCode = categoryCode;
    }

    public List<CategoryItemResponse> getItems() {
        return items;
    }

    public void setItems(List<CategoryItemResponse> items) {
        this.items = items;
    }
    
    /**
     * 子分类项
     */
    public static class CategoryItemResponse {
        
        @ApiModelProperty(value = "子分类ID")
        private String itemId;
        
        @ApiModelProperty(value = "子分类名称")
        private String itemName;
        
        @ApiModelProperty(value = "子分类编码")
        private String itemCode;

        public String getItemId() {
            return itemId;
        }

        public void setItemId(String itemId) {
            this.itemId = itemId;
        }

        public String getItemName() {
            return itemName;
        }

        public void setItemName(String itemName) {
            this.itemName = itemName;
        }

        public String getItemCode() {
            return itemCode;
        }

        public void setItemCode(String itemCode) {
            this.itemCode = itemCode;
        }
    }
}