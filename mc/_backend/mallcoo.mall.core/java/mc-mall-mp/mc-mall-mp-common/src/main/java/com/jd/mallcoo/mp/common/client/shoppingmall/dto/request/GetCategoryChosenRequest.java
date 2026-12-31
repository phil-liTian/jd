package com.jd.mallcoo.mp.common.client.shoppingmall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取分类精选请求
 * 对应 C#: GetCategoryChosen 参数
 */
@Data
@Accessors(chain = true)
public class GetCategoryChosenRequest {
    
    /** 商场ID */
    private Long mallId;
}