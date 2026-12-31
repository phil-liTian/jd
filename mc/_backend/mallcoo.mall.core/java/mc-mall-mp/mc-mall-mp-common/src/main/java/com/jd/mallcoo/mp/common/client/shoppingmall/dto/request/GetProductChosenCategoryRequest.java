package com.jd.mallcoo.mp.common.client.shoppingmall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商品精选分类请求
 * 对应 C#: GetProductChosenCategory 参数
 */
@Data
@Accessors(chain = true)
public class GetProductChosenCategoryRequest {
    
    /** 商场ID */
    private Long mallId;
}