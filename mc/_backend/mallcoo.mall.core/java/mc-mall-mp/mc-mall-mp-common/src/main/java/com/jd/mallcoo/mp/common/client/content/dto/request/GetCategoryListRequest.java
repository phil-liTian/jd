package com.jd.mallcoo.mp.common.client.content.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取分类列表请求
 * 对应 C#: GetCategoryListRequest
 */
@Data
@Accessors(chain = true)
public class GetCategoryListRequest {
    
    /** 商场ID */
    private Long mid;
    
    /** 父分类ID */
    private Long pid;
    
    /** 页码 */
    private Long pi;
    
    /** 每页大小 */
    private Long ps;
}