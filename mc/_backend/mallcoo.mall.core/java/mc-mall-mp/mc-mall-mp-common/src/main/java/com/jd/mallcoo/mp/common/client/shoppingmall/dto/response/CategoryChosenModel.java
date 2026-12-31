package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 分类精选模型
 * 对应 C#: CategoryChosenModel
 */
@Data
@Accessors(chain = true)
public class CategoryChosenModel {
    
    /** 精选ID */
    public Long id;

    /// <summary>聚合分类名称</summary>
    public String name;
}