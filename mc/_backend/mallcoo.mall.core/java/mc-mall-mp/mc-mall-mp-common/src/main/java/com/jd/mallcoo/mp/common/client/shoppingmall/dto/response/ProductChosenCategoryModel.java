package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 商品精选分类模型
 * 对应 C#: ProductChosenCategoryModel
 */
@Data
@Accessors(chain = true)
public class ProductChosenCategoryModel {
    
    /** 分类ID */
    private Long categoryID;
    
    /** 分类名称 */
    private String categoryName;
    
    /** 排序 */
    private Integer sort;
    
    /** 状态 */
    private Integer status;
}