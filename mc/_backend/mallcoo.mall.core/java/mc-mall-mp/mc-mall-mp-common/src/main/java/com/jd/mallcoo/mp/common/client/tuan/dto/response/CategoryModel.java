package com.jd.mallcoo.mp.common.client.tuan.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 分类模型
 * 对应 C#: Category
 */
@Data
@Accessors(chain = true)
public class CategoryModel {

    private Long id;
    
    /** 分类ID */
    private String name;
    

    /** 排序 */
    private Integer weight;
}